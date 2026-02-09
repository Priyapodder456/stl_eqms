ngApp.controller('ngGridCtrl', ['$scope', 'ComplaintReviewService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, ComplaintReviewService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.Complaints = [];
    $scope.Investigators = [];
    $scope.model = { ID: 0, REVIEW_DATE: $filter("date")(new Date(), 'dd/MM/yyyy'), FILES: [] };
    $scope.complaint = {};
    $scope.listBlockShow = false;
    $scope.disableSubmitBtn = false;
    $scope.Statuses = ['Close with Comments', 'Proceeding for Investigation', 'Further Information Reuquired'];
    $scope.ComplaintCategories = ['Critical', 'Major', 'Minor'];
    $scope.initialAssessment = {}
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.ComplainNatures = [];
    $scope.SaveBtnText = "Save";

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
    $scope.getComplaintList = function () {
        ComplaintReviewService.getComplaintList().then(response => {
            $scope.Complaints = response.data;
        })
    }

    ComplaintReviewService.GetEmployeename().then(response => {
        $scope.model.REVIEW_BY = response.data
    })

    $scope.investigatorData = function () {
        ComplaintReviewService.getInvestigators(4).then(response => {
            $scope.Investigators = response.data;
        })
    }

    $scope.getComplaintList();
    $scope.investigatorData();
    $scope.onComplaintChange = function () {
        $scope.complaint = $scope.Complaints.find(e => e.COMPLAINT_NO == $scope.model.COMPLAINT_NO)

        $scope.model.ID = $scope.complaint.ID;
        $scope.model.COMMENTS = $scope.complaint.COMMENTS;
        $scope.model.STATUS = $scope.complaint.STATUS;
        $scope.model.IS_SUBMIT = $scope.complaint.IS_SUBMIT;

        ComplaintReviewService.getAssessmentData($scope.model.COMPLAINT_NO).then(response => {
            $scope.initialAssessment = { ...$scope.initialAssessment, ...response.data[0] };
        });

        ComplaintReviewService.getAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
        });
    }

    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=8"
            + "&COMPLAINT_NO=" + $scope.model.COMPLAINT_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    $scope.gridOptions = (gridregistrationservice.GridRegistration("refurbishmentGrid"));
    $scope.gridOptions.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptions.columnDefs = [
        {
            name: 'ROW_NO', field: 'ROW_NO', displayName: '#', enableFiltering: false, width: '60', enableColumnMenu: false, visible: true
        },
        {
            name: 'ID', field: 'ID', displayName: 'ID', enableFiltering: false, width: '10%', enableColumnMenu: false, visible: false
        }
        , {
            name: 'COMPLAINT_NO', field: 'COMPLAINT_NO', displayName: 'COMPLAINT_NO', enableFiltering: false, width: '10%', enableColumnMenu: false, visible: false
        }
        , {
            name: 'ENTRY_DATE', field: 'ENTRY_DATE', displayName: 'ENTRY_DATE', enableFiltering: false, width: '10%', enableColumnMenu: false, visible: false
        },
        {
            name: 'USER_ID',
            field: 'USER_ID',
            enableColumnMenus: false,
            displayName: 'Investigator Name',
            enableFiltering: false,
            width: '30%',
            cellTemplate:
                `<select name="USER_ID" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser(row.entity)" 
                ng-model="row.entity.USER_ID" style="width: 100%" select2-init
                    ng-options="investigator.USER_ID as (investigator.EMPLOYEE_NAME + ' (' + investigator.DESIGNATION + ')') for investigator in grid.appScope.Investigators">
                </select>`
        },
        {
            name: 'INVESTIGATOR_TYPE',
            field: 'INVESTIGATOR_TYPE',
            enableColumnMenus: false,
            displayName: 'Investigator Type',
            enableFiltering: false,
            width: '25%',
            cellTemplate:
                '<select name="INVESTIGATOR_TYPE" class="pl-sm form-control" ng-model="row.entity.INVESTIGATOR_TYPE" required><option value="Lead">Lead</option><option value="Member">Member</option></select>'
        },

        , {
            name: 'DESIGNATION', field: 'DESIGNATION', displayName: 'Designation', enableFiltering: false, width: '25%', enableColumnMenu: false, cellTemplate:
                '<input type="text"  ng-model="row.entity.DESIGNATION"   class="pl-sm text-left" ng-readonly="true"/>'
        }
        , {
            name: 'DEPARTMENT', field: 'DEPARTMENT', displayName: 'Department', enableFiltering: false, width: '25%', visible: false, cellTemplate:
                '<input type="text"  ng-model="row.entity.DEPARTMENT"  min="0" step="any"   class="pl-sm text-left" ng-readonly="true"/>'
        }
        , {
            name: 'ACTION',
            width: '15%',
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewRow()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeRow(row.entity, grid.appScope.invoiceGridList.data)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]
    $scope.rowNumberGenerate = function () {
        for (let i = 0; i < $scope.gridOptions.data.length; i++) {
            $scope.gridOptions.data[i].ROW_NO = i + 1;
            $scope.onChangeGridUser($scope.gridOptions.data[i]);
        }
    }
    $scope.addNewRow = function () {
        $scope.gridOptions.data.push({

        });
        $scope.rowNumberGenerate();
    }
    $scope.removeRow = function (rowEntity) {
        if (confirm('Do you really want to remove this row? It cannot be undone !') == true) {
            var index = $scope.gridOptions.data.indexOf(rowEntity);
            if (index !== -1) {
                $scope.gridOptions.data.splice(index, 1);
            }
            $scope.rowNumberGenerate();
        }

    };
    $scope.onChangeGridUser = function (rowEntity) {
        rowEntity.DESIGNATION = $scope.Investigators.find(function (obj) {
            return obj.USER_ID === rowEntity.USER_ID;
        })?.DESIGNATION;
    }
    $scope.SaveData = function () {
        $scope.showLoader = true;
        $scope.model.START_DATE = $scope.convertToDate($scope.model.START_DATE_VW);
        $scope.model.END_DATE = $scope.convertToDate($scope.model.END_DATE_VW);

        $scope.model.COMPLAINT_INVESTIGATORs = [];
        $scope.model.COMPLAINT_INVESTIGATORs = $scope.gridOptions.data;

        if ($scope.model.COMPLAINT_NO == null || $scope.model.COMPLAINT_NO == "") {
            notificationservice.Notification("Select Complaint", false, "");
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.IS_SUBMIT == 'Y') {
            if ($scope.model.STATUS == undefined || $scope.model.STATUS == null || $scope.model.STATUS == "") {
                notificationservice.Notification("Status is required!", false, "");
                $scope.model.IS_SUBMIT == 'N'
                return;
            }
        }

        if ($scope.model.STATUS == 'Proceeding for Investigation') {
            if ($scope.model.COMPLAINT_INVESTIGATORs.filter(e => e.INVESTIGATOR_TYPE == "Lead").length == 0) {
                notificationservice.Notification("Select a Lead Reviewer", false, "");
                $scope.showLoader = false;
                return;
            }
        }


        var files = document.getElementById("FILES")?.files;
        ComplaintReviewService.addOrUpdate(files, $scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model.ID = response.data.Data.ID;
                //$scope.model.REVIEW_DATE = response.data.Data.ENTRY_DATE;

                if ($scope.SaveBtnText == "Update") {
                    $scope.complaint.Attachments = [...$scope.complaint.Attachments,
                    ...response.data.Data.ATTACHMENTs]
                }
                else {
                    $scope.complaint.Attachments = response.data.Data.ATTACHMENTs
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
    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Complaint Data");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'COMPLAINT_NO', displayName: 'Complaint No', width: '12%' },
        { name: 'ENTRY_DATE', displayName: 'Review Date', width: '10%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '17%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '17%' },
        { name: 'NATURE_OF_COMPLAINT_NAME', displayName: 'Complaint Nature', width: '15%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Complaint Receive From', width: '15%' },
        { name: 'SUBMIT_STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.editListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];

    $scope.editListItem = function (entity) {
        // Check if object already exists in the array
        let objectExists = $scope.Complaints.some(obj => obj.COMPLAINT_NO == entity.COMPLAINT_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.Complaints.push({ COMPLAINT_NO: entity.COMPLAINT_NO, TITLE_OF_COMPLAINT: entity.TITLE_OF_COMPLAINT });
        }
        $scope.model.ID = entity.ID;
        $scope.model.COMPLAINT_NO = entity.COMPLAINT_NO;
        $scope.model.COMMENTS = entity.COMMENTS;
        $scope.model.STATUS = entity.STATUS;
        $scope.model.START_DATE_VW = entity.START_DATE;
        $scope.model.END_DATE_VW = entity.END_DATE;
        $scope.model.IS_SUBMIT = entity.IS_SUBMIT;
        $scope.model.REVIEW_DATE = entity.ENTRY_DATE;

        ComplaintReviewService.GetComplaintDetail(entity.COMPLAINT_NO).then(response => {
            $scope.complaint = { ...$scope.complaint, ...response.data[0] }
        })

        $scope.complaint.Attachments = entity.CUSTOMER_COMPLAINT_ATTACHMENTs;
        $scope.gridOptions.data = entity.COMPLAINT_INVESTIGATORs;

        ComplaintReviewService.getAssessmentData($scope.model.COMPLAINT_NO).then(response => {
            $scope.initialAssessment = { ...$scope.initialAssessment, ...response.data[0] };
        });
        ComplaintReviewService.GetInvestigator($scope.model.COMPLAINT_NO).then(response => {
            $scope.gridOptions.data = response.data;
            var sl = 0;
            $scope.gridOptions.data.forEach(d => d.ROW_NO = ++sl)
        });

        ComplaintReviewService.getAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
            $scope.initialAssessment.Attachments = response.data;
        });

        $scope.BackToForm();
        $scope.SaveBtnText = "Update";
    }

    $scope.Search = function () {
        $scope.gridOptionsList.data = []
        $scope.listBlockShow = true;
        //$scope.LoadData();
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.LoadData = function () {
        ComplaintReviewService.getCompliantReviews().then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
            console.log($scope.gridOptionsList.data);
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
    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Delete this attachment? You will not be able to undo this action.")) {
            var item = $scope.complaint.Attachments.find(e => e.ATTACHMENT_ID == id);
            ComplaintReviewService.deleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success);
                if (response.data.Success) {
                    var index = $scope.complaint.Attachments.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.complaint.Attachments.splice(index, 1);
                }
            })
        }
    }
    $scope.formattedDate = function (dateString) {
        const date = new Date(dateString);
        const options = {
            day: '2-digit',
            month: '2-digit',
            year: 'numeric'
        };
        return date.toLocaleDateString('en-GB', options);
    }
    $scope.ClearForm = function () {
        window.location.href = "/QMS/ComplaintReview/Index";
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.convertToDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.convertToDate($scope.filterData.END_DATE_VW)
        }
        ComplaintReviewService.getCompliantReviews(data).then(response => {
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
