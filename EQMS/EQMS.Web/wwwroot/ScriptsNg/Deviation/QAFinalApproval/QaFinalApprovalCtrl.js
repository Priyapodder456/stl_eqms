ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'QaApprovalService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, QaApprovalService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'
    $scope.SaveBtnText = "Save";
    $scope.filterData = {};
    $scope.model = { ID: 0, APPROVED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), DEVIATION_NO: "" }
    $scope.Deviations = [];
    $scope.Attachments = [];
    $scope.Statuses = ["Closed-done", "Rejected"];
    $scope.investigation = {};
    $scope.qualityApprovers = [];
    $scope.functionalApprovers = [];
    $scope.deviation = {};

    $scope.LoadData = function () {
        $scope.showloader = true;
        QaApprovalService.GetEmployeename().then(response => {
            $scope.model.APPROVED_BY_NAME = response.data;
        })

        QaApprovalService.GetPendingDeviationList().then(response => {
            $scope.Deviations = response.data;
        })
    }
    $scope.LoadData();

    $scope.GetDeviationDetails = function (DEVIATION_NO) {
        QaApprovalService.GetDeviationDetails(DEVIATION_NO).then(response => {
            $scope.deviation = response.data[0];
        })
    }
    $scope.GetInitialAssessment = function (DEVIATION_NO) {
        QaApprovalService.GetInitialAssessment(DEVIATION_NO).then(response => {
            $scope.initialAssessment = response.data[0];
        })
    }
    $scope.GetFunctionalApproval = function (DEVIATION_NO) {
        QaApprovalService.GetFunctionalApproval(DEVIATION_NO).then(response => {
            $scope.functionalApproval = response.data;
        })
    }
    $scope.GetQualityApproval = function (DEVIATION_NO) {
        QaApprovalService.GetQualityApproval(DEVIATION_NO).then(response => {
            $scope.qualityApproval = response.data[0];
        })
    }
    $scope.GetFinalReview = function (DEVIATION_NO) {
        QaApprovalService.GetFinalReview(DEVIATION_NO).then(response => {
            $scope.finalReview = response.data[0];
        })
    }

    $scope.OnChangeDeviation = function () {
        QaApprovalService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        $scope.model.RAISE_BY_NAME = $scope.Deviations.find(e => e.DEVIATION_NO == $scope.model.DEVIATION_NO)?.RAISE_BY_NAME
        $scope.GetDetails($scope.model.DEVIATION_NO);
        $scope.GetInitialAssessment($scope.model.DEVIATION_NO);
        $scope.GetInvestigationData($scope.model.DEVIATION_NO);
        $scope.GetFunctionalApproval($scope.model.DEVIATION_NO);
        $scope.GetQualityApproval($scope.model.DEVIATION_NO);
        $scope.GetDeviationDetails($scope.model.DEVIATION_NO);
        $scope.GetFinalReview($scope.model.DEVIATION_NO);
    }

    $scope.GetInvestigationData = function (deviationNo) {
        QaApprovalService.GetInvestigation(deviationNo).then(response => {
            $scope.investigation = { ...$scope.investigation, ...response.data[0] };
            $scope.investigation.CA_TARGET_DATE = $filter("date")($scope.investigation.CA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.PA_TARGET_DATE = $filter("date")($scope.investigation.PA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.CO_TARGET_DATE = $filter("date")($scope.investigation.CO_TARGET_DATE, 'dd/MM/yyyy')
            $scope.GetCapaDetails($scope.investigation.ID);
            $scope.GetCapaFinalReview($scope.investigation.DEVIATION_NO);
        })

        QaApprovalService.GetInvestigation($scope.model.DEVIATION_NO).then(response => {
            $scope.Investigators = response.data;
            var sl = 0;
            $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
        });

        QaApprovalService.GetFunctionalApproverDetails($scope.model.DEVIATION_NO).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })

        QaApprovalService.GetQualityApproverDetails($scope.model.DEVIATION_NO).then(response => {
            $scope.qualityApprovers = response.data;
            $scope.qualityApprovers.forEach((e, index) => e.sl = index + 1);
        })
    }

    $scope.GetCapaDetails = function (investigationID) {
        QaApprovalService.GetCapaDetails(investigationID).then(response => {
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

    $scope.GetCapaFinalReview = function (DEVIATION_NO) {
        QaApprovalService.GetCapaFinalReview(DEVIATION_NO).then(response => {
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
        if (permissionProvider.IsNullorEmpty($scope.model.COMMENTS)) {
            notificationservice.Notification("Please Provide comment", false);
            $scope.model.IS_SUBMIT == 'N'
            valid = false;
            return
        }
        if (permissionProvider.IsNullorEmpty($scope.model.STATUS)) {
            notificationservice.Notification("Please Select Status!", false);
            $scope.model.IS_SUBMIT = 'N'
            valid = false;
            return
        }        
        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            $scope.model.IS_SUBMIT = 'N'
            return;
        }

        QaApprovalService.AddOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model = { ...$scope.model, ...response.data.Data }
                $scope.SaveBtnText = "Update";
            }
        })
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        $scope.gridOptionApi.core.refresh()
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Raise Deviation");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridOptionApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'DEVIATION_NO', displayName: 'Deviation No', width: '15%' },
        { name: 'TITLE_OF_DEVIATION', displayName: 'Title', width: '25%' },
        { name: 'APPROVED_DATE', displayName: 'Approve Date', width: '15%' },
        { name: 'APPROVED_BY_NAME', displayName: 'Approved By', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '15%' },
        { name: 'SUBMIT_STATUS', displayName: 'Submit Status' }
    ]

    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        let objectExists = $scope.Deviations.some(obj => obj.DEVIATION_NO == entity.DEVIATION_NO);
        QaApprovalService.getAttachment(entity.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        $scope.GetInitialAssessment(entity.DEVIATION_NO);
        $scope.GetInvestigationData(entity.DEVIATION_NO);
        $scope.GetFunctionalApproval(entity.DEVIATION_NO);
        $scope.GetQualityApproval(entity.DEVIATION_NO);
        $scope.GetDeviationDetails(entity.DEVIATION_NO);
        $scope.GetFinalReview(entity.DEVIATION_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.Deviations.push({
                DEVIATION_NO: entity.DEVIATION_NO,
                TITLE_OF_DEVIATION: entity.TITLE_OF_DEVIATION,
                RAISE_BY: entity.RAISE_BY
            });
        }
        $scope.model.RAISE_BY = entity.RAISE_BY;
        $scope.GetDetails(entity.DEVIATION_NO);
        $scope.BackToForm();
        $scope.SaveBtnText = "Update";
    }

    $scope.GetDetails = function (deviationNo) {
        QaApprovalService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        QaApprovalService.GetDetails(deviationNo).then(response => {
            $scope.model = { ...$scope.model, ...response.data[0] }
            if (response.data[0].ID > 0) {
                $scope.SaveBtnText = "Update";
            }
        })
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData?.END_DATE_VW),
        }
        QaApprovalService.GetSearchData(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.ResetForm = function () {
        window.location.href = "/Deviation/QAFinalApproval/Index";
    }

    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }

    $scope.Print = function () {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=7"
            + "&DEVIATION_NO=" + $scope.model.DEVIATION_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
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
