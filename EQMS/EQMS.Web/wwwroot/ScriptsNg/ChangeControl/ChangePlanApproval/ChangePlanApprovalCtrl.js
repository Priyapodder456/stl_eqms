ngApp.controller('ngGridCtrl', ['$scope', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'

    $scope.SaveBtnText = "Save";
    $scope.Statuses = ['Approved', 'Revise CC Plan', 'Revise Impact Assessment', 'Rejected'];
    $scope.collapse = [false, false, false, false, false];
    $scope.model = {
        CHANGE_PLAN_APPROVAL_ID: 0,
        CHANGE_PLAN_DATE: $filter("date")(new Date(), 'dd/MM/yyyy'),
        QUALITY_APPROVAL_COMMENT: '',
        IS_SUBMIT: 'N',
        CHANGE_PLAN_APPROVAL_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy')
    };
    $scope.FuncApprovalCC = [];
    $scope.CCRaise = {};
    $scope.reviewOfChange = {};
    $scope.impacts = [];
    $scope.ChangePlan = {};
    $scope.ChangePlan = {};
    $scope.FunctionalApprovals = {};
    $scope.filterData = {}

    $scope.GetFuncApprovalRaiseList = function () {
        Service.GetFuncApprovalRaiseList().then(response => {
            $scope.FuncApprovalCC = response.data;
        })
    }
    $scope.GetFuncApprovalRaiseList();
    $scope.LoadData = function () {
        Service.GetEmployeename().then(response => {
            $scope.model.COMMENT_BY = response.data;
        })
    }
    $scope.LoadData();

    $scope.savedAssessors = [];
    $scope.LoadSavedAssessors = function (ccRaiseNo) {
        Service.GetImpactAssessors(ccRaiseNo)
            .then(function (response) {
                $scope.savedAssessors = response.data;
            });
    };
    $scope.GetData = function () {
        Service.GetCCRaiseNo($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise = { ...$scope.CCRaise, ...response.data[0] };
            $scope.FuncApprovalCC.CC_RAISE_DATE_VW = $scope.CCRaise.CC_RAISE_DATE_VW;
        });
        Service.GetChangeReviewData($scope.model.CC_RAISE_NO).then(response => {
            $scope.reviewOfChange = response.data[0];
        });
        Service.GetImpactData($scope.model.CC_RAISE_NO).then(response => {
            $scope.impacts = response.data;
        });
        Service.GetChangePlanData($scope.model.CC_RAISE_NO).then(response => {
            $scope.ChangePlan = { ...$scope.ChangePlan, ...response.data[0] };
        });
        Service.GetChangePlanSummaries($scope.model.CC_RAISE_NO).then(response => {
            $scope.changePlanSummaries = response.data;
        })
        Service.GetFunctionalApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.FunctionalApprovals = response.data;
        });

        Service.GetPlanApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.model = {...$scope.model, ...response.data[0]}
        })

        Service.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise.CC_ATTACHMENTs = response.data;
            $scope.ChangePlan.CC_ATTACHMENTs = response.data;
        });
        $scope.LoadSavedAssessors($scope.model.CC_RAISE_NO);
    }
    $scope.OnRaiseChange = function () {
        $scope.GetData();
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Change Controll List");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'CC_RAISE_NO', displayName: 'Raise CC No', width: '10%' },
        { name: 'PRODUCT', displayName: 'Product', width: '25%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '20%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Change Nature', width: '15%' },
        { name: 'QUALITY_APPROVAL_STATUS', displayName: 'Approval Status', width: '15%' },
        { name: 'SUBMIT_STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"
    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        // Check if object already exists in the array
        let objectExists = $scope.FuncApprovalCC.some(obj => obj.CC_RAISE_NO == entity.CC_RAISE_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.FuncApprovalCC.push({ CC_RAISE_NO: entity.CC_RAISE_NO, CC_TITLE: entity.CC_TITLE });
        }
        $scope.model.CHANGE_PLAN_APPROVAL_ID = entity.CHANGE_PLAN_APPROVAL_ID;
        $scope.model.CC_RAISE_NO = entity.CC_RAISE_NO;
        $scope.model.QUALITY_APPROVAL_COMMENT = entity.QUALITY_APPROVAL_COMMENT;
        $scope.model.QUALITY_APPROVAL_STATUS = entity.QUALITY_APPROVAL_STATUS;
        $scope.model.IS_SUBMIT = entity.IS_SUBMIT;

        $scope.GetData();

        $scope.BackToForm();
        $scope.SaveBtnText = "Update";
    }
    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertToDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.ConvertToDate($scope.filterData?.END_DATE_VW)
        }
        Service.FilterPlanApproval(data).then(response => {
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
    $scope.SaveData = function () {
        $scope.showLoader = true;
        $scope.model.CHANGE_PLAN_APPROVAL_DATE = $scope.ConvertToDate($scope.model.CHANGE_PLAN_APPROVAL_DATE_VW);
        if ($scope.model.CC_RAISE_NO == null || $scope.model.CC_RAISE_NO == "") {
            notificationservice.Notification("Select CC Record No", false);
            $scope.showLoader = false;
            return;
        }
        if ($scope.model.QUALITY_APPROVAL_COMMENT == null || $scope.model.QUALITY_APPROVAL_COMMENT == "") {
            notificationservice.Notification("Comment is Required", false);
            $scope.showLoader = false;
            return;
        }
        if ($scope.model.QUALITY_APPROVAL_STATUS == null || $scope.model.QUALITY_APPROVAL_STATUS == "") {
            notificationservice.Notification("Select Status", false);
            $scope.showLoader = false;
            return;
        }

        Service.AddOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.showLoader = false;
                $scope.model.CHANGE_PLAN_APPROVAL_ID = response.data.Data.CHANGE_PLAN_APPROVAL_ID;

                if (response.data.Data.IS_SUBMIT == "Y") {
                    $scope.disableSubmitBtn = true;
                }
                $scope.SaveBtnText = "Update";
            }
            $scope.showLoader = false;
        })
    }
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.Search = function () {
        $scope.gridOptionsList.data = []
        $scope.listBlockShow = true;
    }
    $scope.ClearForm = function () {
        window.location.href = "/ChangeControl/ChangePlanApproval/Index";
    }
    $scope.SelectTab = function (tabNo) {
        $scope.collapse = $scope.collapse?.map((e, i) => {
            if (i == tabNo) {
                e = e == true ? false : true
            }
            else e = false
            return e;
        })
    }
    $scope.ConvertToDate = function (dateString) {
        if (dateString != '' && dateString != null && dateString != null) {
            let dateParts = dateString.split("/");
            let day = parseInt(dateParts[0]);
            let month = parseInt(dateParts[1]);
            let year = parseInt(dateParts[2]);
            //return new Date(year, month, day);
            return year + "/" + month + "/" + day;
        }
        else {
            return '';
        }
    }

    $scope.Print = function () {
        var href = "/ChangeControl/Report/GenerateReport?REPORT_ID=15"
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
