ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'InvestigationService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', 'uiGridConstants', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, InvestigationService, FilterService, permissionProvider, gridregistrationservice, notificationservice, uiGridConstants, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'

    $scope.Employees = [];
    $scope.listBlockShow = false;
    $scope.initialAssessment = {}
    $scope.SaveBtnText = "Save";
    $scope.disableSubmitBtn = false;
    $scope.users1 = [];
    $scope.users2 = [];
    $scope.users3 = [];
    $scope.model = { ID: 0, INVESTIGATED_DATE: $filter("date")(new Date(), 'dd/MM/yyyy') };
    $scope.initialReview = {}
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.ComplainNatures = [];
    $scope.Investigators = []
    $scope.ResponsibleUsers = [];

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

    var connection = new signalR.HubConnectionBuilder().withUrl("/notificationhub").build();
    connection.start();

    $scope.LoadData = function () {
        InvestigationService.GetComplaints().then(response => {
            $scope.Complaints = response.data;
        })

        InvestigationService.GetEmployeename().then(response => {
            $scope.model.INVESTIGATED_BY = response.data;
        })

        InvestigationService.GetUserByType(6).then(response => {
            $scope.users1 = response.data;
        })

        InvestigationService.GetUserByType(7).then(response => {
            $scope.users2 = response.data;
        })

        InvestigationService.GetUserByType('All').then(response => {
            $scope.ResponsibleUsers = response.data;
        })
    }
    $scope.LoadData();

    $scope.OnComplaintChange = function () {
        var complaint = $scope.Complaints.find(e => e.COMPLAINT_NO == $scope.model.COMPLAINT_NO);
        InvestigationService.GetComplaintDetails($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint = {
                ...$scope.complaint, ...response.data[0]
            };

            $scope.initialAssessment.COMMENTS = $scope.complaint.COMMENTS
            $scope.initialAssessment.STATUS = $scope.complaint.STATUS
            $scope.initialAssessment.START_DATE = $scope.complaint.START_DATE
            $scope.initialAssessment.END_DATE = $scope.complaint.END_DATE
            $scope.initialAssessment.ASSESMENT_BY = $scope.complaint.ASSESMENT_BY
            $scope.initialAssessment.ASSESMENT_DATE = $scope.complaint.ASSESMENT_DATE
            $scope.initialAssessment.REVIEWED_BY = $scope.complaint.REVIEWED_BY
            $scope.initialAssessment.COMPLAINT_CATEGORY = $scope.complaint.COMPLAINT_CATEGORY
            $scope.initialAssessment.IMMEDIATE_ACTION = $scope.complaint.IMMEDIATE_ACTION
            $scope.initialAssessment.ASSESMENT_COMMENT = $scope.complaint.ASSESMENT_COMMENT

            $scope.complaint.INVESTIGATOR_TYPE = complaint.INVESTIGATOR_TYPE
            $scope.model.REVIEW_INVESTIGATION_ID = complaint.REVIEW_INVESTIGATION_ID
            $scope.model.FUNCTIONAL_REVIEW_ID = complaint.FUNCTIONAL_REVIEW_ID
            $scope.model.QUALITY_APPROVAL_ID = complaint.QUALITY_APPROVAL_ID

            if ($scope.complaint.INVESTIGATOR_TYPE != "Lead") {
                $scope.disableSubmitBtn = true;
            }


            InvestigationService.GetAttachment($scope.model.COMPLAINT_NO).then(response => {
                $scope.model.ATTACHMENTs = response.data;
                $scope.complaint.Attachments = response.data;
                $scope.initialAssessment.Attachments = response.data;
                $scope.initialReview.Attachments = response.data;
            })

            InvestigationService.GetInvestigator($scope.model.COMPLAINT_NO).then(response => {
                $scope.Investigators = response.data;
                var sl = 0;
                $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
            });
        })


        InvestigationService.GetInialReview($scope.model.COMPLAINT_NO).then(response => {
            $scope.initialReview = {
                ...$scope.initialReview, ...response.data[0]
            }
        })

        InvestigationService.GetInvestigator($scope.model.COMPLAINT_NO).then(response => {
            $scope.Investigators = response.data;
            var sl = 0;
            $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
        });

        $scope.GetData();
    }

    $scope.GetData = function () {
        InvestigationService.GetInvestigationDetails($scope.model.COMPLAINT_NO).then(response => {
            delete response.data[0].INVESTIGATED_BY;
            $scope.model = { ...$scope.model, ...response.data[0] };

            $scope.model.TARGET_DATE_VW = $filter("date")($scope.model.CA_TARGET_DATE, 'dd/MM/yyyy');
            $scope.model.PA_TARGET_DATE_VW = $filter("date")($scope.model.PA_TARGET_DATE, 'dd/MM/yyyy');

            InvestigationService.GetCapa($scope.model.ID).then(response => {
                $scope.caGridOptionsList.data = response.data.filter(e => e.TYPE == "ca");
                $scope.paGridOptionsList.data = response.data.filter(e => e.TYPE == "pa");

                $(window).trigger('resize')
            })


            InvestigationService.GetFunctionalApprover($scope.model.ID).then(response => {
                $scope.gridOptions1.data = response.data;
                $scope.rowNumberGenerate1();
            })

            InvestigationService.GetQualityApprover($scope.model.ID).then(response => {
                $scope.gridOptions2.data = response.data;
                $scope.rowNumberGenerate2();
            })

            if ($scope.model.IS_SUBMIT == "Y") {
                $scope.disableSubmitBtn = true;
            }
            else {
                $scope.disableSubmitBtn = false;
            }
        })


        //it didn't used in getDetail function. it will only come at first glance only if it came for reinvestigate
        InvestigationService.GetFunctionalApproval($scope.model.COMPLAINT_NO).then(response => {
            $scope.functionalApprovals = response.data;
        })

        InvestigationService.GetQualityApproval($scope.model.COMPLAINT_NO).then(response => {
            $scope.qualityApproval = { ...$scope.qualityApproval, ...response.data[0] };
        })
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        //$scope.ViewData();
    }

    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=3"
            + "&COMPLAINT_NO=" + $scope.model.COMPLAINT_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    $scope.ViewData = function () {
        InvestigationService.GetInvestigationList().then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.COMPLAINT_NATURE = e.NATURE_OF_COMPLAINT_CODENavigation?.NATURE_OF_COMPLAINT_NAME;
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.SaveData = function () {
        $scope.showLoader = true;
        $scope.model.CA_TARGET_DATE = $scope.convertToDate($scope.model.CA_TARGET_DATE_VW);
        $scope.model.PA_TARGET_DATE = $scope.convertToDate($scope.model.PA_TARGET_DATE_VW);

        $scope.model.FUNCTIONAL_APPROVERs = [];
        $scope.model.FUNCTIONAL_APPROVERs = [...$scope.gridOptions1.data];

        $scope.model.QUALITY_APPROVERs = [];
        $scope.model.QUALITY_APPROVERs = [...$scope.gridOptions2.data];

        if ($scope.model.COMPLAINT_NO == null || $scope.model.COMPLAINT_NO == "") {
            notificationservice.Notification("Select Complaint", false, "");
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.INVESTIGATION_DETAILS == null || $scope.model.INVESTIGATION_DETAILS == "") {
            notificationservice.Notification("Write Investigation Details", false, "");
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.INVESTIGATION_RESULT == null || $scope.model.INVESTIGATION_RESULT == "") {
            notificationservice.Notification("Write Investigation Result", false, "");
            $scope.showLoader = false;
            return;
        }
        
        if ($scope.caGridOptionsList.data.length === 0) {
            notificationservice.Notification("Add at least one Corrective Action", false, "");
            $scope.showLoader = false;
            return;
        }

        // Validate Action and Responsibility fields in CA grid
        const invalidCARows = $scope.caGridOptionsList.data.filter(row =>
            !row.ACTION ||
            (typeof row.ACTION === 'string' && row.ACTION.trim() === "") ||
            row.RESPONSIBILITY == null ||
            row.RESPONSIBILITY === ""
        );

        if (invalidCARows.length > 0) {
            notificationservice.Notification("Please fill both Action and Responsibility for all Corrective Actions", false, "");
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.FUNCTIONAL_APPROVERs.filter(e => e.REVIEWER_TYPE == "Lead").length == 0) {
            notificationservice.Notification("Select a Lead Functional Approver", false, "");
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.QUALITY_APPROVERs.filter(e => e.REVIEWER_TYPE == "Lead").length == 0) {
            notificationservice.Notification("Select a Lead Quality Approver", false, "");
            $scope.showLoader = false;
            return;
        }


        var files = document.getElementById("FILES")?.files;

        // Filter out empty PA rows before saving
        const nonEmptyPAs = $scope.paGridOptionsList.data.filter(pa =>
            pa.ACTION && typeof pa.ACTION === 'string' && pa.ACTION.trim() !== ""
        );


        $scope.model.CA_PAs = [...$scope.caGridOptionsList.data, ...nonEmptyPAs];

        InvestigationService.AddOrUpdate(files, $scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model.ID = response.data.Data.ID;
                $scope.model.INVESTIGATED_DATE = $filter("date")(response.data.Data.ENTRY_DATE, 'dd/MM/yyyy');

                if ($scope.SaveBtnText == "Update") {
                    $scope.model.ATTACHMENTs = [...$scope.model.ATTACHMENTs,
                    ...response.data.Data.ATTACHMENTs]
                }
                else {
                    $scope.model.ATTACHMENTs = response.data.Data.ATTACHMENTs
                }

                if (response.data.Data.IS_SUBMIT == "Y") {
                    $scope.disableSubmitBtn = true;
                    //$scope.SendNotification();
                }
                document.getElementById('FILES').value = ''
                $scope.SaveBtnText = "Update";
            }
            $scope.showLoader = false;
        })
    }

    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }

    $scope.SendNotification = function () {
        var users = [];
        users.push($scope.model.REVIEW_INVESTIGATOR_ID);
        connection.invoke("SendMessage", users, "A investigation has been placed. Check out the notification for detail!!!!").catch(function (err) {
            return console.error(err.toString());
        });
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
        { name: 'ENTRY_DATE', displayName: 'Investigation Date', width: '10%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '15%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '15%' },
        { name: 'NATURE_OF_COMPLAINT', displayName: 'Complaint Nature', width: '12%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Receive From', width: '12%' },
        { name: 'INVESTIGATION_TYPE', displayName: 'Investigation Type', width: '12%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' },
        { name: 'SUBMIT_STATUS', displayName: 'Submit Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.GetDetails = function (model) {
        $scope.model.COMPLAINT_NO = model.COMPLAINT_NO;
        if (!$scope.Complaints.find(e => e.COMPLAINT_NO == model.COMPLAINT_NO)) {
            $scope.Complaints.push(model);
        }
        $scope.complaint = model;
        $scope.initialAssessment.COMMENTS = $scope.complaint.COMMENTS
        $scope.initialAssessment.STATUS = $scope.complaint.STATUS
        $scope.initialAssessment.START_DATE = $scope.complaint.START_DATE
        $scope.initialAssessment.END_DATE = $scope.complaint.END_DATE
        $scope.initialAssessment.ASSESMENT_BY = $scope.complaint.ASSESMENT_BY
        $scope.initialAssessment.ASSESMENT_DATE = $scope.complaint.ASSESMENT_DATE
        $scope.initialAssessment.COMPLAINT_CATEGORY = $scope.complaint.COMPLAINT_CATEGORY
        $scope.initialAssessment.REVIEWED_BY = $scope.complaint.REVIEWED_BY
        $scope.initialAssessment.IMMEDIATE_ACTION = $scope.complaint.IMMEDIATE_ACTION
        $scope.initialAssessment.ASSESMENT_COMMENT = $scope.complaint.ASSESMENT_COMMENT


        if ($scope.complaint.INVESTIGATOR_TYPE != "Lead") {
            $scope.disableSubmitBtn = true;
        }


        InvestigationService.GetInvestigator($scope.model.COMPLAINT_NO).then(response => {
            $scope.Investigators = response.data;
            var sl = 0;
            $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
        });

        $scope.GetData();

        InvestigationService.GetAttachment(model.COMPLAINT_NO).then(response => {
            $scope.model.ATTACHMENTs = response.data;
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
            $scope.initialReview.Attachments = response.data;
        })

        setTimeout(() => {
            $('#REVIEW_INVESTIGATOR_ID').trigger('change');
        }, 500)


        $scope.SaveBtnText = "Update";

        $scope.listBlockShow = false;
    }


    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Are you sure?")) {
            var item = $scope.model.ATTACHMENTs.find(e => e.ATTACHMENT_ID == id);
            InvestigationService.DeleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    var index = $scope.model.ATTACHMENTs.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.model.ATTACHMENTs.splice(index, 1);
                }
            })
        }
    }

    $scope.ClearForm = function () {
        window.location.href = "/QMS/Investigation/Index";
    }

    //------grid 1: Reviewer - Investigation & CAPA-----//
    $scope.gridOptions1 = gridregistrationservice.GridRegistration("grid 1");

    $scope.gridOptions1.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptions1.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'USER_ID',
            field: 'USER_ID',
            enableColumnMenus: false,
            displayName: 'Name',
            enableFiltering: false,
            width: '25%',
            cellTemplate:
                `<select name="USER_ID" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser1(row.entity)" 
                ng-model="row.entity.USER_ID" required  style="width: 100%" select2-init
                    ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.users1">
                </select>`
        },
        { name: 'DESIGNATION', displayName: 'Designation', enableFiltering: false, width: '15%' },
        { name: 'DEPARTMENT', displayName: 'Department', enableFiltering: false, width: '20%' },
        {
            name: 'REVIEWER_TYPE', displayName: 'Approver Type', enableFiltering: false, width: '20%',
            cellTemplate:
                `<select name="REVIEWER_TYPE" class="pl-sm form-control" ng-model="row.entity.REVIEWER_TYPE" required>
                    <option value="Lead">Lead</option>
                    <option value="Member">Member</option>
                </select>`
        },
        {
            name: 'ACTION',
            width: '15%',
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewRow1()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeRow1(row.entity)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]

    $scope.gridOptions1.data = [];

    $scope.addNewRow1 = function () {
        $scope.gridOptions1.data.push({

        });
        $scope.rowNumberGenerate1();
    }

    $scope.removeRow1 = function (rowEntity) {
        var index = $scope.gridOptions1.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.gridOptions1.data.splice(index, 1);
        }
        $scope.rowNumberGenerate1();
    };

    $scope.rowNumberGenerate1 = function () {
        for (let i = 0; i < $scope.gridOptions1.data.length; i++) {
            $scope.gridOptions1.data[i].ROW_NO = i + 1;
            $scope.onChangeGridUser1($scope.gridOptions1.data[i]);
        }
    }

    $scope.onChangeGridUser1 = function (rowEntity) {
        var user = $scope.users1.find(obj => obj.USER_ID === rowEntity.USER_ID)
        rowEntity.DESIGNATION = user?.DESIGNATION;
        rowEntity.DEPARTMENT = user?.DEPARTMENT;
        rowEntity.USER_TYPE_ID = user?.USER_TYPE_ID;
    }

    ///Grid2//////

    $scope.addNewRow2 = function () {
        $scope.gridOptions2.data.push({

        });
        $scope.rowNumberGenerate2();
    }

    $scope.removeRow2 = function (rowEntity) {
        var index = $scope.gridOptions2.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.gridOptions2.data.splice(index, 1);
        }
        $scope.rowNumberGenerate2();
    };

    $scope.rowNumberGenerate2 = function () {
        for (let i = 0; i < $scope.gridOptions2.data.length; i++) {
            $scope.gridOptions2.data[i].ROW_NO = i + 1;
            $scope.onChangeGridUser2($scope.gridOptions2.data[i]);
        }
    }

    $scope.onChangeGridUser2 = function (rowEntity) {
        var user = $scope.users2.find(obj => obj.USER_ID === rowEntity.USER_ID)
        rowEntity.DESIGNATION = user?.DESIGNATION;
        rowEntity.DEPARTMENT = user?.DEPARTMENT;
        rowEntity.USER_TYPE_ID = user?.USER_TYPE_ID;
    }

    $scope.gridOptions2 = gridregistrationservice.GridRegistration("grid 2");

    $scope.gridOptions2.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptions2.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'USER_ID',
            field: 'USER_ID',
            enableColumnMenus: false,
            displayName: 'Name',
            enableFiltering: false,
            width: '25%',
            cellTemplate:
                `<select name="USER_ID" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser2(row.entity)" 
                ng-model="row.entity.USER_ID" style="width: 100%" select2-init
                    ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.users2">
                </select>`
        },
        { name: 'DESIGNATION', displayName: 'Designation', enableFiltering: false, width: '15%' },
        { name: 'DEPARTMENT', displayName: 'Department', enableFiltering: false, width: '20%' },
        {
            name: 'REVIEWER_TYPE', displayName: 'Approver Type', enableFiltering: false, width: '20%',
            cellTemplate:
                `<select name="REVIEWER_TYPE" class="pl-sm form-control" ng-model="row.entity.REVIEWER_TYPE" required>
                    <option value="Lead">Lead</option>
                    <option value="Member">Member</option>
                </select>`
        },
        {
            name: 'ACTION',
            width: '15%',
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewRow2()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeRow2(row.entity)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]

    $scope.gridOptions2.data = [];
    ///.end grid2////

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
        InvestigationService.GetInvestigationList(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }


    $scope.caGridOptionsList = gridregistrationservice.GridRegistration("Corrective Action");

    $scope.caGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.caGridApi = gridApi;
    }

    $scope.caGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION', displayName: 'Action', width: '50%',
            cellTemplate:
                `<textarea name="ACTION" rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.ACTION" class="pl-sm form-control">
                </textarea>`
        },
        {
            name: 'RESPONSIBILITY', displayName: 'Responsibility', cellTemplate:
                `<select name="CA_RESPONSIBILITY" class="pl-sm form-control select2-single" ng-model="row.entity.RESPONSIBILITY" style="width: 100%" select2-init
                    ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
                </select>`
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date',
            cellTemplate: `<div class="simple-date2">
                            <div class="input-group date">
                                <div class="input-group-prepend">
                                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                                </div>
                                <input datepicker type="text" class="form-control" ng-model="row.entity.TARGET_DATE">
                            </div>
                        </div>`
        },
        {
            name: 'OPERATIONS',
            width: 80,
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewCaRow()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeCaRow(row.entity)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]

    $scope.caGridOptionsList.data = [];
    $scope.addNewCaRow = function () {
        $scope.caGridOptionsList.data.push({
            TYPE: "ca"
        });
        $scope.rowNumberGenerateCa();
    }

    $scope.removeCaRow = function (rowEntity) {
        var index = $scope.caGridOptionsList.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.caGridOptionsList.data.splice(index, 1);
        }
        $scope.rowNumberGenerateCa();
    };

    $scope.rowNumberGenerateCa = function () {
        for (let i = 0; i < $scope.caGridOptionsList.data.length; i++) {
            $scope.caGridOptionsList.data[i].ROW_NO = i + 1;
        }
    }


    $scope.paGridOptionsList = gridregistrationservice.GridRegistration("Preventive Action");

    $scope.paGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.paGridApi = gridApi;
    }

    $scope.paGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION', displayName: 'Action', width: '50%',
            cellTemplate:
                `<textarea name="ACTION" rows="6" ng-style="{ 'height': '100px' }" ng-model="row.entity.ACTION" class="pl-sm form-control">
                </textarea>`
        },
        {
            name: 'RESPONSIBILITY', displayName: 'Responsibility', cellTemplate:
                `<select name="PA_RESPONSIBILITY" class="pl-sm form-control select2-single" ng-model="row.entity.RESPONSIBILITY" style="width: 100%" select2-init
                    ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
                </select>`
        },
        {
            name: 'TARGET_DATE', displayName: 'Target Date',
            cellTemplate: `<div class="simple-date2">
                            <div class="input-group date">
                                <div class="input-group-prepend">
                                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                                </div>
                                <input datepicker type="text" class="form-control" ng-model="row.entity.TARGET_DATE">
                            </div>
                        </div>`
        },
        {
            name: 'OPERATIONS',
            width: 80,
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewPaRow()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removePaRow(row.entity)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]

    $scope.paGridOptionsList.data = [];
    $scope.addNewPaRow = function () {
        $scope.paGridOptionsList.data.push({
            TYPE: "pa"
        });
        $scope.rowNumberGeneratePa();
    }

    $scope.removePaRow = function (rowEntity) {
        var index = $scope.paGridOptionsList.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.paGridOptionsList.data.splice(index, 1);
        }
        $scope.rowNumberGeneratePa();
    };

    $scope.rowNumberGeneratePa = function () {
        for (let i = 0; i < $scope.paGridOptionsList.data.length; i++) {
            $scope.paGridOptionsList.data[i].ROW_NO = i + 1;
        }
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