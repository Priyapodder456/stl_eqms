ngApp.controller('ngGridCtrl', ['$scope', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'

    $scope.SaveBtnText = "Save";

    $scope.collapse = [false, false, false, false, false, false];

    $scope.model = {
        IMPLEMENTATION_ID: 0,
        ID: 0,
        QUALITY_FINAL_APPROVER_ID: 0,
        IMPLEMENTED_BY_ID: 0,
        IS_SUBMIT: 'N',
        IMPLEMENTATION_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        CC_ATTACHMENTs: []
    };
    $scope.PlanApprovalCC = [];
    $scope.CCRaise = {};
    $scope.reviewOfChange = {};
    $scope.impacts = [];
    $scope.ChangePlan = {};
    $scope.FunctionalApprovals = {};
    $scope.PlanApproval = {};
    $scope.implementation = {};
    $scope.Users = [];
    $scope.Statuses = ['Closed-Complete', 'Closed-Not done'];
    $scope.filterData = {}

    $scope.GetPlanApprovalRaiseList = function () {
        Service.GetPlanApprovalRaiseList().then(response => {
            $scope.PlanApprovalCC = response.data;
        })
    }
    $scope.GetPlanApprovalRaiseList();
    $scope.LoadData = function () {
        Service.GetEmployeename().then(response => {
            $scope.model.IMPLEMENTED_BY_NAME = response.data;
        })
    }
    $scope.LoadData();
    $scope.UserData = function () {
        Service.GetUserByType(14).then(response => {
            $scope.Users = response.data;
        })
    }
    $scope.UserData();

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
            $scope.PlanApprovalCC.CC_RAISE_DATE_VW = $scope.CCRaise.CC_RAISE_DATE_VW;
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
            $scope.PlanApproval = response.data[0];
        });

        Service.GetImplementationData($scope.model.CC_RAISE_NO).then(response => {
            $scope.model = { ...$scope.model, ...response.data[0] }
        })

        Service.GetQualityReviewData($scope.model.CC_RAISE_NO).then(response => {
            $scope.QualityApproval = { ...$scope.QualityApproval, ...response.data[0] }
        })

        Service.GetImplementationStatusDetails($scope.model.CC_RAISE_NO).then(response => {
            $scope.ChangePlanStatusGrid.data = response.data;
            var sl = 0;
            $scope.ChangePlanStatusGrid.data.forEach((item, index) => {
                item.ROW_NO = ++sl;
            });
        });
        Service.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise.CC_ATTACHMENTs = response.data;
            $scope.ChangePlan.CC_ATTACHMENTs = response.data;
        });
        $scope.LoadSavedAssessors($scope.model.CC_RAISE_NO);
    }
    $scope.OnRaiseChange = function () {
        $scope.GetData();
    }
    $scope.ChangePlanStatusGrid = gridregistrationservice.GridRegistration("summary");

    $scope.ChangePlanStatusGrid.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.ChangePlanStatusGrid.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION', displayName: 'Action', width: '30%'
        },
        {
            name: 'RESPONSIBLE', displayName: 'Responsible'
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date',
            cellTemplate: `<div class="simple-date2">
                        <div class="input-group date">
                            <div class="input-group-prepend">
                                <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                            </div>
                            <input datepicker type="text" class="form-control" ng-model="row.entity.TARGET_DATE" ng-disabled="true">
                        </div>
                    </div>`
        },
        {
            name: 'STATUS', displayName: 'Status',
            cellTemplate: `<select name="STATUS" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser1(row.entity)" 
                ng-model="row.entity.STATUS" required 
                    ng-options="item as item for item in grid.appScope.Statuses">
                </select>`
        },
        {
            name: 'REMARKS', displayName: 'Remarks',
            cellTemplate: `<textarea rows="4" ng-style="{ 'height': '100px' }" ng-model="row.entity.REMARKS" class="pl-sm form-control"></textarea>`
        },
    ];
    $scope.ChangePlanStatusGrid.data = [];

    $scope.SaveData = function () {
        $scope.showLoader = true;
        $scope.model.IMPLEMENTATION_DATE = $scope.convertToDate($scope.model.IMPLEMENTATION_DATE_VW);
        $scope.model.CC_IMPLEMENTATION_PLAN_STATUSes = $scope.ChangePlanStatusGrid.data.map(e => ({
            ACTION: e.ACTION,
            RESPONSIBILITY: e.RESPONSIBILITY,
            TARGET_DATE: $scope.convertToDate(e.TARGET_DATE),
            STATUS: e.STATUS,
            REMARKS: e.REMARKS,
            ID: e.ID ?? 0
        }));
        if ($scope.model.CC_RAISE_NO == null || $scope.model.CC_RAISE_NO == "") {
            notificationservice.Notification("Select CC Record No", false);
            $scope.showLoader = false;
            return;
        }
        if ($scope.model.CC_RAISE_NO == null || $scope.model.QUALITY_FINAL_APPROVER_ID == "") {
            notificationservice.Notification("Select Quality Final Reviewer", false);
            $scope.showLoader = false;
            return;
        }

        var files = document.getElementById("IMPLEMENTATION_ATTACHMENT")?.files;

        Service.AddOrUpdate($scope.model, files).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.showLoader = false;
                $scope.model.IMPLEMENTATION_ID = response.data.Data.IMPLEMENTATION_ID;

                $scope.model.CC_ATTACHMENTs = [...$scope.model.CC_ATTACHMENTs, ...response.data.Data.CC_ATTACHMENTs];

                if (response.data.Data.IS_SUBMIT == "Y") {
                    $scope.disableSubmitBtn = true;
                    //$scope.SendNotification();
                }

                $scope.SaveBtnText = "Update";
                document.getElementById('IMPLEMENTATION_ATTACHMENT').value = ''
            }
            $scope.showLoader = false;
        })
    }
    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Change Controll List");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'CC_RAISE_NO', displayName: 'Raise CC No', width: '12%' },
        { name: 'PRODUCT', displayName: 'Product', width: '30%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '20%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Change Nature', width: '20%' },
        { name: 'SUBMIT_STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        // Check if object already exists in the array
        let objectExists = $scope.PlanApprovalCC.some(obj => obj.CC_RAISE_NO == entity.CC_RAISE_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.PlanApprovalCC.push({ CC_RAISE_NO: entity.CC_RAISE_NO, CC_TITLE: entity.CC_TITLE });
        }

        $scope.model.IMPLEMENTATION_ID = entity.IMPLEMENTATION_ID;
        $scope.model.CC_RAISE_NO = entity.CC_RAISE_NO;
        $scope.model.CC_RAISE_DATE = entity.CC_RAISE_DATE;
        $scope.model.RISK_ASSESSMENT_COMMENT = entity.RISK_ASSESSMENT_COMMENT;
        $scope.model.QUALITY_FINAL_APPROVER_ID = entity.QUALITY_FINAL_APPROVER_ID;
        $scope.model.IS_SUBMIT = entity.IS_SUBMIT;

        $scope.GetData();

        $scope.BackToForm();
        $scope.SaveBtnText = "Update";
    }
    $scope.Search = function () {
        $scope.gridOptionsList.data = []
        $scope.listBlockShow = true;
        //$scope.LoadData();
    }
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }
    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.convertToDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.convertToDate($scope.filterData?.END_DATE_VW)
        }
        Service.FilterImplementationData(data).then(response => {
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

    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Are you sure?")) {
            var item = $scope.model.CC_ATTACHMENTs.find(e => e.ATTACHMENT_ID == id);
            Service.DeleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    var index = $scope.model.CC_ATTACHMENTs.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.model.CC_ATTACHMENTs.splice(index, 1);
                }
            })
        }
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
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
    $scope.SelectTab = function (tabNo) {
        $scope.collapse = $scope.collapse?.map((e, i) => {
            if (i == tabNo) {
                e = e == true ? false : true
            }
            else e = false
            return e;
        })
    }

    $scope.ClearForm = function () {
        window.location.href = "/ChangeControl/Implementation/Index";
    }

    $scope.Print = function () {
        var href = "/ChangeControl/Report/GenerateReport?REPORT_ID=16"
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