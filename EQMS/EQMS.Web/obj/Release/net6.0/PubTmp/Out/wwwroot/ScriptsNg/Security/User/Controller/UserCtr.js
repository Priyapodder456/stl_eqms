ngApp.controller('ngGridCtrl', ['$scope', 'UserServices', 'permissionProvider', 'CompanyService', 'notificationservice', 'gridregistrationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, UserServices, permissionProvider, CompanyService, notificationservice, gridregistrationservice, $http, $log, $filter, $timeout, $interval, $q) {
    $scope.model = {
        USER_ID: 0,
        USER_NAME: '',
        COMPANY_ID: 0,
        DEPOT_ID: 0,
        EMPLOYEE_ID: '',
        EMPLOYEE_NAME: '',
        STATUS: "Active",
        EMAIL: ''
    }

    $scope.CompanyData = [];
    $scope.DepotData = [];
    $scope.UserTypeData = [];
    $scope.EmployeeData = [];

    $scope.gridOptionsList = (gridregistrationservice.GridRegistration("User Ctr"));
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.CompanyDataLoad = function () {
        CompanyService.GetCompanyList().then(function (data) {
            $scope.CompanyData = data.data;
        }, function (error) {
        });
    }

    $scope.CompanyLoad = function () {
        $scope.showLoader = true;

        CompanyService.GetCompany().then(function (data) {
            $scope.model.COMPANY_ID = parseInt(data.data);
            $scope.model.COMPANY_SEARCH_ID = parseInt(data.data);
            $interval(function () {
                $('#COMPANY_ID').trigger('change');
            }, 800, 4);

            $scope.showLoader = false;
        }, function (error) {
            alert(error);

            $scope.showLoader = false;
        });
    }
    $scope.DepotDataLoad = function () {
        CompanyService.GetDepotList().then(function (data) {
            $scope.DepotData = data.data;
        }, function (error) {
        });
    }
    $scope.LoadUserTypeData = function () {
        UserServices.GetUserType().then(response => {
            $scope.UserTypeData = response.data;
        })

    }
    $scope.typeaheadSelectedCompany = function (entity) {
        $scope.model.COMPANY_ID = entity.COMPANY_ID;
        $scope.DepotDataLoad();
    };
    $scope.DataLoad = function () {
        $scope.showLoader = true;
        UserServices.LoadData().then(function (data) {
            $scope.gridOptionsList.data = data.data;
            $scope.ParantData = data.data;

            $scope.showLoader = false;
        }, function (error) {
            alert(error);

            $scope.showLoader = false;
        });
    }
    $scope.ClearForm = function () {
        $scope.model.USER_ID = 0;
        $scope.model.USER_NAME = "";
        $scope.model.COMPANY_ID = 0;
        $scope.model.DEPOT_ID = 0;
        $scope.model.USER_TYPE_ID = "";
        $scope.model.EMPLOYEE_ID = 0;
        $scope.model.EMAIL = "";
        $scope.model.STATUS = "Active";
    }

    $scope.Statuses = ["Active", "Inactive"]

    $scope.GetPermissionData = function () {
        $scope.showLoader = true;

        $scope.permissionReqModel = {
            Controller_Name: 'User',
            Action_Name: 'Index'
        }
        permissionProvider.GetPermission($scope.permissionReqModel).then(function (data) {
            $scope.getPermissions = data.data;
            $scope.model.ADD_PERMISSION = $scope.getPermissions.ADD_PERMISSION;
            $scope.model.EDIT_PERMISSION = $scope.getPermissions.EDIT_PERMISSION;
            $scope.model.DELETE_PERMISSION = $scope.getPermissions.DELETE_PERMISSION;
            $scope.model.LIST_VIEW = $scope.getPermissions.LIST_VIEW;
            $scope.model.DETAIL_VIEW = $scope.getPermissions.DETAIL_VIEW;
            $scope.model.DOWNLOAD_PERMISSION = $scope.getPermissions.DOWNLOAD_PERMISSION;
            $scope.model.USER_TYPE = $scope.getPermissions.useR_TYPE;
            $scope.showLoader = false;
        }, function (error) {
            alert(error);

            $scope.showLoader = false;
        });
    }

    $scope.DataLoad();
    $scope.GetPermissionData();
    $scope.LoadUserTypeData();
    $scope.CompanyDataLoad();
    $scope.DepotDataLoad(0);
    //$scope.CompanyLoad();

    $scope.gridOptionsList.columnDefs = [
        {
            name: 'SL', field: 'ROW_NO', enableFiltering: false, width: 50
        },

        {
            name: 'USER_ID', field: 'USER_ID', visible: false
        },

        {
            name: 'COMPANY_ID', field: 'COMPANY_ID', visible: false
        },

        {
            name: 'USER_NAME', field: 'USER_NAME', displayName: 'User Name', enableFiltering: true, width: '13%'
        },

        {
            name: 'EMPLOYEE_NAME', field: 'EMPLOYEE_NAME', displayName: 'Employee Name', visible: true, enableFiltering: true, width: ' 18%'
        },

        {
            name: 'EMAIL', field: 'EMAIL', displayName: 'Email', enableFiltering: true, width: '25%'
            /* , cellTemplate:'<input required="required"  type="text"  ng-model="row.entity.EMAIL"  class="pl-sm" />'*/
        },

        {
            name: 'USER_PASSWORD', field: 'USER_PASSWORD', displayName: 'Password', visible: false, enableFiltering: true, width: '25%'
        },

        {
            name: 'EMPLOYEE_ID', field: 'EMPLOYEE_ID', displayName: 'Employee Id', visible: false, enableFiltering: true, width: ' 10%'
            /*, cellTemplate:'<input required="required"  type="text"  ng-model="row.entity.EMPLOYEE_ID"  class="pl-sm" />'*/
        },

        {
            name: 'USER_TYPE', field: 'USER_TYPE', displayName: 'User Type', enableFiltering: true, visible: true, width: '15%'
        },

        {
            name: 'DEPOT_ID', field: 'DEPOT_ID', displayName: 'Depot Id', enableFiltering: true, visible: false, width: '10%'
        },

        {
            name: 'DEPOT_NAME', field: 'DEPOT_NAME', displayName: 'Depot Name', enableFiltering: true, visible: true, width: '15%'
        },

        {
            name: 'STATUS', field: 'STATUS', displayName: 'Status', enableFiltering: true, visible: true, width: '10%'
        },

        {
            name: 'COMPANY_NAME', field: 'COMPANY_NAME', displayName: 'Company', enableFiltering: true, visible: false, width: ' 22%'
        }

    ];

    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditData(row.entity)\" title=\"Please double click to update. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.EditData = function (entity) {
        $scope.model.USER_ID = entity.USER_ID;
        $scope.model.USER_PASSWORD = entity.USER_PASSWORD;
        $scope.model.USER_NAME = entity.USER_NAME;
        $scope.model.EMAIL = entity.EMAIL;
        $scope.model.EMPLOYEE_ID = entity.EMPLOYEE_ID.toString();
        $scope.model.EMPLOYEE_NAME = entity.EMPLOYEE_NAME.toString();
        $scope.model.USER_TYPE_ID = entity.USER_TYPE_ID?.toString();
        $scope.model.DEPOT_ID = entity.DEPOT_ID.toString();
        $scope.model.STATUS = entity.STATUS;
        $scope.model.DEPARTMENT = entity.DEPARTMENT;
        $scope.model.DESIGNATION = entity.DESIGNATION;
        $scope.model.USER_TYPE_ID_VW = entity.USER_TYPE_ID?.split(',')?? [];

        setTimeout(function () {
            $('#USER_TYPE_ID_VW').trigger('change');
        }, 10);
    }


    $scope.OnChangeUserType = function () {
        $scope.model.USER_TYPE_ID = $scope.model.USER_TYPE_ID_VW.join(',');
    }


    $scope.SaveData = function () {
        $scope.showLoader = true;
        $scope.model.DEPOT_ID = parseInt($scope.model.DEPOT_ID);
        //model.EMPLOYEE_ID = parseInt(model.EMPLOYEE_ID);
        UserServices.AddOrUpdate($scope.model).then(function (data) {
            $scope.model.DEPOT_ID = $scope.model.DEPOT_ID.toString();
            //$scope.model.EMPLOYEE_ID = $scope.model.EMPLOYEE_ID.toString();

            notificationservice.Notification(data.data, 1, 'Temporary password sent to your mail. !!');

            if (data.data == 1) {
                $scope.showLoader = false;
                $scope.DataLoad();
                $scope.model.Name = "";
                $scope.model.SerialNo = "";
            }
            else {
                $scope.showLoader = false;
            }
        });
    }

    $scope.ActivateMenu = function (Id) {
        $scope.showLoader = true;
        MenuMasterServices.ActivateMenu(Id).then(function (data) {
            notificationservice.Notification(data.data, 1, 'Activated the selected category !!');
            if (data.data == 1) {
                $scope.showLoader = false;
                $scope.DataLoad();
            }
            else {
                $scope.showLoader = false;
            }
        });
    }

    $scope.DeactivateMenu = function (Id) {
        $scope.showLoader = true;
        MenuMasterServices.DeactivateMenu(Id).then(function (data) {
            notificationservice.Notification(data.data, 1, 'Deactivated the selected category !!');
            if (data.data == 1) {
                $scope.showLoader = false;
                $scope.DataLoad();
            }
            else {
                $scope.showLoader = false;
            }
        });
    }
    $scope.DeleteMenu = function (Id) {
        $scope.showLoader = true;
        if (window.confirm("Are you sure to delete this Menu Category?")) {
            MenuMasterServices.DeleteMenu(Id).then(function (data) {
                notificationservice.Notification(data.data, 1, 'Deleted the selected category !!');
                if (data.data == 1) {
                    $scope.showLoader = false;
                    $scope.DataLoad();
                }
                else {
                    $scope.showLoader = false;
                }
            });
        }
    }
}]);