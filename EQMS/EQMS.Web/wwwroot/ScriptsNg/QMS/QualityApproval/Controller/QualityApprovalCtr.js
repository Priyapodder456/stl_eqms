ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'QualityApprovalService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, QualityApprovalService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'


    $scope.SaveBtnText = "Save";
    $scope.disableSubmitBtn = false;
    $scope.Statuses = ["Approved", "Further Investigation"];
    $scope.initialAssessment = {}
    $scope.investigation = {}
    $scope.model = { ID: 0, REVIEWED_DATE: $filter("date")(new Date(), 'dd/MM/yyyy') }
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.ComplainNatures = [];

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

    $scope.LoadData = function () {
        QualityApprovalService.GetComplaints().then(response => {
            $scope.Complaints = response.data;
        })

        QualityApprovalService.GetUsername().then(response => {
            $scope.model.REVIEWED_BY_NAME = response.data;
        })
    }
    $scope.LoadData();

    $scope.ReviewData = function (COMPLAINT_NO) {
        QualityApprovalService.GetReviewData(COMPLAINT_NO).then(response => {
            $scope.initialAssessment = response.data[0];
            $scope.initialAssessment.COMMENTS = $scope.initialAssessment.ASSESMENT_COMMENT
        })
    }

    $scope.GetInvestigationData = function (complaintNo) {
        QualityApprovalService.GetInvestigation(complaintNo).then(response => {
            $scope.investigation = response.data[0];
            $scope.investigation.CA_TARGET_DATE = $filter("date")($scope.investigation.CA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.PA_TARGET_DATE = $filter("date")($scope.investigation.PA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.GetCapa($scope.investigation.ID);
        })

        QualityApprovalService.GetInvestigator($scope.model.COMPLAINT_NO).then(response => {
            $scope.Investigators = response.data;
            var sl = 0;
            $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
        });
    }

    $scope.GetReviewInvestigaionData = function (complainNo, investigationId) {
        QualityApprovalService.GetFunctionalApprover(complainNo).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })

        QualityApprovalService.GetQualityApprover(complainNo).then(response => {
            $scope.qualityApprovers = response.data;
            $scope.qualityApprovers.forEach((e, index) => e.sl = index + 1);
        })
    }

    $scope.GetFunctionalApproval = function (COMPLAINT_NO) {
        QualityApprovalService.GetFunctionalApproval(COMPLAINT_NO).then(response => {
            $scope.functionalApprovals = response.data;
        })
    }


    $scope.OnComplaintChange = function () {
        $scope.complaint = $scope.Complaints.find(e => e.COMPLAINT_NO == $scope.model.COMPLAINT_NO);
        $scope.ReviewData($scope.model.COMPLAINT_NO);
        $scope.GetInvestigationData($scope.model.COMPLAINT_NO);
        $scope.GetReviewInvestigaionData($scope.model.COMPLAINT_NO, $scope.complaint.INVESTIGATION_ID);
        $scope.GetFunctionalApproval($scope.model.COMPLAINT_NO);


        QualityApprovalService.GetInialReview($scope.model.COMPLAINT_NO).then(response => {
            $scope.initialReview = {
                ...$scope.initialReview, ...response.data[0]
            }
        })

        QualityApprovalService.GetQualityApproval($scope.model.COMPLAINT_NO).then(response => {
            $scope.model.ID = response.data[0]?.ID;
            $scope.model.COMMENTS = response.data[0]?.COMMENTS;
            $scope.model.IS_SUBMIT = response.data[0]?.IS_SUBMIT;
            $scope.model.STATUS = response.data[0]?.STATUS;
            $scope.model.START_DATE_VW = response.data[0]?.START_DATE;
            $scope.model.END_DATE_VW = response.data[0]?.END_DATE;
        })

        QualityApprovalService.GetAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
            $scope.initialReview.Attachments = response.data;
            $scope.investigation.Attachments = response.data;
        })
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        $scope.gridOptionsList.data = [];
        //$scope.ViewData();
    }


    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=6"
            + "&ID=" + $scope.model.ID
            + "&COMPLAINT_NO=" + $scope.model.COMPLAINT_NO
            + "&INVESTIGATION_ID=" + $scope.model.INVESTIGATION_ID
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }


    $scope.ViewData = function () {
        QualityApprovalService.GetReviewList().then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.COMPLAINT_NATURE = e.NATURE_OF_COMPLAINT_CODENavigation?.NATURE_OF_COMPLAINT_NAME;
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }


    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Complaint Data");

    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'COMPLAINT_NO', displayName: 'Complaint No', width: '12%' },
        { name: 'ENTRY_DATE', displayName: 'Approval Date', width: '11%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '15%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '15%' },
        { name: 'NATURE_OF_COMPLAINT', displayName: 'Complaint Nature', width: '15%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Complaint Receive From', width: '10%' },
        { name: 'STATUS', displayName: 'Complaint Status', width: '10%' },
        { name: 'SUBMIT_STATUS', displayName: 'Submit Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];


    $scope.GetDetails = function (model) {
        if (!$scope.Complaints.find(e => e.COMPLAINT_NO == model.COMPLAINT_NO)) {
            $scope.Complaints.push(model);
        }
        $scope.complaint = model;
        $scope.model.ID = model.ID;
        $scope.model.IS_SUBMIT = model.IS_SUBMIT;
        $scope.model.COMPLAINT_NO = model.COMPLAINT_NO;
        $scope.model.COMMENTS = $scope.complaint.COMMENTS
        $scope.model.STATUS = $scope.complaint.STATUS
        $scope.model.START_DATE_VW = $scope.complaint.START_DATE
        $scope.model.END_DATE_VW = $scope.complaint.END_DATE
        $scope.model.INVESTIGATION_ID = $scope.complaint.INVESTIGATION_ID


        $scope.ReviewData(model.COMPLAINT_NO);
        $scope.GetInvestigationData(model.COMPLAINT_NO);
        $scope.GetReviewInvestigaionData(model.COMPLAINT_NO, model.INVESTIGATION_ID);
        $scope.GetFunctionalApproval(model.COMPLAINT_NO);


        QualityApprovalService.GetInialReview($scope.model.COMPLAINT_NO).then(response => {
            $scope.initialReview = {
                ...$scope.initialReview, ...response.data[0]
            }
        })

        QualityApprovalService.GetAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
            $scope.initialReview.Attachments = response.data;
            $scope.investigation.Attachments = response.data;
        })

        $scope.SaveBtnText = "Update";

        if (model.IS_SUBMIT == "Y") {
            $scope.disableSubmitBtn = true;
        }

        if ($scope.complaint.REVIEWER_TYPE !== "Lead") {
            $scope.disableSubmitBtn = true
        }

        $scope.listBlockShow = false;
    }


    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }

    $scope.SaveData = function () {
        $scope.showLoader = true;
        //$scope.model.START_DATE = $scope.convertToDate($scope.model.START_DATE_VW);
        //$scope.model.END_DATE = $scope.convertToDate($scope.model.END_DATE_VW);

        if ($scope.model.COMPLAINT_NO == null || $scope.model.COMPLAINT_NO == "") {
            notificationservice.Notification("Select Complaint", false);
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.STATUS == null || $scope.model.STATUS == "") {
            notificationservice.Notification("Select Status", false);
            $scope.showLoader = false;
            return;
        }


        QualityApprovalService.AddOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model.ID = response.data.Data?.ID;
                $scope.SaveBtnText = "Update";
            }
            if (response.data?.Data?.IS_SUBMIT == "Y") {
                $scope.disableSubmitBtn = true;
                //$scope.SendNotification();
            }
            $scope.showLoader = false;
        })
    }

    $scope.convertToDate = function (dateString) {
        if (dateString != '' && dateString != null && dateString != null) {
            let dateParts = dateString.split("/");
            let day = parseInt(dateParts[0]);
            let month = parseInt(dateParts[1]);
            let year = parseInt(dateParts[2]);
            return year + "/" + month + "/" + day;
        } else {
            return '';
        }
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.convertToDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.convertToDate($scope.filterData.END_DATE_VW)
        }
        $scope.gridOptionsList.data = [];
        QualityApprovalService.GetReviewList(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.ClearForm = function () {
        window.location.href = "/QMS/QualityApproval/Index";
    }

    $scope.GetCapa = function (investigationID) {
        QualityApprovalService.GetCapa(investigationID).then(response => {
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

    var url_string = window.location.href;
    var url = new URL(url_string);
    var status = url.searchParams.get("submit_status");
    if (status != undefined) {
        $scope.listBlockShow = true;
        $scope.filterData.SUBMIT_STATUS = status == "draft" ? "N" : "Y";
        $scope.Filter();
    }
}])