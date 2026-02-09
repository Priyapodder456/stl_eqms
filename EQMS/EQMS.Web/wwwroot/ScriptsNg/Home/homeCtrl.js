ngApp.controller('ngHomeCtrl', ['$scope', 'homeService', function ($scope, homeService) {
    'use strict'

    $scope.siteCode = 'All';
    // Initialize the controller
    $scope.init = function () {
        homeService.GetData().then(function (response) {
            $scope.data = response.data;
        }, function (error) {
            console.error('Error fetching data:', error);
        });

        homeService.GetSites().then(response => {
            $scope.sites = response.data
        })
    };
    // Call the init function to load data
    $scope.init();

    $scope.OnChangeSite = function () {
        homeService.GetData($scope.siteCode).then(response => {
            $scope.data = response.data
        })
    }
}])