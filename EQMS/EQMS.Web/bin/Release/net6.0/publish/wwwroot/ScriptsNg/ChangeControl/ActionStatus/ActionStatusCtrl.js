ngApp.controller('ngGridCtrl', ['$scope', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'

    $scope.filterData = {
        SUBMIT_STATUS: 'Y'
    }

    FilterService.GetComplainNature().then(response => {
        $scope.NatureOfChanges = response.data;
    })

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Change Controll List");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'CC_RAISE_NO', displayName: 'CC No', width: '10%' },
        { name: 'PRODUCT', displayName: 'Product', width: '15%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '15%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Change Nature', width: '12%' },
        { name: 'ACTION', displayName: 'Action', width: '20%' },
        { name: 'TARGET_DATE', displayName: 'Target Date', width: '10%' },
        { name: 'STATUS', displayName: 'Status' }
    ]
    $scope.gridOptionsList.data = [];


    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.convertToDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.convertToDate($scope.filterData?.END_DATE_VW)
        }
        Service.GetActions(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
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
}])
