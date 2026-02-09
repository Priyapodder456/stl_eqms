ngApp.controller('ngGridCtrl', ['$scope', 'HttpService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, HttpService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.deviations = [];
    $scope.titles = [];
    $scope.model = { ID: 0, DEVIATION_NO: "", REVIEWED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), ENTRY_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), FILES: [] }
    $scope.modelDefault = { ID: 0, DEVIATION_NO: "", REVIEWED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), COMMENTS: "", ENTRY_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), STATUS:"", FILES: [] }
    $scope.filterData = {}
    $scope.complaint = {};
    $scope.listBlockShow = false;
    $scope.disableSubmitBtn = false;
    $scope.Occurances = ['Yes', 'No'];
    $scope.statuses = ['Approved', 'Rejected- Investigation &/or CAPA', 'Closed-cancelled'];
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.SaveBtnText = "Save";
    $scope.investigation = {};
    $scope.qualityApprovers = [];
    $scope.functionalApprovers = [];
    $scope.deviation = {};

    $scope.GetDeviationList = function () {
        HttpService.GetDeviationList().then(response => {
            $scope.deviations = response.data;
        })
    }
    $scope.GetEmployeename = function () {
        HttpService.GetEmployeename().then(response => {
            $scope.model.REVIEWED_BY_NAME = response.data
        })
    }
    $scope.GetEmployeename();
    $scope.GetDeviationList();
    $scope.GetReviewData = function (deviationNo) {
        HttpService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        HttpService.GetReviewData(deviationNo).then(response => {
            if (response.data.length != 0) {
                $scope.model = { ...$scope.model, ...response.data[0] }
                $timeout(function () {
                    $('.select2-single').trigger('change');
                });
                $scope.SaveBtnText = "Update";
            } else {
                $scope.model = {
                    ...$scope.model, ...$scope.modelDefault,
                    DEVIATION_NO: $scope.model.DEVIATION_NO
                };
                $scope.SaveBtnText = "Save";
            }
        });
    }
    $scope.GetInitialAssessment = function (DEVIATION_NO) {
        HttpService.GetInitialAssessment(DEVIATION_NO).then(response => {
            $scope.initialAssessment = response.data[0];
        })
    }
    $scope.GetFunctionalApproval = function (DEVIATION_NO) {
        HttpService.GetFunctionalApproval(DEVIATION_NO).then(response => {
            $scope.functionalApproval = response.data;
        })
    }
    $scope.GetDeviationDetails = function (DEVIATION_NO) {
        HttpService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.Attachments = response.data;
        });
        HttpService.GetDeviationDetails(DEVIATION_NO).then(response => {
            $scope.deviation = response.data[0];
        })
    }
    $scope.OnComplaintChange = function () {
        HttpService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        $scope.GetDeviationDetails($scope.model.DEVIATION_NO);
        $scope.model.RAISE_BY_NAME = $scope.deviations.find(x => x.DEVIATION_NO == $scope.model.DEVIATION_NO).RAISE_BY_NAME;
        $scope.GetReviewData($scope.model.DEVIATION_NO);
        $scope.GetInitialAssessment($scope.model.DEVIATION_NO);
        $scope.GetInvestigationData($scope.model.DEVIATION_NO);
        $scope.GetFunctionalApproval($scope.model.DEVIATION_NO);
    }
    $scope.GetInvestigationData = function (deviationNo) {
        HttpService.GetInvestigation(deviationNo).then(response => {
            $scope.investigation = { ...$scope.investigation, ...response.data[0] };
            $scope.investigation.CA_TARGET_DATE = $filter("date")($scope.investigation.CA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.PA_TARGET_DATE = $filter("date")($scope.investigation.PA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.CO_TARGET_DATE = $filter("date")($scope.investigation.CO_TARGET_DATE, 'dd/MM/yyyy')
            $scope.GetCapa($scope.investigation.ID);
        })

        HttpService.GetInvestigation($scope.model.DEVIATION_NO).then(response => {
            $scope.Investigators = response.data;
            var sl = 0;
            $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
        });

        HttpService.GetFunctionalApprover($scope.model.DEVIATION_NO).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })

        HttpService.GetQualityApprover($scope.model.DEVIATION_NO).then(response => {
            $scope.qualityApprovers = response.data;
            $scope.qualityApprovers.forEach((e, index) => e.sl = index + 1);
        })
    }
    $scope.GetCapa = function (investigationID) {
        HttpService.GetCapa(investigationID).then(response => {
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
    $scope.SaveData = function () {
        var valid = true;
        if (permissionProvider.IsNullorEmpty($scope.model.DEVIATION_NO)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.STATUS)) valid = false;
        
        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            $scope.model.IS_SUBMIT == 'N'
            return;
        }
        $scope.model.ENTRY_DATE = $scope.ConvertDateTime($scope.model.ENTRY_DATE_VW);
        $scope.model.REVIEWED_DATE = $scope.ConvertDate($scope.model.REVIEWED_DATE_VW);
        HttpService.AddOrUpdate($scope.model).then(response => {
            $scope.showLoader = false;
            $scope.saveButtonShow = false;
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model = { ...$scope.model, ...response.data.Data }
                // Set the flag for the submit button
                $scope.disableSubmitBtn = $scope.model.IS_SUBMIT === 'Y';
                $scope.SaveBtnText = "Update";
            } else {
                console.error("Error: ", response.data.ExceptionMessage);
                if (response.data.InnerException)
                    console.error("Inner Exception: ", response.data.InnerException);
            }
        })
    }
    $scope.ConvertDateTime = function (date) {
        var dt = date?.split('/');
        if (dt != null && dt.length > 0) {
            return `${dt[2]}/${dt[1]}/${dt[0]} ${new Date().toLocaleTimeString()}`; // Include time portion
        }
        else
            return null;
    }
    $scope.Print = function () {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=5"
            + "&DEVIATION_NO=" + $scope.model.DEVIATION_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y';
        $scope.SaveData();
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Deviation Data");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'DEVIATION_NO', displayName: 'Deviation No', width: '12%' },
        { name: 'OCCURRENCE_DATE', displayName: 'Occurrence Date', width: '10%' },
        { name: 'DEPARTMENT', displayName: 'Department', width: '10%' },
        { name: 'FACTORY', displayName: 'Factory', width: '10%' },
        { name: 'TITLE_OF_DEVIATION', displayName: 'Title', width: '17%' },
        { name: 'CLASSIFICATION', displayName: 'Classification', width: '15%' },
        { name: 'RAISE_BY', displayName: 'Deviation Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        let objectExists = $scope.deviations.some(obj => obj.DEVIATION_NO == entity.DEVIATION_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.deviations.push({ DEVIATION_NO: entity.DEVIATION_NO, TITLE_OF_DEVIATION: entity.TITLE_OF_DEVIATION });
        }
        HttpService.getAttachment(entity.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        $scope.GetReviewData(entity.DEVIATION_NO);
        $scope.GetDeviationDetails(entity.DEVIATION_NO);
        $scope.GetInitialAssessment(entity.DEVIATION_NO);
        $scope.GetInvestigationData(entity.DEVIATION_NO);
        $scope.GetFunctionalApproval(entity.DEVIATION_NO);
        $scope.BackToForm();
        if (entity.IS_SUBMIT == 'Y')
            $scope.disableSubmitBtn = true;
        $scope.SaveBtnText = "Update";
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        //$scope.LoadData();
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.LoadData = function () {
        HttpService.getCompliantReviews().then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
            })
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.ClearForm = function () {
        window.location.href = "/Deviation/CapaQualityApproval/Index";
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        HttpService.GetFilteredReview(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.OCCURRENCE_DATE = $filter("date")(e.OCCURRENCE_DATE, 'dd/MM/yyyy');
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.ConvertDate = function (date) {
        var dt = date?.split('/');
        if (dt != null && dt.length > 0) {
            return dt[2] + "/" + dt[1] + "/" + dt[0];
        }
        else
            return null;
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
