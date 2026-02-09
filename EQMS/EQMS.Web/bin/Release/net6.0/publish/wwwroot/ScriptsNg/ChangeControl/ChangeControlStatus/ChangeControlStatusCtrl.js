ngApp.controller('ngGridCtrl', ['$scope', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'

    $scope.filterData = {}
    $scope.model = {}
    $scope.RaiseCCList = []

    Service.GetCCRecords().then(response => {
        $scope.RaiseCCList = response.data;
    })

    FilterService.GetComplainNature().then(response => {
        $scope.NatureOfChanges = response.data;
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

        Service.Search(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            //let status = data.IS_SUBMIT == 'N' ? 'Pending' : "Submitted"

            var sl = 0;
            if (!permissionProvider.IsNullorEmpty($scope.filterData.SUBMIT_STATUS)) {
                if ($scope.filterData.SUBMIT_STATUS == 'N') {
                    $scope.gridOptionsList.data = $scope.gridOptionsList.data.filter(e => e.STATUS.includes("Draft"))
                }
                else {
                    $scope.gridOptionsList.data = $scope.gridOptionsList.data.filter(e => !e.STATUS.includes("Draft"))
                }
            }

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
        { name: 'CC_RAISE_NO', displayName: 'Raise CC No', width: '10%' },
        { name: 'PRODUCT', displayName: 'Product', width: '25%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '25%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Change Nature', width: '15%' },
        //{ name: 'SUBMIT_STATUS', displayName: 'Submit Status', width: '10%' },
        { name: 'STATUS', displayName: 'Status', width: '22%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.savedAssessors = [];
    $scope.LoadSavedAssessors = function (ccRaiseNo) {
        Service.GetImpactAssessors(ccRaiseNo)
            .then(function (response) {
                $scope.savedAssessors = response.data;
            });
    };

    $scope.GetDetails = function (entity) {
        $scope.showDetails = true;
        $scope.model.CC_RAISE_NO = entity.CC_RAISE_NO;
        $scope.model.CC_RAISE_NO_VW = entity.CC_RAISE_NO + " -- " + entity.CC_TITLE

        Service.GetCCRaiseNo($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise = { ...$scope.CCRaise, ...response.data[0] };
            //$scope.ImplementationCC.CC_RAISE_DATE_VW = $scope.CCRaise.CC_RAISE_DATE_VW;
        });
        Service.GetChangeReviewData($scope.model.CC_RAISE_NO).then(response => {
            $scope.reviewOfChange = response.data[0];
        });
        Service.GetImpactData($scope.model.CC_RAISE_NO).then(response => {
            $scope.impacts = response.data;
        });
        Service.GetChangePlanData($scope.model.CC_RAISE_NO).then(response => {
            $scope.ChangePlan = { ...$scope.ChangePlan, ...response.data[0] };
        });
        Service.GetChangePlanSummaries($scope.model.CC_RAISE_NO).then(response => {
            $scope.changePlanSummaries = response.data;
        })
        Service.GetFunctionalApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.FunctionalApprovals = response.data;
        });
        Service.GetPlanApprovalData($scope.model.CC_RAISE_NO).then(response => {
            $scope.PlanApproval = response.data[0];
        });
        Service.GetImplementationStatus($scope.model.CC_RAISE_NO).then(response => {
            $scope.changePlanStatus = response.data;
            $scope.changePlanStatus.forEach((e, index) => {
                e.sl = index + 1
            })
        });
        Service.GetImplementationData($scope.model.CC_RAISE_NO).then(response => {
            $scope.implementation = { ...$scope.implementation, ...response.data[0] };
        });
        Service.GetQualityReviewData($scope.model.CC_RAISE_NO).then(response => {
            $scope.QualityApproval = { ...$scope.QualityApproval, ...response.data[0] }
        })
        Service.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise.CC_ATTACHMENTs = response.data;
            $scope.ChangePlan.CC_ATTACHMENTs = response.data;
            $scope.implementation.CC_ATTACHMENTs = response.data;
        });
        $scope.LoadSavedAssessors($scope.model.CC_RAISE_NO);
    }

    $scope.Back = function () {
        $scope.showDetails = false;
    }

    $scope.Print = function () {
        var href = "/ChangeControl/Report/GenerateReport?REPORT_ID=17"
            + "&RAISE_NO=" + $scope.model.CC_RAISE_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

}])