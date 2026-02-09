ngApp.controller('ngGridCtrl', ['$scope', 'UserPasswordServices', 'permissionProvider', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, UserPasswordServices, permissionProvider, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    $scope.model = { }
    $scope.users = []

    UserPasswordServices.GetUsers().then(response => {
        $scope.users = response.data
    })

    $scope.OnChangeUser = function () {
        UserPasswordServices.GetPassword($scope.model.USER_ID).then(response => {
            $scope.model.PASSWORD = response.data;
        })
    }

    $scope.Save = function () {
        UserPasswordServices.SaveChanges($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
        })
    }

}]);