ngApp.controller('ngGridCtrl', ['$scope', 'HttpService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, HttpService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.model = {}
    $scope.modelDefault = {}
    $scope.deviations = [];
    $scope.filterData = {}
    $scope.complaint = {};
    $scope.listBlockShow = false;
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.FuntionalUsers = [];
    $scope.originalResponsibleUsers1 = [];
    $scope.SaveBtnText = "Save";
    $scope.filteredDeviationNumbers = [];

    $scope.GetEmployeename = function () {
        HttpService.GetEmployeename().then(response => {
            $scope.model.ASSESS_BY = response.data
        })
    }
    $scope.GetEmployeename();
      
    $scope.GetReviewData = function (mstId) {
        HttpService.GetReviewData(mstId).then(response => {
            if (response.data.length != 0) {
                $scope.model = { ...$scope.model, ...response.data[0] }
                $scope.SaveBtnText = "Update";
                $scope.gridOptions2.data = response.data; 
                var sl = 0;
                $scope.gridOptions2.data.forEach(e => {
                    e.ROW_NO = ++sl;
                })
            } else {
                $scope.model = {
                    ...$scope.model, ...$scope.modelDefault,
                    MST_ID: $scope.model.MST_ID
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
        HttpService.GetAllUser().then(response => {
            $scope.FuntionalUsers = response.data;
        })
    }
    $scope.UserData();
    $scope.Print = function () {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=2"
            + "&DEVIATION_NO=" + $scope.model.DEVIATION_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }
    
    $scope.SaveData = function () {
        var valid = true;

        // Check if NAME is provided
        if (permissionProvider.IsNullorEmpty($scope.model.NAME)) {
            notificationservice.Notification("Name is required. Fill the form properly!", false, "");
            $scope.showLoader = false;
            return;
        }
        // Check if grid data is empty
        if ($scope.gridOptions2.data.length === 0) {
            notificationservice.Notification("Email list cannot be empty", false);
            $scope.showLoader = false;
            return;
        }

        // Check for duplicate emails
        const emails = $scope.gridOptions2.data.map(x => x.EMAIL.toLowerCase());
        const duplicateEmails = emails.filter((email, index) => emails.indexOf(email) !== index);

        if (duplicateEmails.length > 0) {
            notificationservice.Notification("Duplicate email addresses are not allowed!", false);
            $scope.showLoader = false;
            return;
        }

        // Validate EMAIL fields in grid data
        let emailInvalid = $scope.gridOptions2.data.some((x) => permissionProvider.IsNullorEmpty(x.EMAIL));
        if (emailInvalid) {
            notificationservice.Notification("Please provide Email for all entries", false);
            $scope.showLoader = false;
            return;
        }


        // Prepare data for saving
        $scope.model.FUNCTIONAL_APPROVERs = [...$scope.gridOptions2.data];
        $scope.model.EMAIL_GROUP_DTLs = $scope.gridOptions2.data.map((item) => ({
            ...item,
        }));

        // Save data via HttpService
        HttpService.AddOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model = { ...$scope.model, ...response.data.Data }
                $scope.SaveBtnText = "Update";
            }
        });
    }
        
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y';
        $scope.SaveData();
    }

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
            width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init name="USER_ID" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser2(row.entity)"
             ng-model="row.entity.USER_ID" required style="width: 100%"
                 ng-options="user.USER_ID as (user.EMPLOYEE_NAME+ ' (' + user.DESIGNATION + ')') for user in grid.appScope.getAvailableUsers(row.entity)">
             </select>`
        },
        {
            name: 'EMAIL',
            field: 'EMAIL',
            displayName: 'Email',
            enableFiltering: false,
            width: '50%',
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +'Email <sup style="color: red;">*</sup>' +'</div>',
            cellTemplate: `<input type="email" class="form-control" ng-model="row.entity.EMAIL" style="width: 100%;" placeholder="Enter email">`
        },     
        { name: 'DEPARTMENT', displayName: 'Department', enableFiltering: false, width: '15%' },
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
    $scope.getAvailableUsers = function (currentRow) {
        // If this is the first time loading users, store the original list
        if ($scope.originalResponsibleUsers1.length === 0) {
            $scope.originalResponsibleUsers1 = angular.copy($scope.FuntionalUsers);
        }

        // Get all currently selected users except for the current row
        const selectedUsers = $scope.gridOptions2.data
            .filter(row => row !== currentRow && row.USER_ID)
            .map(row => row.USER_ID);

        // Return only users that aren't selected in other rows
        return $scope.originalResponsibleUsers1.filter(user =>
            !selectedUsers.includes(user.USER_ID));
    };
    // Function to handle user selection change
    $scope.updateAvailableUsers = function (row) {
        // Force refresh of other dropdowns
        $scope.$apply();
    };
    $scope.addNewRow2 = function () {
        $scope.gridOptions2.data.unshift({
            // DTL_ID: 0
        });
        // Update row numbers
        for (let i = 0; i < $scope.gridOptions2.data.length; i++) {
            $scope.gridOptions2.data[i].ROW_NO = i + 1;
        }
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
        rowEntity.USER_ID = user?.USER_ID;
        rowEntity.DESIGNATION = user?.DESIGNATION;
        rowEntity.DEPARTMENT = user?.DEPARTMENT;
        rowEntity.EMAIL = user?.EMAIL;
        rowEntity.USER_TYPE_ID = user?.USER_TYPE_ID;
    }
    
    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Deviation Data");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'NAME', displayName: 'Group Name', width: '7%' },
        { name: 'EMAIL', displayName: 'Email', width: '90%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        let objectExists = $scope.deviations.some(obj => obj.MST_ID == entity.MST_ID);
        if (!objectExists) {
            // Push the object into the array
            $scope.deviations.push({ MST_ID: entity.MST_ID });
        }
        $scope.GetReviewData(entity.MST_ID);
        $scope.BackToForm();
        $timeout(function () {
            $scope.model.MST_ID = entity.MST_ID;
            $('.select2-single').val(entity.MST_ID).trigger('change');
            $scope.$apply(); // Manually trigger the digest cycle
        });
        $scope.SaveBtnText = "Update";
    }    
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.LoadData = function () {
        HttpService.GetEmployeename().then(response => {
            $scope.model.ASSESS_BY_NAME = response.data;
        })

    }
    $scope.LoadData();
    $scope.ClearForm = function () {
        window.location.href = "/Security/EmailAndNotification/Index";
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        var data = {
            ...$scope.filterData,
        }
        HttpService.GetFilteredReview(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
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
