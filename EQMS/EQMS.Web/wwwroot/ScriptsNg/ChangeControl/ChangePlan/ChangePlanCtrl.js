ngApp.controller('ngGridCtrl', ['$scope', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'

    $scope.ChangeNumbers = []
    $scope.collapse = [false, false, false];
    $scope.SaveBtnText = "Save";

    $scope.model = {
        CHANGE_PLAN_ID: 0,
        QUALITY_APPROVER_ID: 0,
        FUNCTIONAL_APPROVER_ID: 0,
        RISK_ASSESSMENT_COMMENT: '',
        PLAN_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        IS_SUBMIT: 'N',
        CC_ATTACHMENTs: [],
        CHANGE_CATEGORY: "Major"
    };

    $scope.CCNumbers = [];
    $scope.CCRaise = {};
    $scope.initialAssessment = {};
    $scope.FuntionalUsers = [];
    $scope.QualityUsers = [];
    $scope.impacts = [];
    $scope.ResponsibleUsers = [];
    $scope.filterData = {}

    $scope.GetCCNumbers = function () {
        Service.GetCCNumbers().then(response => {
            $scope.CCNumbers = response.data;
        })
    }
    $scope.GetCCNumbers();

    $scope.savedAssessors = [];

    $scope.LoadSavedAssessors = function (ccRaiseNo) {
        Service.GetImpactAssessors(ccRaiseNo)
            .then(function (response) {
                debugger
                $scope.savedAssessors = response.data;
            });
    };

    $scope.History = function () {
        Service.GetCCRaiseNo($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise = { ...$scope.CCRaise, ...response.data[0] };
        });

        Service.GetReviewData($scope.model.CC_RAISE_NO).then(response => {
            $scope.reviewOfChange = response.data[0];
        });

        Service.GetImapctData($scope.model.CC_RAISE_NO).then(response => {
            $scope.impacts = response.data;
        });

        Service.GetChangePlanData($scope.model.CC_RAISE_NO).then(response => {
            $scope.model = { ...$scope.model, ...response.data[0] };
            $scope.model.ACTION_COMPLETION_DATE_VW = response.data[0].ACTION_COMPLETION_DATE
        });

        Service.GetFunctionalApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.FunctionalApprovals = response.data;
        });

        Service.GetPlanApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.PlanApproval = response.data[0];
        });


        Service.GetFuncApprover($scope.model.CC_RAISE_NO).then(response => {
            $scope.gridOptions2.data = response.data;
            var sl = 0;
            $scope.gridOptions2.data.forEach((item, index) => {
                item.ROW_NO = ++sl;
            });
        });

        Service.GetActionSummery($scope.model.CC_RAISE_NO).then(response => {
            $scope.summaryGridOptionsList.data = response.data;
            var sl = 0;
            $scope.summaryGridOptionsList.data.forEach((item, index) => {
                item.ROW_NO = ++sl;
            });
        });

        Service.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.model.CC_ATTACHMENTs = response.data
            $scope.CCRaise.CC_ATTACHMENTs = response.data;
        })
        $scope.LoadSavedAssessors($scope.model.CC_RAISE_NO);
    }
    $scope.onRaiseChange = function () {
        var ccRaise = $scope.CCNumbers.find(e => e.CC_RAISE_NO == $scope.model.CC_RAISE_NO)
        $scope.model.CC_RAISE_DATE = ccRaise.CC_RAISE_DATE;

        $scope.History()
    }

    $scope.UserData = function () {
        Service.GetUserByType(12).then(response => {
            $scope.FuntionalUsers = response.data;
        })
        Service.GetUserByType(13).then(response => {
            $scope.QualityUsers = response.data;
        })
    }

    $scope.UserData();
    $scope.LoadData = function () {
        Service.GetEmployeename().then(response => {
            $scope.model.PLANNED_BY_NAME = response.data;
        })

        Service.GetUserByType('All').then(response => {
            $scope.ResponsibleUsers = response.data;
        })
    }
    $scope.LoadData();

    $scope.SelectTab = function (tabNo) {
        $scope.collapse = $scope.collapse?.map((e, i) => {
            if (i == tabNo) {
                e = e == true ? false : true
            }
            else e = false
            return e;
        })
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Change Controll List");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'CC_RAISE_NO', displayName: 'Raise CC No', width: '12%' },
        /*{ name: 'CC_RAISE_DATE', displayName: 'Raise Date', width: '10%' },*/
        { name: 'PRODUCT', displayName: 'Product', width: '30%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '20%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Change Nature', width: '20%' },
        { name: 'SUBMIT_STATUS', displayName: 'Status', width: '10%' }

        /*{ name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Complaint Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }*/
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        // Check if object already exists in the array

        $scope.model = { ...$scope.model, ...entity }

        $scope.CCRaise = $scope.CCNumbers.find(e => e.CC_RAISE_NO == $scope.model.CC_RAISE_NO)
        $scope.History()

        let objectExists = $scope.CCNumbers.some(obj => obj.CC_RAISE_NO == entity.CC_RAISE_NO);
        if (!objectExists) {
            // Push the object into the array
            setTimeout(() => {
                $scope.CCNumbers.push({ CC_RAISE_NO: entity.CC_RAISE_NO, CC_TITLE: entity.CC_TITLE, CAME_FROM: $scope.model.CAME_FROM });
            }, 100)
        }

        $scope.BackToForm();

        $scope.SaveBtnText = "Update";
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
        Service.FilterCCPlans(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.SaveData = function () {
        $scope.showLoader = true;
        if (permissionProvider.IsNullorEmpty($scope.model.CC_RAISE_NO)) {
            notificationservice.Notification("Select CC Record No", false, "");
            $scope.showLoader = false;
            return;
        }

        if (permissionProvider.IsNullorEmpty($scope.model.RISK_ASSESSMENT_COMMENT)) {
            notificationservice.Notification("Assessment Comment is required!", false, "");
            $scope.showLoader = false;
            return
        }

        if (permissionProvider.IsNullorEmpty($scope.summaryGridOptionsList.data[0]?.ACTION)) {
            notificationservice.Notification("Summary is required!", false, "");
            $scope.showLoader = false;
            return
        }

        if (permissionProvider.IsNullorEmpty($scope.gridOptions2.data[0]?.USER_ID)) {
            notificationservice.Notification("Functional Approver is required!", false, "");
            $scope.showLoader = false;
            return
        }
        if (permissionProvider.IsNullorEmpty($scope.model.QUALITY_APPROVER_ID)) {
            notificationservice.Notification("Quality Approver is required!", false, "");
            $scope.showLoader = false;
            return
        }

        $scope.model.ACTION_COMPLETION_DATE = $scope.convertToDate($scope.model.ACTION_COMPLETION_DATE_VW);

        $scope.model.CC_CHANGE_PLAN_FUNC_APPROVERs = [];
        $scope.model.CC_CHANGE_PLAN_FUNC_APPROVERs = $scope.gridOptions2.data.map(e => ({
            FUNCTIONAL_APPROVER_ID: e.USER_ID,
            ID: e.ID ?? 0
        }));

        $scope.model.CC_CHANGE_PLAN_ACTION_SUMMARies = [];
        $scope.model.CC_CHANGE_PLAN_ACTION_SUMMARies = $scope.summaryGridOptionsList.data.map(e => ({
            ACTION: e.ACTION,
            RESPONSIBILITY: e.RESPONSIBILITY,
            TARGET_DATE: $scope.convertToDate(e.TARGET_DATE),
            ID: e.ID ?? 0
        }));

        var files = document.getElementById("RISK_ASSESSMENT_ATTACHMENT")?.files;

        Service.AddOrUpdate($scope.model, files).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.showLoader = false;
                $scope.model.CHANGE_PLAN_ID = response.data.Data.CHANGE_PLAN_ID;

                $scope.model.CC_ATTACHMENTs = [...$scope.model.CC_ATTACHMENTs, ...response.data.Data.CC_ATTACHMENTs];

                if (response.data.Data.IS_SUBMIT == "Y") {
                    $scope.disableSubmitBtn = true;
                    //$scope.SendNotification();
                }

                $scope.SaveBtnText = "Update";
                document.getElementById('RISK_ASSESSMENT_ATTACHMENT').value = ''
            }
            $scope.showLoader = false;
        })
    }

    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }

    $scope.Search = function () {
        $scope.gridOptionsList.data = []
        $scope.listBlockShow = true;
        //$scope.LoadData();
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

    $scope.SaveBtnText = "Save";

    $scope.gridOptions2 = gridregistrationservice.GridRegistration("grid 2");

    $scope.gridOptions2.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptions2.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'USER_ID',
            field: 'USER_ID',
            enableColumnMenus: false,
            displayName: 'Name',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init name="USER_ID" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser2(row.entity)"
                ng-model="row.entity.USER_ID" required style="width: 100%"
                    ng-options="user.USER_ID as user.EMPLOYEE_NAME for user in grid.appScope.FuntionalUsers">
                </select>`
        },
        { name: 'DESIGNATION', displayName: 'Designation', enableFiltering: false, width: '25%' },
        {
            name: 'ACTION',
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewRow2()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeRow2(row.entity)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]

    $scope.gridOptions2.data = [];

    $scope.addNewRow2 = function () {
        $scope.gridOptions2.data.push({

        });
        $scope.rowNumberGenerate2();
    }

    $scope.removeRow2 = function (rowEntity) {
        var index = $scope.gridOptions2.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.gridOptions2.data.splice(index, 1);
        }
        $scope.rowNumberGenerate2();
    };

    $scope.rowNumberGenerate2 = function () {
        for (let i = 0; i < $scope.gridOptions2.data.length; i++) {
            $scope.gridOptions2.data[i].ROW_NO = i + 1;
            $scope.onChangeGridUser2($scope.gridOptions2.data[i]);
        }
    }

    $scope.onChangeGridUser2 = function (rowEntity) {
        var user = $scope.FuntionalUsers.find(obj => obj.USER_ID === rowEntity.USER_ID)
        rowEntity.EMPLOYEE_NAME = user?.USER_NAME;
        rowEntity.DESIGNATION = user?.DESIGNATION;
        rowEntity.FUNCTIONAL_APPROVER_EMAIL = user?.EMAIL;
        rowEntity.USER_TYPE_ID = user?.USER_TYPE_ID;
    }


    $scope.summaryGridOptionsList = gridregistrationservice.GridRegistration("summary");

    $scope.summaryGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.summaryGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION', displayName: 'Action', width: '50%',
            cellTemplate:
                `<textarea name="ACTION" rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.ACTION" class="pl-sm form-control">
                </textarea>`
        },
        {
            name: 'RESPONSIBILITY', displayName: 'Responsible', cellTemplate:
                `<select select2-init name="RESPONSIBILITY" style="width: 100%" class="pl-sm form-control" ng-model="row.entity.RESPONSIBILITY" required
                    ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
                </select>`
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date',
            cellTemplate: `<div class="simple-date2">
                            <div class="input-group date">
                                <div class="input-group-prepend">
                                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                                </div>
                                <input datepicker type="text" class="form-control" ng-model="row.entity.TARGET_DATE">
                            </div>
                        </div>`
        },
        {
            name: 'OPERATIONS',
            width: 80,
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewSummaryRow()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeSummaryRow(row.entity)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]

    $scope.summaryGridOptionsList.data = [];
    $scope.addNewSummaryRow = function () {
        $scope.summaryGridOptionsList.data.push({});
        $scope.rowNumberGenerateSummary();
    }

    $scope.removeSummaryRow = function (rowEntity) {
        var index = $scope.summaryGridOptionsList.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.summaryGridOptionsList.data.splice(index, 1);
        }
        $scope.rowNumberGenerateSummary();
    };

    $scope.rowNumberGenerateSummary = function () {
        for (let i = 0; i < $scope.summaryGridOptionsList.data.length; i++) {
            $scope.summaryGridOptionsList.data[i].ROW_NO = i + 1;
        }
    }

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

    FilterService.GetComplainNature().then(response => {
        $scope.NatureOfChanges = response.data;
    })

    $scope.ClearForm = function () {
        window.location.href = "/ChangeControl/ChangePlan/Index";
    }

    $scope.Print = function () {
        var href = "/ChangeControl/Report/GenerateReport?REPORT_ID=13"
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
