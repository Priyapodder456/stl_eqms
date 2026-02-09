ngApp.controller('ngGridCtrl', ['$scope', 'CompanyService', 'permissionProvider', 'notificationservice', 'gridregistrationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, CompanyService, permissionProvider, notificationservice, gridregistrationservice, $http, $log, $filter, $timeout, $interval, $q) {


    $scope.model = {
        COMPANY_ID: 0,
        COMPANY_CODE: '',
        COMPANY_NAME: '',
        COMPANY_SHORT_NAME: '',
        COMPANY_ADDRESS1: '',
        COMPANY_ADDRESS1: '',
        STATUS: 'Active'
    }

    $scope.gridOptionsList = (gridregistrationservice.GridRegistration("Company List"));


    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.DataLoad = function () {
        $scope.showLoader = true;
        CompanyService.GetCompanyList().then(function (data) {
            $scope.gridOptionsList.data = data.data;
            for (var i = 0; i < $scope.gridOptionsList.data.length; i++) {
                $scope.gridOptionsList.data[i].ROW_NO = i + 1;
            }
            $scope.showLoader = false;
        }, function (error) {
            alert(error);

            $scope.showLoader = false;
        });
    }
    $scope.ClearForm = function () {

        $scope.model.COMPANY_ID = 0;
        $scope.model.COMPANY_CODE = '';
        $scope.model.COMPANY_NAME = '';
        $scope.model.COMPANY_SHORT_NAME = '';
        $scope.model.COMPANY_ADDRESS1 = '';
        $scope.model.COMPANY_ADDRESS2 = '';
        $scope.model.STATUS = '';
    }


    $scope.Statuses = ["Active", "Inactive"]

    $scope.GetPermissionData = function () {
        $scope.showLoader = true;

        $scope.permissionReqModel = {
            Controller_Name: 'Company',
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

            $scope.showLoader = false;
        }, function (error) {
            alert(error);

            $scope.showLoader = false;
        });
    }

    $scope.DataLoad();
    $scope.GetPermissionData();

    $scope.gridOptionsList.columnDefs = [
        { name: 'SL', field: 'ROW_NO', enableFiltering: false, width: 40 },
        { name: 'COMPANY_ID', field: 'COMPANY_ID', visible: false },
        { name: 'ID', field: 'ID', visible: false },
        { name: 'COMPANY_CODE', field: 'COMPANY_CODE', displayName: 'Company Code', enableFiltering: false, width: '10%' },     
        { name: 'COMPANY_NAME', field: 'COMPANY_NAME', displayName: 'Company Name', enableFiltering: false, width: '20%' } ,     
        { name: 'COMPANY_SHORT_NAME', field: 'COMPANY_SHORT_NAME', displayName: 'Short Name', enableFiltering: false, width: '10%' },       
        { name: 'COMPANY_ADDRESS1', field: 'COMPANY_ADDRESS1', displayName: 'Address 1', enableFiltering: false, width: '25%' } ,      
        { name: 'COMPANY_ADDRESS2', field: 'COMPANY_ADDRESS2', displayName: 'Address 2', enableFiltering: false, width: ' 20%' }  ,     
        { name: 'STATUS', field: 'STATUS', displayName: 'Status', enableFiltering: false, width: ' 10%' }        
    ];

    $scope.EditData = function (entity) {
        $scope.model.ID = entity.ID;
        $scope.model.COMPANY_ID = entity.COMPANY_ID;
        $scope.model.COMPANY_CODE = entity.COMPANY_CODE;
        $scope.model.COMPANY_NAME = entity.COMPANY_NAME;
        $scope.model.COMPANY_SHORT_NAME = entity.COMPANY_SHORT_NAME;
        $scope.model.COMPANY_ADDRESS1 = entity.COMPANY_ADDRESS1;
        $scope.model.COMPANY_ADDRESS2 = entity.COMPANY_ADDRESS2;
        $scope.model.STATUS = entity.STATUS;
        //$scope.SaveData($scope.model);
    }
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditData(row.entity)\" title=\"Please double click to update. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.SaveData = function (model) {
        $scope.showLoader = true;

        CompanyService.AddOrUpdate(model).then(function (data) {
            notificationservice.Notification(data.data, 1, 'Data Save Successfully !!');
            if (data.data == 1) {
                $scope.showLoader = false;
                $scope.DataLoad();
                $scope.model.Name = "";
                $scope.model.SerialNo = "";
                $scope.ClearForm();
            }
            else {
                $scope.showLoader = false;
            }
        });
    }
}]);