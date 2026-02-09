ngApp.controller('ngGridCtrl', ['$scope', 'InvestigationOutcomeService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, InvestigationOutcomeService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.deviations = [];
    $scope.model = { ID: 0, DEVIATION_NO: "", INVESTIGATION_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), FILES: [] }
    $scope.modelDefault = { ID: 0, DEVIATION_NO: "", INVESTIGATION_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), INVESTIGATION_DETAILS:"", FILES: [] }
    $scope.filterData = {};
    $scope.listBlockShow = false;
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.SaveBtnText = "Save";
    $scope.deviation = {};
    $scope.QualityUsers = [];
    $scope.initialAssessment = {}
    $scope.ResponsibleUsers = [];
    $scope.originalResponsibleUsers1 = []; // Store original list
    $scope.originalResponsibleUsers2 = [];
    $scope.originalResponsibleUsers3 = [];

    $scope.GetDeviationList = function () {
        InvestigationOutcomeService.GetDeviationList().then(response => {
            $scope.deviations = response.data;})
    }
    $scope.GetEmployeename = function () {
        InvestigationOutcomeService.GetEmployeename().then(response => {
            $scope.model.ASSESS_BY = response.data
        })
    }

    $scope.GetEmployeename();
    $scope.GetDeviationList();
    $scope.GetReviewData = function (deviationNo) {

        InvestigationOutcomeService.GetReviewData(deviationNo).then(response => {
            if (response.data.length != 0) {
                $scope.model = { ...$scope.model, ...response.data[0] }

                $scope.model.CO_TARGET_DATE_VW = $filter("date")($scope.model.CO_TARGET_DATE, 'dd/MM/yyyy');
                $scope.model.CA_TARGET_DATE_VW = $filter("date")($scope.model.CA_TARGET_DATE, 'dd/MM/yyyy');
                $scope.model.PA_TARGET_DATE_VW = $filter("date")($scope.model.PA_TARGET_DATE, 'dd/MM/yyyy');

                InvestigationOutcomeService.GetCapa($scope.model.ID).then(response => {
                    $scope.coGridOptionsList.data = response.data.filter(e => e.TYPE == "CO");
                    $scope.caGridOptionsList.data = response.data.filter(e => e.TYPE == "CA");
                    $scope.paGridOptionsList.data = response.data.filter(e => e.TYPE == "PA");

                    $(window).trigger('resize')
                })

                InvestigationOutcomeService.GetFunctionalApprover($scope.model.ID).then(response => {
                    $scope.gridOptions2.data = response.data;
                    $scope.rowNumberGenerate2();
                })

                InvestigationOutcomeService.GetAttachment($scope.model.DEVIATION_NO).then(response => {
                    $scope.Attachments = response.data;
                });

                $scope.SaveBtnText = "Update";
            } else {
                $scope.model = {
                    ...$scope.model, ...$scope.modelDefault,
                    DEVIATION_NO: $scope.model.DEVIATION_NO
                };
                $scope.SaveBtnText = "Save";
            }
        }).finally(() => {
            $timeout(function () {
                $('.select2-single').trigger('change');
            });
        });
    }
    $scope.UserData = function () {
        InvestigationOutcomeService.GetUserByType(17).then(response => {
            $scope.FuntionalUsers = response.data;
        })
        InvestigationOutcomeService.GetUserByType(18).then(response => {
            $scope.QualityUsers = response.data;
        })
    }
    $scope.UserData();
    $scope.LoadData = function () {
        InvestigationOutcomeService.GetUserByType('All').then(response => {
            $scope.ResponsibleUsers = response.data;
        })
    }
    $scope.LoadData();
    $scope.GetDeviationDetails = function (DEVIATION_NO) {
        InvestigationOutcomeService.GetDeviationDetails(DEVIATION_NO).then(response => {
            $scope.deviation = response.data[0];
        })
    }
    $scope.OnComplaintChange = function () {
        let dv = $scope.deviations.find(x => x.DEVIATION_NO == $scope.model.DEVIATION_NO);
        InvestigationOutcomeService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        $scope.GetDeviationDetails($scope.model.DEVIATION_NO);
        InvestigationOutcomeService.getAssessmentData($scope.model.DEVIATION_NO).then(response => {
            $scope.initialAssessment = { ...$scope.initialAssessment, ...response.data[0] };
        });

        $scope.model.RAISE_BY_NAME = dv.RAISE_BY_NAME;
        $scope.model.RAISE_BY = dv.RAISE_BY;
        $scope.model.INVESTIGATOR_TYPE = dv.INVESTIGATOR_TYPE;

        $scope.GetReviewData($scope.model.DEVIATION_NO);
    }

    $scope.Print = function () {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=3"
            + "&DEVIATION_NO=" + $scope.model.DEVIATION_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }
    $scope.SaveData = function () {
        var valid = true;

        if (permissionProvider.IsNullorEmpty($scope.model.DEVIATION_NO)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.INVESTIGATION_DETAILS)) valid = false;

        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            $scope.model.IS_SUBMIT == 'N'
            return;
        }
        if ($scope.gridOptions2.data.length === 0) {
            notificationservice.Notification("Add at least one Functional Approval", false, "");
            $scope.showLoader = false;
            return;
        }


        //$scope.model.CO_TARGET_DATE = $scope.ConvertDate($scope.model.CO_TARGET_DATE_VW);
        //$scope.model.CA_TARGET_DATE = $scope.ConvertDate($scope.model.CA_TARGET_DATE_VW);
        //$scope.model.PA_TARGET_DATE = $scope.ConvertDate($scope.model.PA_TARGET_DATE_VW);
        
        $scope.model.DV_FUNCTIONAL_APPROVERs = [];
        $scope.model.DV_FUNCTIONAL_APPROVERs = [...$scope.gridOptions2.data];

        var files = document.getElementById("FILES").files;
        //$scope.model.DV_CAPA_PLANs = [...$scope.coGridOptionsList.data, ...$scope.caGridOptionsList.data, ...$scope.paGridOptionsList.data];
        $scope.model.DV_CAPA_PLANs = [
            ...$scope.coGridOptionsList.data.map(item => ({ ...item, TYPE: 'CO' })),
            ...$scope.caGridOptionsList.data.map(item => ({ ...item, TYPE: 'CA' })),
            ...$scope.paGridOptionsList.data.map(item => ({ ...item, TYPE: 'PA' }))
        ]
        $scope.model.FILES = files;
        InvestigationOutcomeService.AddOrUpdate($scope.model, $scope.ConvertDate).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                document.getElementById("FILES").value = '';
                $scope.model = { ...$scope.model, ...response.data.Data }
                $scope.Attachments = [...$scope.Attachments, ...response.data.Data.ATTACHMENTs];
                $scope.SaveBtnText = "Update";
            }
        })
    }
    
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y';
        $scope.SaveData();
    }
    //Correction Starts
    $scope.coGridOptionsList = gridregistrationservice.GridRegistration("grid 1");
    $scope.coGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.coGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION', displayName: 'Action', width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="ACTION" rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.ACTION" class="pl-sm form-control">
                </textarea>`
        },

        //{
        //    name: 'RESPONSIBILITY', displayName: 'Responsible',
        //    enableFiltering: false,
        //    cellTemplate:
        //        `<select select2-init name="RESPONSIBILITY" style="width: 100%" class="pl-sm form-control" ng-model="row.entity.RESPONSIBILITY" required
        //            ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
        //        </select>`
        //},
       
        {
            name: 'RESPONSIBILITY', displayName: 'Responsible',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init name="RESPONSIBILITY" style="width: 100%" class="pl-sm form-control" ng-model="row.entity.RESPONSIBILITY" required
                ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.getAvailableUsers(row.entity)">
            </select>`
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date',
            enableFiltering: false,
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
            enableFiltering: false,
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewCoRow()" ng-disabled="grid.appScope.disableSubmitBtn">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeCoRow(row.entity)" type="button" class="btn btn-outline-danger mb-1" ng-disabled="grid.appScope.disableSubmitBtn"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]
    $scope.coGridOptionsList.data = [];
    $scope.getAvailableUsers = function (currentRow) {
        // If this is the first time loading users, store the original list
        if ($scope.originalResponsibleUsers1.length === 0) {
            $scope.originalResponsibleUsers1 = angular.copy($scope.ResponsibleUsers);
        }

        // Get all currently selected users except for the current row
        const selectedUsers = $scope.coGridOptionsList.data
            .filter(row => row !== currentRow && row.RESPONSIBILITY)
            .map(row => row.RESPONSIBILITY);

        // Return only users that aren't selected in other rows
        return $scope.originalResponsibleUsers1.filter(user =>
            !selectedUsers.includes(user.USER_ID));
    };

    // Function to handle user selection change
    $scope.updateAvailableUsers = function (row) {
        // Force refresh of other dropdowns
        $scope.$apply();
    };
    $scope.addNewCoRow = function () {
        $scope.coGridOptionsList.data.push({});
        $scope.rowNumberGenerateCo();
    }
    $scope.addNewCoRow = function () {
        if (!$scope.coGridOptionsList.data) {
            $scope.coGridOptionsList.data = [];
        }

        // Add a new row
        $scope.coGridOptionsList.data.push({

        });

        // Update row numbers
        $scope.rowNumberGenerateCo();
        console.log('New row added:', $scope.coGridOptionsList.data);
    };
   
    $scope.removeCoRow = function (rowEntity) {
        var index = $scope.coGridOptionsList.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.coGridOptionsList.data.splice(index, 1);
        }
        $scope.rowNumberGenerateCo();
    };
    $scope.rowNumberGenerateCo = function () {
        for (let i = 0; i < $scope.coGridOptionsList.data.length; i++) {
            $scope.coGridOptionsList.data[i].ROW_NO = i + 1;
        }
    }

    //Corrective Action Starts
    $scope.caGridOptionsList = gridregistrationservice.GridRegistration("grid 2");
    $scope.caGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.caGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION', displayName: 'Action', width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="ACTION" rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.ACTION" class="pl-sm form-control">
                </textarea>`
        },

        //{
        //    name: 'RESPONSIBILITY', displayName: 'Responsible',
        //    enableFiltering: false,
        //    cellTemplate:
        //        `<select select2-init name="RESPONSIBILITY" style="width: 100%" class="pl-sm form-control" ng-model="row.entity.RESPONSIBILITY" required
        //            ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
        //        </select>`
        //},
        {
            name: 'RESPONSIBILITY', displayName: 'Responsible',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init name="RESPONSIBILITY" style="width: 100%" class="pl-sm form-control" ng-model="row.entity.RESPONSIBILITY" required
                ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.getAvailableUsers2(row.entity)">
            </select>`
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date',
            enableFiltering: false,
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
            enableFiltering: false,
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewCaRow()" ng-disabled="grid.appScope.disableSubmitBtn">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeCaRow(row.entity)" type="button" class="btn btn-outline-danger mb-1" ng-disabled="grid.appScope.disableSubmitBtn"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]
    $scope.caGridOptionsList.data = [];
    $scope.getAvailableUsers2 = function (currentRow) {
        // If this is the first time loading users, store the original list
        if ($scope.originalResponsibleUsers2.length === 0) {
            $scope.originalResponsibleUsers2 = angular.copy($scope.ResponsibleUsers);
        }

        // Get all currently selected users except for the current row
        const selectedUsers = $scope.caGridOptionsList.data
            .filter(row => row !== currentRow && row.RESPONSIBILITY)
            .map(row => row.RESPONSIBILITY);

        // Return only users that aren't selected in other rows
        return $scope.originalResponsibleUsers2.filter(user =>
            !selectedUsers.includes(user.USER_ID));
    };

    // Function to handle user selection change
    $scope.updateAvailableUsers = function (row) {
        // Force refresh of other dropdowns
        $scope.$apply();
    };
    $scope.addNewCaRow = function () {
        $scope.caGridOptionsList.data.push({});
        $scope.rowNumberGenerateCa();
    }
    $scope.addNewCaRow = function () {
        if (!$scope.caGridOptionsList.data) {
            $scope.caGridOptionsList.data = [];
        }

        // Add a new row
        $scope.caGridOptionsList.data.push({

        });

        // Update row numbers
        $scope.rowNumberGenerateCa();
        console.log('New row added:', $scope.caGridOptionsList.data);
    };
    $scope.removeCaRow = function (rowEntity) {
        var index = $scope.caGridOptionsList.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.caGridOptionsList.data.splice(index, 1);
        }
        $scope.rowNumberGenerateCa();
    };
    $scope.rowNumberGenerateCa = function () {
        for (let i = 0; i < $scope.caGridOptionsList.data.length; i++) {
            $scope.caGridOptionsList.data[i].ROW_NO = i + 1;
        }
    }

    //Preventive Action Starts
    $scope.paGridOptionsList = gridregistrationservice.GridRegistration("grid 3");
    $scope.paGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.paGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION', displayName: 'Action', width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="ACTION" rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.ACTION" class="pl-sm form-control">
                </textarea>`
        },

        //{
        //    name: 'RESPONSIBILITY', displayName: 'Responsible',
        //    enableFiltering: false,
        //    cellTemplate:
        //        `<select select2-init name="RESPONSIBILITY" style="width: 100%" class="pl-sm form-control" ng-model="row.entity.RESPONSIBILITY" required
        //            ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
        //        </select>`
        //},
        {
            name: 'RESPONSIBILITY', displayName: 'Responsible',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init name="RESPONSIBILITY" style="width: 100%" class="pl-sm form-control" ng-model="row.entity.RESPONSIBILITY" required
                ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.getAvailableUsers3(row.entity)">
            </select>`
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date',
            enableFiltering: false,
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
            enableFiltering: false,
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewPaRow()" ng-disabled="grid.appScope.disableSubmitBtn">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removePaRow(row.entity)" type="button" class="btn btn-outline-danger mb-1" ng-disabled="grid.appScope.disableSubmitBtn"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]
    $scope.paGridOptionsList.data = [];
    $scope.getAvailableUsers3 = function (currentRow) {
        // If this is the first time loading users, store the original list
        if ($scope.originalResponsibleUsers3.length === 0) {
            $scope.originalResponsibleUsers3 = angular.copy($scope.ResponsibleUsers);
        }

        // Get all currently selected users except for the current row
        const selectedUsers = $scope.paGridOptionsList.data
            .filter(row => row !== currentRow && row.RESPONSIBILITY)
            .map(row => row.RESPONSIBILITY);

        // Return only users that aren't selected in other rows
        return $scope.originalResponsibleUsers3.filter(user =>
            !selectedUsers.includes(user.USER_ID));
    };

    // Function to handle user selection change
    $scope.updateAvailableUsers = function (row) {
        // Force refresh of other dropdowns
        $scope.$apply();
    };
    $scope.addNewPaRow = function () {
        $scope.paGridOptionsList.data.push({});
        $scope.rowNumberGeneratePa();
    }
    $scope.addNewPaRow = function () {
        if (!$scope.paGridOptionsList.data) {
            $scope.paGridOptionsList.data = [];
        }

        // Add a new row
        $scope.paGridOptionsList.data.push({

        });

        // Update row numbers
        $scope.rowNumberGeneratePa();
        console.log('New row added:', $scope.paGridOptionsList.data);
    };
    $scope.removePaRow = function (rowEntity) {
        var index = $scope.paGridOptionsList.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.paGridOptionsList.data.splice(index, 1);
        }
        $scope.rowNumberGeneratePa();
    };
    $scope.rowNumberGeneratePa = function () {
        for (let i = 0; i < $scope.paGridOptionsList.data.length; i++) {
            $scope.paGridOptionsList.data[i].ROW_NO = i + 1;
        }
    }

    //Functional  Approvar
    $scope.gridOptions2 = gridregistrationservice.GridRegistration("grid 4");

    $scope.gridOptions2.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptions2.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'APPROVER_ID',
            field: 'APPROVER_ID',
            enableColumnMenus: false,
            displayName: 'Name',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init name="APPROVER_ID" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser2(row.entity)"
                ng-model="row.entity.APPROVER_ID" required style="width: 100%"
                    ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.FuntionalUsers">
                </select>`
        },
        { name: 'DESIGNATION', displayName: 'Designation', enableFiltering: false, width: '15%' },
        { name: 'DEPARTMENT', displayName: 'Department', enableFiltering: false, width: '20%' },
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
        var user = $scope.FuntionalUsers.find(obj => obj.USER_ID === rowEntity.APPROVER_ID)
        rowEntity.EMPLOYEE_NAME = user?.USER_NAME;
        rowEntity.DESIGNATION = user?.DESIGNATION;
        rowEntity.DEPARTMENT = user?.DEPARTMENT;
        rowEntity.FUNCTIONAL_APPROVER_EMAIL = user?.EMAIL;
        rowEntity.USER_TYPE_ID = user?.USER_TYPE_ID;
    }
    //Approver grid Ends

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Deviation Filter Data");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'DEVIATION_NO', displayName: 'Deviation No', width: '12%' },
        { name: 'OCCURRENCE_DATE', displayName: 'Occurrence Date', width: '10%' },
        { name: 'FACTORY', displayName: 'Deviation Area', width: '17%' },
        { name: 'TITLE_OF_DEVIATION', displayName: 'Title', width: '17%' },
        { name: 'CLASSIFICATION', displayName: 'Classification', width: '15%' },
        { name: 'RAISE_BY_NAME', displayName: 'Deviation Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];
    $scope.EditListItem = function (entity) {
        let objectExists = $scope.deviations.some(obj => obj.DEVIATION_NO == entity.DEVIATION_NO);
        if (!objectExists) {
            $scope.deviations.push({ DEVIATION_NO: entity.DEVIATION_NO, TITLE_OF_DEVIATION: entity.TITLE_OF_DEVIATION });
        }
        InvestigationOutcomeService.getAttachment(entity.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });

        InvestigationOutcomeService.getAssessmentData($scope.model.DEVIATION_NO).then(response => {
            $scope.initialAssessment = { ...$scope.initialAssessment, ...response.data[0] };
        });
        $scope.GetReviewData(entity.DEVIATION_NO);
        $scope.BackToForm();
        $timeout(function () {
            $scope.model.DEVIATION_NO = entity.DEVIATION_NO;
            $('.select2-single').val(entity.DEVIATION_NO).trigger('change');
            $scope.$apply();
        });
        $scope.SaveBtnText = "Update";
    }
    $scope.Search = function () {
        $scope.listBlockShow = true;
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.LoadData = function () {
        InvestigationOutcomeService.getCompliantReviews().then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
            })
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }
    $scope.ClearForm = function () {
        window.location.href = "/Deviation/InvestigationCapa/Index";
    }
    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        InvestigationOutcomeService.GetFilteredReview(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.OCCURRENCE_DATE = $filter("date")(e.OCCURRENCE_DATE, 'dd/MM/yyyy');
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }
    $scope.ConvertDate = function (date) {
        var dt = date?.split('/');
        if (dt != null && dt.length > 0) {
            return dt[2] + "/" + dt[1] + "/" + dt[0];
        }
        else
            return null;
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
