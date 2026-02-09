ngApp.controller('ngGridCtrl', ['$scope', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'

    $scope.filterData = {}
    $scope.Areas = [];
    $scope.Locations = [];
    $scope.ComplainNatures = [];
    $scope.showDetails = false;
    $scope.model = {}

    Service.GetDeviationNumbers().then(response => {
        $scope.Deviations = response.data
    })

    $scope.ConvertDate = function (date) {
        var dt = date?.split('/');
        if (dt != null && dt.length > 0) {
            return dt[2] + "/" + dt[1] + "/" + dt[0];
        }
        else
            return null;
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }

        Service.GetDeviations(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            let status = data.SUBMIT_STATUS == 'N' ? 'Draft' : data.SUBMIT_STATUS == 'Y' ? "Submitted" : "All"
            $scope.gridOptionsList.data = $scope.gridOptionsList.data.filter(e => e.DEVIATION_STATUS?.includes(status) || status == "All")
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
            })
        })
    }

    $scope.GetCAPADeviationList = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        Service.GetCAPADeviationList(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
            })
        })
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Deviation Data");

    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'DEVIATION_NO', displayName: 'Deviation No', width: '12%' },
        { name: 'OCCURRENCE_DATE', displayName: 'Occurrence Date', width: '10%' },
        { name: 'TITLE_OF_DEVIATION', displayName: 'Title ', width: '17%' },
        { name: 'CLASSIFICATION', displayName: 'Classification', width: '15%' },
        { name: 'FACTORY', displayName: 'Factory', width: '15%' },
        {
            name: 'Print',
            displayName: 'Print',
            cellTemplate: '<button class="btn btn-primary" style="display: flex; margin: auto;"  ng-click="grid.appScope.Print(row.entity.DEVIATION_NO)"><i class="fas fa-print"></i></button>',
            width: '5%', pinnedRight: true
        },
        { name: 'DEVIATION_STATUS', displayName: 'Status', pinnedRight: true }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.GetDetails = function (entity) {
        $scope.showDetails = true;
        $scope.model = {}
        $scope.complaint = {}
        $scope.initialAssessment = {}
        $scope.initialReview = {}
        $scope.investigation = {}
        $scope.functionalApproval = {}
        $scope.qualityApproval = {}
        $scope.finalReview = {}
        $scope.finalApproval = {}

        $scope.model.DEVIATION_NO = entity.DEVIATION_NO;
        $scope.model.DEVIATION_NO_VW = entity.DEVIATION_NO;/*+ " -- " + entity.TITLE_OF_DEVIATION*/

        Service.GetDeviationDetail(entity.DEVIATION_NO).then(response => {
            $scope.deviation = { ...$scope.deviation, ...response.data[0] };
        })

        Service.GetAssessment(entity.DEVIATION_NO).then(response => {
            $scope.initialAssessment = { ...$scope.initialAssessment, ...response.data[0] };
        })

        Service.GetInvestigation(entity.DEVIATION_NO).then(response => {
            $scope.investigation = { ...$scope.investigation, ...response.data[0] };
            if ($scope.investigation.ID != undefined) {
                $scope.GetCapa($scope.investigation.ID);
                $scope.GetCapaFinalReview($scope.investigation.DEVIATION_NO);
            }
        })
        Service.GetFunctionalApprover($scope.model.DEVIATION_NO).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })
        Service.GetFunctionalApproval(entity.DEVIATION_NO).then(response => {
            $scope.functionalApproval = { ...$scope.functionalApproval, ...response.data };
        })

        Service.GetQualityApproval(entity.DEVIATION_NO).then(response => {
            $scope.qualityApproval = { ...$scope.qualityApproval, ...response.data[0] };
        })
        Service.GetFinalReview(entity.DEVIATION_NO).then(response => {
            $scope.finalReview = { ...$scope.finalReview, ...response.data[0] };
        })
        Service.GetFinalApproval(entity.DEVIATION_NO).then(response => {
            $scope.finalApproval = { ...$scope.finalApproval, ...response.data[0] };
        })      
    }

    $scope.GetCapaFinalReview = function (DEVIATION_NO) {
        Service.GetCapaFinalReview(DEVIATION_NO).then(response => {
            $scope.investigation.correctiveActions = response.data.filter(e => e.TYPE == "CA");
            $scope.investigation.preventiveActions = response.data.filter(e => e.TYPE == "PA");
            $scope.investigation.qualityActions = response.data.filter(e => e.TYPE == "CO");

            $scope.investigation.correctiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.preventiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.qualityActions.forEach((e, index) => {
                e.sl = index + 1
            })
        })
    }

    $scope.GetCapa = function (investigationID) {
        Service.GetCapa(investigationID).then(response => {
            $scope.investigation.correctiveActions = response.data.filter(e => e.TYPE == "CA");
            $scope.investigation.preventiveActions = response.data.filter(e => e.TYPE == "PA");
            $scope.investigation.qualityActions = response.data.filter(e => e.TYPE == "CO");

            $scope.investigation.correctiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.preventiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.qualityActions.forEach((e, index) => {
                e.sl = index + 1
            })
        })
    }

    $scope.Back = function () {
        $scope.showDetails = false;
    }
    $scope.Print = function (DEVIATION_NO) {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=13"
            + "&DEVIATION_NO=" + DEVIATION_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }
   
}])