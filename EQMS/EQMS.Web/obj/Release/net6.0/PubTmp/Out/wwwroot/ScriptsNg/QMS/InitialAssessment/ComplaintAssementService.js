ngApp.service("ComplaintAssementService", function ($http, Upload) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.getComplaintList = function () {
        return $http.get('/QMS/InitialAssessment/GetComplaintList');
    }

    this.GetComplaintDetail = function (complaintNo) {
        return $http.get(`/QMS/Complaint/GetComplaint?complaintNo=` + complaintNo);
    }

    this.getAttachment = function (complaintNo) {
        return $http.get('/QMS/Complaint/GetAttachment?complaintNo=' + complaintNo)
    }

    this.getReviewData = function (complaintNo) {
        return $http.get('/QMS/InitialAssessment/GetReviewData?complaintNo=' + complaintNo)
    }
    this.addOrUpdate = function (model, files) {
        var fd = new FormData();
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
        }
        fd.append("COMPLAINT_NO", model.COMPLAINT_NO);
        fd.append("SEND_TO", model.SEND_TO)
        fd.append("SEND_CC", model.SEND_CC)
        fd.append("COMPLAINT_DETAILS", model.COMPLAINT_DETAILS ?? "")
        fd.append("PRODUCT_CODE", model.PRODUCT_CODE)
        fd.append("TITLE_OF_COMPLAINT", model.TITLE_OF_COMPLAINT)
        fd.append("NATURE_OF_COMPLAINT_CODE", model.NATURE_OF_COMPLAINT_CODE ?? "")
        fd.append("MANUFACTURING_SITE_CODE", model.MANUFACTURING_SITE_CODE ?? "")
        fd.append("BATCH_NO", model.BATCH_NO)
        fd.append("COMPLAINT_RECEIVE_FROM", model.COMPLAINT_RECEIVE_FROM ?? "")
        fd.append("IS_SUBMIT", model.IS_SUBMIT ?? 'N')
        fd.append("REVIEW_STATUS", model.REVIEW_STATUS)

        model.COMPLAINT_REVIEW_ASSESMENTs.forEach(function (review, index) {
            for (var key in review) {
                fd.append(`COMPLAINT_REVIEW_ASSESMENTs[${index}].${key}`, review[key]);
            }
        });

        return $http.post('/QMS/InitialAssessment/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });



    }

    this.getCompliantReviews = function (model) {
        return $http.post('/QMS/InitialAssessment/GetCompliantReviews', model);
    }

    this.deleteAttachment = function (model) {
        return $http.post('/QMS/InitialAssessment/DeleteAttachment', model);
    }

    this.GetUserList = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }

});