ngApp.controller('ngGridCtrl', ['$scope', 'ComplaintAssementService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, ComplaintAssementService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.Complaints = [];
    $scope.Investigators = [];
    $scope.model = { FILES: [] };
    $scope.complaint = {};
    $scope.listBlockShow = false;
    $scope.disableSubmitBtn = false;
    $scope.Statuses = ['Close with Comments', 'Proceeding for Review'];
    $scope.ComplaintCategories = ['Critical', 'Major', 'Minor'];
    $scope.Reviewers = []
    $scope.OBSERVATION = { ID: 0, ASSESMENT_DATE: $filter("date")(new Date(), 'dd/MM/yyyy'), COMPLAINT_NO:"" }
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
        ComplaintAssementService.getComplaintList().then(response => {
            $scope.Complaints = response.data;
        })
    }

    $scope.GetEmployeename = function () {
        ComplaintAssementService.GetEmployeename().then(response => {
            $scope.model.ASSESMENT_BY_NAME = response.data
        })
    }
    $scope.GetEmployeename();

    $scope.GetReviewers = function () {
        ComplaintAssementService.GetUserList(3).then(response => {
            $scope.Reviewers = response.data;
        })
    }

    $scope.GetReviewers();
    $scope.getComplaintList();
    $scope.onComplaintChange = function () {
        $scope.complaint = $scope.Complaints.find(e => e.COMPLAINT_NO == $scope.model.COMPLAINT_NO)
        ComplaintAssementService.getAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
        });
        ComplaintAssementService.getReviewData($scope.model.COMPLAINT_NO).then(response => {
            if (response.data.length > 0) {
                $scope.OBSERVATION = response.data[0];
                $scope.OBSERVATION.ASSESMENT_DATE = $filter("date")(new Date(), 'dd/MM/yyyy')

                $scope.OBSERVATION.START_DATE = $scope.formattedDate(response.data[0].START_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data[0].START_DATE);
                $scope.OBSERVATION.END_DATE = $scope.formattedDate(response.data[0].END_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data[0].END_DATE);
                $scope.SaveBtnText = "Update";
            } else {
                $scope.OBSERVATION = {
                    ASSESMENT_DATE: $filter("date")(new Date(), 'dd/MM/yyyy'),
                    ID: 0
                };
            }
        });
    }

    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=2"
            + "&COMPLAINT_NO=" + $scope.OBSERVATION.COMPLAINT_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    $scope.SaveData = function () {
        var valid = true;
        if ($scope.OBSERVATION === undefined) valid = false;
        if ($scope.OBSERVATION.STATUS === undefined) valid = false;
        if ($scope.complaint.COMPLAINT_NO === undefined) valid = false;
        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            return;
        }

        if ($scope.OBSERVATION.IS_SUBMIT == 'Y') {
            if ($scope.OBSERVATION.STATUS == undefined || $scope.OBSERVATION.STATUS == null || $scope.OBSERVATION.STATUS == "") {
                notificationservice.Notification("Status is required!", false, "");
                $scope.OBSERVATION.IS_SUBMIT == 'N'
                return;
            }
        }

        if ($scope.OBSERVATION.STATUS == "Close with Comments") {
            $scope.OBSERVATION.REVIEWED_BY = null;
        }
        else {
            if ($scope.OBSERVATION.REVIEWED_BY == undefined
                || $scope.OBSERVATION.REVIEWED_BY == null
                || $scope.OBSERVATION.REVIEWED_BY == "") {
                notificationservice.Notification("Reviewed by field is required!", false, "");
                return;
            }
        }

        var files = document.getElementById("FILES").files;
        $scope.model.COMPLAINT_NO = $scope.complaint.COMPLAINT_NO;
        $scope.model.FILES = files;

        const objNew = {
            ID: $scope.OBSERVATION.ID,
            ASSESMENT_COMMENT: ($scope.OBSERVATION.ASSESMENT_COMMENT !== undefined && $scope.OBSERVATION.ASSESMENT_COMMENT !== null) ? $scope.OBSERVATION.ASSESMENT_COMMENT : '',
            COMPLAINT_CATEGORY: ($scope.OBSERVATION.COMPLAINT_CATEGORY !== undefined && $scope.OBSERVATION.COMPLAINT_CATEGORY !== null) ? $scope.OBSERVATION.COMPLAINT_CATEGORY : '',
            ASSESMENT_BY: ($scope.OBSERVATION.ASSESMENT_BY !== undefined && $scope.OBSERVATION.ASSESMENT_BY !== null) ? $scope.OBSERVATION.ASSESMENT_BY : '',
            IMMEDIATE_ACTION: ($scope.OBSERVATION.IMMEDIATE_ACTION !== undefined && $scope.OBSERVATION.IMMEDIATE_ACTION !== null) ? $scope.OBSERVATION.IMMEDIATE_ACTION : '',
            REVIEWED_BY: ($scope.OBSERVATION.REVIEWED_BY !== undefined && $scope.OBSERVATION.REVIEWED_BY !== null) ? $scope.OBSERVATION.REVIEWED_BY : '',
            COMMENTS: ($scope.OBSERVATION.COMMENTS !== undefined && $scope.OBSERVATION.COMMENTS !== null) ? $scope.OBSERVATION.COMMENTS : '',
            STATUS: $scope.OBSERVATION.STATUS,
            START_DATE: $scope.convertToDate($scope.OBSERVATION.START_DATE),
            END_DATE: $scope.convertToDate($scope.OBSERVATION.END_DATE),
            COMPLAINT_NO: $scope.OBSERVATION.COMPLAINT_NO,
            IS_SUBMIT: $scope.OBSERVATION.IS_SUBMIT??"N"
        };
        const objArray = [];
        objArray.push(objNew);
        $scope.model.COMPLAINT_REVIEW_ASSESMENTs = objArray;
        $scope.model.Attachments = [];
        ComplaintAssementService.addOrUpdate($scope.model, files).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                if (response.data.Data.COMPLAINT_REVIEW_ASSESMENTs.length > 0) {
                    $scope.OBSERVATION = response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0];
                    $scope.OBSERVATION.ASSESMENT_DATE = $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].ENTRY_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].ENTRY_DATE)
                    $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].START_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].START_DATE);
                    $scope.OBSERVATION.START_DATE = $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].START_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].START_DATE);
                    $scope.OBSERVATION.END_DATE = $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].END_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].END_DATE);
                    $scope.OBSERVATION.FILES = null;
                    $scope.OBSERVATION.REVIEWED_BY = response.data.Data.COMPLAINT_REVIEW_ASSESMENTs[0].REVIEWED_BY?.toString();

                    document.getElementById("FILES").value = '';
                } else {
                    $scope.OBSERVATION = {};
                }
                $scope.complaint.Attachments = [...$scope.complaint.Attachments, ...response.data.Data.CUSTOMER_COMPLAINT_ATTACHMENTs];
                $scope.SaveBtnText = "Update";
            }
        })
    }


    $scope.Submit = function () {
        $scope.OBSERVATION.IS_SUBMIT = 'Y';
        $scope.SaveData();
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Complaint Data");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'COMPLAINT_NO', displayName: 'Complaint No', width: '12%' },
        { name: 'REVIEW_DATE', displayName: 'Assessment Date', width: '10%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '17%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '17%' },
        { name: 'NATURE_OF_COMPLAINT_NAME', displayName: 'Complaint Nature', width: '15%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Complaint Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }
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
        $scope.model.COMPLAINT_NO = entity.COMPLAINT_NO;

        ComplaintAssementService.GetComplaintDetail(entity.COMPLAINT_NO).then(response => {
            $scope.complaint = response.data[0];
        })

        ComplaintAssementService.getAttachment(entity.COMPLAINT_NO).then(response => {
            $scope.complaint.Attachments = response.data;
        })

        ComplaintAssementService.getReviewData(entity.COMPLAINT_NO).then(response => {
            if (response.data.length > 0) {
                $scope.OBSERVATION = response.data[0];
                $scope.OBSERVATION.ASSESMENT_DATE = $scope.formattedDate(response.data[0].ENTRY_DATE)
                $scope.OBSERVATION.START_DATE = $scope.formattedDate(response.data[0].START_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data[0].START_DATE);
                $scope.OBSERVATION.END_DATE = $scope.formattedDate(response.data[0].END_DATE) == '01/01/1970' ? null : $scope.formattedDate(response.data[0].END_DATE);
            } else {
                $scope.OBSERVATION = {};
            }
        });
        $scope.BackToForm();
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
        ComplaintAssementService.getCompliantReviews().then(response => {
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
            ComplaintAssementService.deleteAttachment(item).then(response => {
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
        window.location.href = "/QMS/InitialAssessment/ComplaintAssement";
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        ComplaintAssementService.getCompliantReviews(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.SendNotification = function () {
        var users = [];
        users.push($scope.OBSERVATION.REVIEWED_BY);

        connection.invoke("SendMessage", users, "You have a complaint to review! Check out the notification for detail!!!!").catch(function (err) {
            return console.error(err.toString());
        });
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
