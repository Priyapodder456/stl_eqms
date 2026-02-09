ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'FunctionalApprovalService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, FunctionalApprovalService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'


    $scope.SaveBtnText = "Save";
    $scope.disableSubmitBtn = false;
    $scope.Statuses = ["Approved", "Further Investigation"];
    $scope.initialAssessment = {}
    $scope.investigation = {}
    $scope.initialReview = {}
    $scope.model = { ID: 0, REVIEWED_DATE: $filter("date")(new Date(), 'dd/MM/yyyy') }
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.ComplainNatures = [];
    $scope.qualityApprovers = [];
    $scope.functionalApprovers = [];

    $scope.LoadData = function () {
        FunctionalApprovalService.GetComplaints().then(response => {
            $scope.Complaints = response.data;
        })

        FunctionalApprovalService.GetUsername().then(response => {
            $scope.model.REVIEWED_BY_NAME = response.data;
        })
    }
    $scope.LoadData();

    $scope.GetInisialAssessment = function (COMPLAINT_NO) {
        FunctionalApprovalService.GetReviewData(COMPLAINT_NO).then(response => {
            $scope.initialAssessment = response.data[0];
            $scope.initialAssessment.COMMENTS = $scope.initialAssessment.ASSESMENT_COMMENT
        })
    }

    $scope.ClearForm = function () {
        window.location.href = "/QMS/FunctionalApproval/Index";
    }

    $scope.GetInvestigationData = function (complaintNo) {
        FunctionalApprovalService.GetInvestigation(complaintNo).then(response => {
            $scope.investigation = { ...$scope.investigation, ...response.data[0] };
            $scope.investigation.CA_TARGET_DATE = $filter("date")($scope.investigation.CA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.PA_TARGET_DATE = $filter("date")($scope.investigation.PA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.GetCapa($scope.investigation.ID);
        })

        FunctionalApprovalService.GetInvestigator($scope.model.COMPLAINT_NO).then(response => {
            $scope.Investigators = response.data;
            var sl = 0;
            $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
        });

        FunctionalApprovalService.GetFunctionalApprover($scope.model.COMPLAINT_NO).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })

        FunctionalApprovalService.GetQualityApprover($scope.model.COMPLAINT_NO).then(response => {
            $scope.qualityApprovers = response.data;
            $scope.qualityApprovers.forEach((e, index) => e.sl = index + 1);
        })
    }

    //$scope.GetReviewInvestigaionData = function (COMPLAINT_NO, INVESTIGATION_ID) {
    //    FunctionalApprovalService.GetReviewInvestigation(COMPLAINT_NO, INVESTIGATION_ID).then(response => {
    //        $scope.reviewInvestigation = response.data[0];
    //    })
    //}

    $scope.OnComplaintChange = function () {
        $scope.complaint = $scope.Complaints.find(e => e.COMPLAINT_NO == $scope.model.COMPLAINT_NO);

        //$scope.model.COMMENTS = $scope.complaint.COMMENTS;
        //$scope.model.ID = $scope.complaint.ID;
        //$scope.model.IS_SUBMIT = $scope.complaint.IS_SUBMIT;
        //$scope.model.STATUS = $scope.complaint.STATUS;
        //$scope.model.REVIEWED_BY = $scope.complaint.REVIEWED_BY;

        $scope.GetInisialAssessment($scope.model.COMPLAINT_NO);
        $scope.GetInvestigationData($scope.model.COMPLAINT_NO);
        //$scope.GetReviewInvestigaionData($scope.model.COMPLAINT_NO, $scope.complaint.INVESTIGATION_ID)

        FunctionalApprovalService.GetInialReview($scope.model.COMPLAINT_NO).then(response => {
            $scope.initialReview = {
                ...$scope.initialReview, ...response.data[0]
            }
        })

        FunctionalApprovalService.GetFuctionalApprovals($scope.model.COMPLAINT_NO).then(response => {
            $scope.functionalApprovals = response.data.filter(e => e.REVIEWED_BY != $scope.complaint.USER_ID);
            var oldData = response.data.find(e => e.REVIEWED_BY == $scope.complaint.USER_ID)
            if (oldData != null) {
                $scope.model.COMMENTS = oldData.COMMENTS;
                $scope.model.ID = oldData.ID;
                /*$scope.model.IS_SUBMIT = oldData.IS_SUBMIT;*/
                $scope.model.STATUS = oldData.STATUS;
                $scope.model.REVIEWED_BY = oldData.REVIEWED_BY;
            }
        })

        FunctionalApprovalService.GetAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
            $scope.initialReview.Attachments = response.data;
            $scope.investigation.Attachments = response.data;
        })

        if ($scope.model.ID > 0) {
            $scope.SaveBtnText = "Update";
        } else {
            $scope.SaveBtnText = "Save";
        }
        if ($scope.model.IS_SUBMIT == "Y") {
            $scope.disableSubmitBtn = true;
        } else {
            $scope.disableSubmitBtn = false;
        }

        if ($scope.complaint.REVIEWER_TYPE !== "Lead") {
            $scope.disableSubmitBtn = true
        }
    }

    $scope.GetCapa = function (investigationID) {
        FunctionalApprovalService.GetCapa(investigationID).then(response => {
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

    $scope.Search = function () {
        $scope.listBlockShow = true;
    }


    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=5"
            + "&ID=" + $scope.model.ID
            + "&COMPLAINT_NO=" + $scope.model.COMPLAINT_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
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
        { name: 'COMPLAINT_NO', displayName: 'Complaint No', width: '10%' },
        { name: 'ENTRY_DATE', displayName: 'Approval Date', width: '10%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '17%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '17%' },
        { name: 'NATURE_OF_COMPLAINT', displayName: 'Complaint Nature', width: '12%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Complaint Receive From', width: '10%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' },
        { name: 'SUBMIT_STATUS', displayName: 'Submit Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"
    $scope.gridOptionsList.data = [];

    $scope.GetDetails = function (model) {
        // Check if object already exists in the array
        let objectExists = $scope.Complaints.some(obj => obj.COMPLAINT_NO == model.COMPLAINT_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.Complaints.push({
                COMPLAINT_NO: model.COMPLAINT_NO,
                TITLE_OF_COMPLAINT: model.TITLE_OF_COMPLAINT,
            });
        }

        $scope.complaint = model;
        $scope.model.ID = model.ID;
        $scope.model.IS_SUBMIT = model.IS_SUBMIT;
        $scope.model.COMPLAINT_NO = model.COMPLAINT_NO;
        $scope.model.COMMENTS = $scope.complaint.COMMENTS;
        $scope.model.STATUS = $scope.complaint.STATUS;
        $scope.model.INVESTIGATION_ID = $scope.complaint.INVESTIGATION_ID
        $scope.model.REVIEWED_DATE = $scope.complaint.ENTRY_DATE;
        $scope.model.REVIEWED_BY = $scope.complaint.REVIEWED_BY;

        $scope.GetInisialAssessment(model.COMPLAINT_NO);
        $scope.GetInvestigationData($scope.model.COMPLAINT_NO);
        //$scope.GetReviewInvestigaionData(model.COMPLAINT_NO)


        FunctionalApprovalService.GetInialReview($scope.model.COMPLAINT_NO).then(response => {
            $scope.initialReview = {
                ...$scope.initialReview, ...response.data[0]
            }
        })

        FunctionalApprovalService.GetFuctionalApprovals($scope.model.COMPLAINT_NO).then(response => {
            $scope.functionalApprovals = response.data.filter(e => e.REVIEWED_BY != $scope.model.REVIEWED_BY);
        })

        FunctionalApprovalService.GetAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
            $scope.initialReview.Attachments = response.data;
            $scope.investigation.Attachments = response.data;
        })

        $scope.SaveBtnText = "Update";
        $scope.listBlockShow = false;
        if (model.IS_SUBMIT == "Y") {
            $scope.disableSubmitBtn = true;
        }
        if (model.REVIEWER_TYPE !== "Lead") {
            $scope.disableSubmitBtn = true
        }
    }

    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }
    $scope.SaveData = function () {
        $scope.showLoader = true;
        $scope.model.START_DATE = $scope.convertToDate($scope.model.START_DATE_VW);
        $scope.model.END_DATE = $scope.convertToDate($scope.model.END_DATE_VW);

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

        FunctionalApprovalService.AddOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                //$scope.model.ID = response.data.Data?.ID;
                $scope.model = { ...$scope.model, ...response.data.Data }
                $scope.SaveBtnText = "Update";
            }
            if (response.data?.Data?.IS_SUBMIT == "Y") {
                $scope.disableSubmitBtn = true;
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
        FunctionalApprovalService.GetApprovalList(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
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