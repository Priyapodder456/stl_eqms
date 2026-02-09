ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'

    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.ComplainNatures = [];

    $scope.showDetails = false;
    $scope.model = {}
    $scope.complaint = {}
    $scope.initialAssessment = {}
    $scope.initialReview = {}
    $scope.investigation = {}
    $scope.functionalApproval = {}
    $scope.qualityApproval = {}
    $scope.Complaints = []
    $scope.Sites = []
    $scope.functionalApprovers = []
    $scope.qualityApprovers = []

    FilterService.GetBrands().then(response => {
        $scope.brands = response.data;
    })

    FilterService.GetComplainNature().then(response => {
        $scope.ComplainNatures = response.data;
    })

    $scope.OnBrandChange = function () {
        FilterService.GetProductsByBrands($scope.filterData.BRAND_ID).then(response => {
            $scope.products = response.data;
        })
    }

    Service.GetComplaintNumbers().then(response => {
        $scope.Complaints = response.data
    })

    Service.GetManufacturingSite().then(response => {
        $scope.Sites = response.data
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

        Service.GetComplaints(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            let status = data.SUBMIT_STATUS == 'N' ? 'Draft' : data.SUBMIT_STATUS == 'Y' ? "Submitted" : "All"
            $scope.gridOptionsList.data = $scope.gridOptionsList.data.filter(e => e.COMPLAINT_STATUS.includes(status) || status == "All")
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                //e.STATUS = e.IS_CANCELED == 'Y' ? "Canceled" : e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Complaint Data");

    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'COMPLAINT_NO', displayName: 'Complaint No', width: '11%' },
        { name: 'COMPLAINT_DATE', displayName: 'Date', width: '8%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '15%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '15%' },
        { name: 'NATURE_OF_COMPLAINT_NAME', displayName: 'Complaint Nature', width: '10%' },
        { name: 'MANUFACTURING_SITE', displayName: 'Manufacturing Site', width: '10%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Receive From', width: '10%' },
        { name: 'COMPLAINT_STATUS', displayName: 'Status', width: '20%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.GetDetails = function(entity) {
        $scope.showDetails = true;
        $scope.model = {}
        $scope.complaint = {}
        $scope.initialAssessment = {}
        $scope.initialReview = {}
        $scope.investigation = {}
        $scope.functionalApproval = {}
        $scope.qualityApproval = {}

        $scope.model.COMPLAINT_NO = entity.COMPLAINT_NO;
        $scope.model.COMPLAINT_NO_VW = entity.COMPLAINT_NO + " -- " + entity.TITLE_OF_COMPLAINT

        Service.GetComplaintDetail(entity.COMPLAINT_NO).then(response => {
            $scope.complaint = { ...$scope.complaint, ...response.data[0] };
        })

        Service.GetAssessment(entity.COMPLAINT_NO).then(response => {
            $scope.initialAssessment = { ...$scope.initialAssessment, ...response.data[0] };
        })

        Service.GeInitialReview(entity.COMPLAINT_NO).then(response => {
            $scope.initialReview = { ...$scope.initialReview, ...response.data[0] };
        })

        Service.GetInvestigation(entity.COMPLAINT_NO).then(response => {
            $scope.investigation = { ...$scope.investigation, ...response.data[0] };
            if ($scope.investigation.ID != undefined) {
                $scope.GetCapa($scope.investigation.ID);
            }
        })

        Service.GetFunctionalApproval(entity.COMPLAINT_NO).then(response => {
            $scope.functionalApprovals = { ...response.data };
        })

        Service.GetQualityApproval(entity.COMPLAINT_NO).then(response => {
            $scope.qualityApproval = { ...$scope.qualityApproval, ...response.data[0] };
        })

        Service.GetFunctionalApprover(entity.COMPLAINT_NO).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })

        Service.GetQualityApprover(entity.COMPLAINT_NO).then(response => {
            $scope.qualityApprovers = response.data;
            $scope.qualityApprovers.forEach((e, index) => e.sl = index + 1);
        })

        Service.GetCapaStatusReview(entity.COMPLAINT_NO).then(response => {
            $scope.capaStatusReview = response.data[0]
        })

        Service.GetAttachment(entity.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
            $scope.initialReview.Attachments = response.data;
            $scope.investigation.Attachments = response.data;
        })
    }

    $scope.GetCapa = function (investigationID) {
        Service.GetCapa(investigationID).then(response => {
            $scope.capaStatus = response.data;

            $scope.investigation.correctiveActions = response.data.filter(e => e.TYPE == "ca");
            $scope.investigation.preventiveActions = response.data.filter(e => e.TYPE == "pa");

            $scope.investigation.correctiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.preventiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
        })
    }


    $scope.Back = function () {
        $scope.showDetails = false;
    }

    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=7"
            + "&COMPLAINT_NO=" + $scope.model.COMPLAINT_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }
}])