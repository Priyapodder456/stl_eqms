ngApp.service("ComplaintReviewService", function ($http, Upload) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.getComplaintList = function () {
        return $http.get('/QMS/ComplaintReview/GetComplaintList');
    }
    this.getInvestigators = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }

    this.getAttachment = function (complaintNo) {
        return $http.get('/QMS/Complaint/GetAttachment?complaintNo=' + complaintNo)
    }

    this.getAssessmentData = function (complaintNo) {
        return $http.get('/QMS/InitialAssessment/GetAssessment?complaintNo=' + complaintNo)
    }

    this.GetInvestigator = function (complaintNo) {
        return $http.get('/QMS/ComplaintReview/GetInvestigator?complaintNo=' + complaintNo)
    }

    this.addOrUpdate = function (files, model) {
        var fd = new FormData();
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
        }
        fd.append("ID", model.ID??0);
        fd.append("COMPLAINT_NO", model.COMPLAINT_NO);
        fd.append("START_DATE", model.START_DATE??'');
        fd.append("END_DATE", model.END_DATE??'');

        fd.append("COMMENTS", model.COMMENTS??'')
        fd.append("STATUS", model.STATUS??'')
        fd.append("TITLE_OF_COMPLAINT", model.TITLE_OF_COMPLAINT)

        fd.append("IS_SUBMIT", model.IS_SUBMIT ?? 'N')
        model.COMPLAINT_INVESTIGATORs?.forEach(function (investigator, index) {
            for (var key in investigator) {
                fd.append(`COMPLAINT_INVESTIGATORs[${index}].${key}`, investigator[key]);
            }
        });
        return $http.post('/QMS/ComplaintReview/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }

    this.getCompliantReviews = function (data) {
        return $http.post('/QMS/ComplaintReview/ReviewList', data);
    }

    this.deleteAttachment = function (model) {
        return $http.post('/QMS/InitialAssessment/DeleteAttachment', model);
    }

    //this.GetUserList = function () {
    //    return $http.get('/Security/User/LoadData')
    //}

    this.GetComplaintDetail = function (complaintNo) {
        return $http.get(`/QMS/Complaint/GetComplaint?complaintNo=` + complaintNo);
    }

});