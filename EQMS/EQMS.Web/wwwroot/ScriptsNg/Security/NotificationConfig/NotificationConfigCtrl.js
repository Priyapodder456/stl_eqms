ngApp.controller('ngNotificationCtrl', ['$scope', 'NotificationConfigServices', 'notificationservice', 'gridregistrationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, NotificationConfigServices, notificationservice, gridregistrationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'
    $scope.model = {}
    $scope.Users = []

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Notification Data");

    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'MENU_ID', displayName: 'MENU_ID', visible: false },
        { name: 'MENU_NAME', displayName: 'Menu', width: '20%' },
        {
            name: 'EMAILS', displayName: 'Emails Notification', width: '40%',
            cellTemplate: '<input ng-model="row.entity.EMAILS" style="height: 100% !important;" placeholder="EX: example1@squaregroup.com;example2@squaregroup.com" />'
        },
        {
            name: 'SYSTEM_NOTIFICATIONS', displayName: 'System Notification', width: '35%',
            cellTemplate: `<select class="form-control select2-single" ng-model="row.entity.SYSTEM_NOTIFICATIONS_VW" multiple ng-change="grid.appScope.OnChangeNotiUser(row.entity)">
					<option ng-repeat="employee in grid.appScope.Users" value="{{employee.USER_ID}}">{{employee.EMPLOYEE_NAME}}</option>
				</select>`
        },
        //{ name: 'Action', displayName: 'Status', width: '10%', pinnedRight: true },
    ]
    $scope.gridOptionsList.data = [];

    $scope.OnChangeNotiUser = function (entity) {
        entity.SYSTEM_NOTIFICATIONS = entity.SYSTEM_NOTIFICATIONS_VW.join(',')
    }

    $scope.LoadData = function (companyId) {
        $scope.showLoader = true;

        NotificationConfigServices.GetUsers().then(response => {
            $scope.Users = response.data;

            setTimeout(() => {
                $('select.select2-single').select2()
            }, 100)
        })

        NotificationConfigServices.GetNotificationConfigurations().then(function (data) {
            $scope.gridOptionsList.data = data.data;
            $scope.gridOptionsList.data.forEach((e, index) => {
                e.ROW_NO = index + 1;
                e.SYSTEM_NOTIFICATIONS_VW = e.SYSTEM_NOTIFICATIONS?.split(",")
            })
            $scope.showLoader = false;
        }, function (error) {
            alert(error);

            $scope.showLoader = false;
        });
    }
    $scope.LoadData();
    $scope.SaveData = function () {
        $scope.showLoader = true;
        NotificationConfigServices.AddOrUpdate($scope.gridOptionsList.data).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            $scope.showLoader = false;
        })
    }
}]);