ngApp.controller('ngGridCtrl', ['$scope', 'ImpactAssessmentService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, ImpactAssessmentService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.ChangeNumbers = []
    $scope.collapse = [false, false, false, false, false, false, false];
    $scope.SaveBtnText = "Save";
    $scope.impacts = [];


    $scope.model = {
        IMPACT_ASSESSMENT_ID:0,
        REVIEW_ID: 0,
        ASSESSMENT_COMMENT:'',
        START_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        END_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        REVIEW_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        RAISED_BY: '',
        REVIEW_COMMENT: '',
        REVIEW_STATUS: '',
        RISK_ASSESSMENT:'',
        ASSESS_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
    };


    $scope.Review = [];
    $scope.CCRaise = {};
    $scope.initialAssessment = {};
    $scope.filterData = {}


    $scope.getReviewList = function () {
        ImpactAssessmentService.getReviewList().then(response => {
            $scope.Review = response.data;
        })
    }

    $scope.getReviewList();

    $scope.savedAssessors = [];

    $scope.LoadSavedAssessors = function (ccRaiseNo) {debugger
        ImpactAssessmentService.GetImpactAssessors(ccRaiseNo)
            .then(function (response) {debugger
                $scope.savedAssessors = response.data;
            });
    };

    $scope.GetHistory = function () {
        ImpactAssessmentService.GetCCRaiseNo($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise = { ...$scope.CCRaise, ...response.data[0] };
        });
        ImpactAssessmentService.GetReviewData($scope.model.CC_RAISE_NO).then(response => {
            $scope.reviewOfChange = { ...$scope.reviewOfChange, ...response.data[0] };
        });
        ImpactAssessmentService.GetImpactData($scope.model.CC_RAISE_NO).then(response => {
            let entity = response.data[0];
            $scope.model.IMPACT_ASSESSMENT_ID = entity.IMPACT_ASSESSMENT_ID
            $scope.model.RISK_ASSESSMENT = entity.RISK_ASSESSMENT;
            $scope.model.IS_SUBMIT = entity.IS_SUBMIT;
        });
        ImpactAssessmentService.GetChangePlanData($scope.model.CC_RAISE_NO).then(response => {
            $scope.ChangePlan = { ...$scope.ChangePlan, ...response.data[0] };
        });
        ImpactAssessmentService.GetChangePlanSummaries($scope.model.CC_RAISE_NO).then(response => {
            $scope.changePlanSummaries = response.data;
        })
        ImpactAssessmentService.GetFunctionalApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.FunctionalApprovals = response.data;
        });
        ImpactAssessmentService.GetPlanApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.PlanApproval = response.data[0];
        });
        ImpactAssessmentService.GetImpactData($scope.model.CC_RAISE_NO).then(response => {
            $scope.impacts = response.data;
        });
        ImpactAssessmentService.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise.CC_ATTACHMENTs = response.data;
        })
        $scope.LoadSavedAssessors($scope.model.CC_RAISE_NO);
    }

    $scope.onRaiseChange = function () {
        var ccRaise = $scope.Review.find(e => e.CC_RAISE_NO == $scope.model.CC_RAISE_NO)
        $scope.model.CC_RAISE_DATE = ccRaise.CC_RAISE_DATE;

        $scope.GetHistory();
    }


    $scope.LoadData = function () {
        ImpactAssessmentService.GetEmployeename().then(response => {
            $scope.model.RAISED_BY = response.data;
        })
    }
    $scope.LoadData();

    //$scope.SelectTab = function (tabNo) {
    //    $scope.collapse = $scope.collapse?.map((e, i) => {
    //        if (i == tabNo) {
    //            e = e == true ? false : true
    //        }
    //        else e = false
    //        return e;
    //    })
    //}

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Change Controll List");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'CC_RAISE_NO', displayName: 'Raise CC No', width: '12%' },
        { name: 'CC_RAISE_DATE', displayName: 'Raise Date', width: '10%' },
        { name: 'PRODUCT', displayName: 'Product', width: '25%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '20%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Change Nature', width: '15%' },
        { name: 'SUBMIT_STATUS', displayName: 'Status', width: '20%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        // Check if object already exists in the array
        let objectExists = $scope.Review.some(obj => obj.CC_RAISE_NO == entity.CC_RAISE_NO);
        if (!objectExists) {
            $scope.Review.push({ CC_RAISE_NO: entity.CC_RAISE_NO, CC_TITLE: entity.CC_TITLE });
        }
        $scope.model.IMPACT_ASSESSMENT_ID = entity.IMPACT_ASSESSMENT_ID;
        $scope.model.CC_RAISE_NO = entity.CC_RAISE_NO;
        $scope.model.CC_RAISE_DATE  = entity.CC_RAISE_DATE


        $scope.model.CC_TITLE = entity.CC_TITLE;
        $scope.model.RISK_ASSESSMENT = entity.RISK_ASSESSMENT;
        $scope.model.IS_SUBMIT = entity.IS_SUBMIT;

        $scope.GetHistory();


        $scope.BackToForm();
        $scope.SaveBtnText = "Update";
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }

    $scope.Search = function () {
        $scope.gridOptionsList.data = []
        $scope.listBlockShow = true;
    }

    $scope.SaveData = function () {
        $scope.showLoader = true;

        if (permissionProvider.IsNullorEmpty($scope.model.CC_RAISE_NO)) {
            notificationservice.Notification("Select CC Record No", false, "");
            $scope.showLoader = false;
            return;
        }

        if (permissionProvider.IsNullorEmpty($scope.model.RISK_ASSESSMENT)) {
            notificationservice.Notification("Assessment Comment is required!", false, "");
            $scope.showLoader = false;
            return
        }

        $scope.model.START_DATE = $scope.convertToDate($scope.model.START_DATE_VW);
        $scope.model.END_DATE = $scope.convertToDate($scope.model.END_DATE_VW);
        $scope.model.REVIEW_DATE = $scope.convertToDate($scope.model.REVIEW_DATE_VW);
        $scope.model.UPDATED_DATE = $scope.convertToDate($scope.model.UPDATED_DATE_VW);
        $scope.model.IMPACT_ASSESSMENT_DATE = $scope.convertToDate($scope.model.ASSESS_DATE_VW);

        ImpactAssessmentService.addOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.showLoader = false;
                $scope.model.IMPACT_ASSESSMENT_ID = response.data.Data.IMPACT_ASSESSMENT_ID;

                if (response.data.Data.IS_SUBMIT == "Y"|| $scope.model.IS_CANCELED == 'Y') {
                    $scope.disableSubmitBtn = true;
                    $scope.SendNotification();
                }

                $scope.SaveBtnText = "Update";
                
            }
            $scope.showLoader = false;
        })
    }
    $scope.convertToDate = function (dateString) {
        if (dateString != '' && dateString != null && dateString != null) {
            let dateParts = dateString.split("/");
            let day = parseInt(dateParts[0]);
            let month = parseInt(dateParts[1]);
            let year = parseInt(dateParts[2]);
            //return new Date(year, month, day);
            return year + "/" + month + "/" + day;
        } else {
            return '';
        }
    }
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }
    $scope.Cancel = function () {
        if (confirm("Are you sure?")) {
            $scope.model.IS_CANCELED = 'Y'
            $scope.SaveData();
        }
    }
    $scope.ClearForm = function () {
        window.location.href = "/ChangeControl/ImpactAssessment/Index";
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.convertToDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.convertToDate($scope.filterData?.END_DATE_VW)
        }
        ImpactAssessmentService.FilterAssessment(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    FilterService.GetComplainNature().then(response => {
        $scope.NatureOfChanges = response.data;
    })

    $scope.Print = function () {
        var href = "/ChangeControl/Report/GenerateReport?REPORT_ID=12"
            + "&RAISE_NO=" + $scope.model.CC_RAISE_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    var url_string = window.location.href;
    var url = new URL(url_string);
    var status = url.searchParams.get("submit_status");
    if (status != undefined) {
        $scope.listBlockShow = true;
        $scope.filterData.SUBMIT_STATUS = status == "draft" ? "N" : "Y";
        $scope.Filter();
    }
}])
