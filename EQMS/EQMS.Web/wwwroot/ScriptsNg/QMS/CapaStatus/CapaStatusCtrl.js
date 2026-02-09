ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'CapaStatusService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, CapaStatusService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'

    $scope.model = { ID: 0, REVIEWED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), COMPLAINT_NO: '' }
    $scope.Statuses = ['Closed-Complete', 'Closed-Not done'];
    $scope.SaveBtnText = "Save";
    $scope.Complaints = [];
    $scope.disableSubmitBtn = false;

    $scope.initialAssessment = {}
    $scope.initialReview = {}
    $scope.investigation = {}
    $scope.reviewInvestigation = {}
    $scope.functionalApproval = {}
    $scope.qualityApproval = {}

    CapaStatusService.GetEmployeename().then(response => {
        $scope.model.REVIEWED_BY_NAME = response.data
    })

    CapaStatusService.GetComplaintList().then(response => {
        $scope.Complaints = response.data
    })

    $scope.ClearForm = function () {
        window.location.href = "/QMS/CapaStatus/Index";
    }

    $scope.GetCapa = function (investigationID) {
        CapaStatusService.GetCapa(investigationID).then(response => {
            $scope.capaGridOptionsList.data = response.data
            if (response.data[0]?.IS_SUBMIT == 'Y') {
                $scope.model.IS_SUBMIT == 'Y';
                $scope.disableSubmitBtn = true;
                $scope.model.REVIEWED_DATE_VW = response.data[0].UPDATED_DATE
            }
            $scope.investigation.correctiveActions = response.data.filter(e => e.TYPE == "ca");
            $scope.investigation.preventiveActions = response.data.filter(e => e.TYPE == "pa");

            $scope.investigation.correctiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.preventiveActions.forEach((e, index) => {
                e.sl = index + 1
            })

            $scope.capaGridOptionsList.data.forEach((e, index) => {
                e.ROW_NO = index + 1
                e.ACTION_TYPE = e.TYPE == 'ca' ? 'Corrective Action' : 'Preventive Action'
            })
        })
    }

    $scope.LoadData = function (COMPLAINT_NO) {

        CapaStatusService.GetComplaintDetail(COMPLAINT_NO).then(response => {
            $scope.complaint = { ...$scope.complaint, ...response.data[0] };
        })

        CapaStatusService.GetAssessment(COMPLAINT_NO).then(response => {
            $scope.initialAssessment = { ...$scope.initialAssessment, ...response.data[0] };
        })

        CapaStatusService.GeInitialReview(COMPLAINT_NO).then(response => {
            $scope.initialReview = { ...$scope.initialReview, ...response.data[0] };
        })

        CapaStatusService.GetInvestigation(COMPLAINT_NO).then(response => {
            $scope.investigation = { ...$scope.investigation, ...response.data[0] };
            if ($scope.investigation.ID != undefined) {
                $scope.GetCapa($scope.investigation.ID);
            }
        })

        CapaStatusService.GetFunctionalApproval(COMPLAINT_NO).then(response => {
            $scope.functionalApprovals = { ...response.data };
        })

        CapaStatusService.GetQualityApproval(COMPLAINT_NO).then(response => {
            $scope.qualityApproval = { ...$scope.qualityApproval, ...response.data[0] };
        })

        CapaStatusService.GetFunctionalApprover($scope.model.COMPLAINT_NO).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })

        CapaStatusService.GetQualityApprover($scope.model.COMPLAINT_NO).then(response => {
            $scope.qualityApprovers = response.data;
            $scope.qualityApprovers.forEach((e, index) => e.sl = index + 1);
        })

        CapaStatusService.GetAttachment(COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
            $scope.initialReview.Attachments = response.data;
            $scope.investigation.Attachments = response.data;
            $scope.model.CAPA_ATTACHMENTs = response.data;
        })

        CapaStatusService.GetCapaStatusReview(COMPLAINT_NO).then(response => {
            if (response.data.length > 0) {
                $scope.SaveBtnText = "Update";
                $scope.model = {
                    ...$scope.model,
                    ...response.data[0]
                }

                if(model.IS_SUBMIT == "Y") {
                    $scope.disableSubmitBtn = true;
                }
            }
        })
    }


    $scope.onComplaintChange = function () {
        $scope.LoadData($scope.model.COMPLAINT_NO);
    }


    $scope.capaGridOptionsList = gridregistrationservice.GridRegistration("Corrective Action");

    $scope.capaGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.capaGridOptionsList.columnDefs = [
        {
            name: 'ACTION_TYPE', displayName: 'Action Type', width: '10%', enableFiltering: false, cellTemplate:
                `<input ng-model="row.entity.ACTION_TYPE" class="pl-sm form-control" disabled />`
        },
        {
            name: 'ACTION', displayName: 'Action', width: '20%', enableFiltering: false,
        },
        {
            name: 'RESPONSIBILITY_NAME', displayName: 'Responsibility', enableFiltering: false, width: '12%'
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date', enableFiltering: false, width: '10%'
        },
        {
            name: 'REVIEW_COMMENT', displayName: 'Review Comment *', enableFiltering: false, width: '25%',
            cellTemplate:
                `<textarea rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.REVIEW_COMMENT" class="pl-sm form-control">
                </textarea>`
        },
        {
            name: 'STATUS', displayName: 'Status', width: '10%', enableFiltering: false, cellTemplate:
                `<select name="STATUS" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser1(row.entity)" 
                ng-model="row.entity.STATUS" required 
                    ng-options="item as item for item in grid.appScope.Statuses">
                </select>`
        },
        {
            name: 'CLOSER_DATE', displayName: 'Closer Date', enableFiltering: false, width: '12%',
            cellTemplate: `<div class="simple-date2">
                            <div class="input-group date">
                                <div class="input-group-prepend">
                                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                                </div>
                                <input datepicker type="text" class="form-control" ng-model="row.entity.CLOSER_DATE">
                            </div>
                        </div>`
        },
        {
            name: 'REMARKS',
            width: '15%',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: `<textarea rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.REMARKS" class="pl-sm form-control">
                </textarea>`
        }
    ]

    $scope.capaGridOptionsList.data = [];

    $scope.SaveData = function () {
        $scope.showLoader = true;

        if ($scope.model.COMPLAINT_NO == null || $scope.model.COMPLAINT_NO == "") {
            notificationservice.Notification("Select Complaint", false);
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.COMPLAINT_NO == null || $scope.model.COMPLAINT_NO == "") {
            notificationservice.Notification("Select Complaint", false);
            $scope.showLoader = false;
            return;
        }

        let data = $scope.capaGridOptionsList.data.map(e => {
            return {
                ...e,
                TARGET_DATE: $scope.ConvertDate(e.TARGET_DATE),
                CLOSER_DATE: $scope.ConvertDate(e.CLOSER_DATE),
                IS_SUBMIT: $scope.model.IS_SUBMIT == 'Y' ? 'Y' : 'N'
            }
        });

        var files = document.getElementById("FILES")?.files;
        var model = {
            ID: $scope.model.ID,
            COMPLAINT_NO: $scope.model.COMPLAINT_NO,
            IS_SUBMIT: $scope.model.IS_SUBMIT ?? 'N',
            CapaList: data
        }

        CapaStatusService.AddOrUpdate(model, files).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model.CAPA_ATTACHMENTs = response.data.Data;
                CapaStatusService.GetCapaStatusReview(model.COMPLAINT_NO).then(response => {
                    $scope.model = {
                        ...$scope.model,
                        ...response.data[0]
                    }
                })
                $scope.SaveBtnText = "Update";
                document.getElementById('FILES').value = ''
            }
            if ($scope.model.IS_SUBMIT == "Y") {
                $scope.disableSubmitBtn = true;
                //$scope.SendNotification();
            }
            else {
                $scope.disableSubmitBtn = false;
            }
            $scope.showLoader = false;
        })
    }

    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y';
        $scope.SaveData();
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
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
        { name: 'COMPLAINT_DATE', displayName: 'Date', width: '10%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '20%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '20%' },
        { name: 'NATURE_OF_COMPLAINT_NAME', displayName: 'Complaint Nature', width: '10%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Complaint Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData?.END_DATE_VW)
        }

        CapaStatusService.Search(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.STATUS = e.IS_CANCELED == 'Y' ? "Canceled" : e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
                //e.PRODUCT_NAME = $scope.products.find(p => p.PRODUCT_CODE == e.PRODUCT_CODE).PRODUCT_NAME;
            })
        })
    }

    $scope.GetDetails = function (entity) {
        $scope.LoadData(entity.COMPLAINT_NO);

        if (!$scope.Complaints.find(e => e.COMPLAINT_NO == entity.COMPLAINT_NO)) {
            $scope.Complaints.push(entity);
        }

        $scope.model.COMPLAINT_NO = entity.COMPLAINT_NO;
        //$scope.model.REVIEWED_DATE_VW = data?.REVIEWED_DATE;
        debugger
        if ($scope.model.IS_SUBMIT == "Y") {
            $scope.disableSubmitBtn = true;
        }
        else {
            $scope.disableSubmitBtn = false;
        }

        $scope.SaveBtnText = "Update";

        $scope.listBlockShow = false;
    }

    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Are you sure?")) {
            var item = $scope.model.CAPA_ATTACHMENTs.find(e => e.ATTACHMENT_ID == id);
            CapaStatusService.DeleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    var index = $scope.model.CAPA_ATTACHMENTs.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.model.CAPA_ATTACHMENTs.splice(index, 1);
                }
            })
        }
    }

    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=9"
            + "&ID=" + $scope.model.ID
            + "&COMPLAINT_NO=" + $scope.model.COMPLAINT_NO
            + "&INVESTIGATION_ID=" + $scope.model.INVESTIGATION_ID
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
}])