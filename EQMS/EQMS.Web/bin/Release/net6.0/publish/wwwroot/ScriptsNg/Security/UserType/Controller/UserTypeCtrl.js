ngApp.controller('ngGridCtrl', ['$scope', 'UserTypeServices', 'permissionProvider', 'notificationservice', 'gridregistrationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, UserTypeServices, permissionProvider, notificationservice, gridregistrationservice, $http, $log, $filter, $timeout, $interval, $q) {

    $scope.model = {}
    $scope.showloader = false;
    $scope.editMode = false;

    $scope.Reset = function () {
        $scope.model.TYPE_NAME = "";
        $scope.model.ID = 0;
    }

    $scope.gridOptionsList = (gridregistrationservice.GridRegistration("User Type List"));
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { field: 'ROW_NO', displayName: 'Sl.', width: '50' },
        { field: 'ID', displayName: 'ID', width: '50' },
        { field: 'TYPE_NAME', displayName: 'Type', width: '75%' },
        {
            field: 'Action', displayName: 'Action', width: '20%',
            cellTemplate:
                `<div style="margin:1px;">
                    <button style="margin-bottom: 5px;" ng-click="grid.appScope.Edit(row.entity)" type="button" class="btn btn-outline-primary mb-1">Edit</button>
                    <button style="margin-bottom: 5px;"  ng-click="grid.appScope.Delete(row.entity)" type="button" class="btn btn-outline-danger mb-1">Delete</button>
                </div>`
        }
    ]

    $scope.Edit = function (entity) {
        $scope.model.ID = entity.ID;
        $scope.model.TYPE_NAME = entity.TYPE_NAME;
        $scope.editMode = true;
    }

    $scope.Delete = function (entity) {
        if (window.confirm("Are you sure?")) {
            UserTypeServices.Delete(entity.ID).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    $scope.LoadData();
                }
            })
        }
    }


    permissionProvider.GetPermissionData($scope.model, "UserType", "Index");

    $scope.LoadData = function () {
        UserTypeServices.LoadData().then(response => {
            $scope.gridOptionsList.data = response.data
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => e.ROW_NO = ++sl);
        })
    }
    $scope.LoadData();
    $scope.SaveData = function () {
        UserTypeServices.AddOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model.ID = response.data.Data.ID;
                $scope.LoadData();
                $scope.Reset();
            }
        })
    }
}]);