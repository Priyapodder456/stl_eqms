ngApp.service("FunctionalApprovalService", function ($http) {
    this.GetComplaints = function () {
        return $http.get('/QMS/FunctionalApproval/GetComplaintsForApproval');
    }

    this.GetApprovalList = function (data) {
        return $http.post('/QMS/FunctionalApproval/GetApprovalList', data);
    }

    this.GetAttachment = function (complaintNo) {
        return $http.get('/QMS/Complaint/GetAttachment?complaintNo=' + complaintNo)
    }

    this.GetUsername = function () {
        return $http.get('/Security/User/GetEmployeename');
    }

    this.GetReviewData = function (complaintNo) {
        return $http.get('/QMS/InitialAssessment/GetAssessment?complaintNo=' + complaintNo)
    }

    this.GetInvestigation = function (complaintNo) {
        return $http.get('/QMS/Investigation/GetInvestigationDetails?complaintNo=' + complaintNo)
    }

    //this.GetReviewInvestigation = function (complaintNo) {
    //    return $http.get('/QMS/ReviewInvestigation/GetReview?complaintNo=' + complaintNo)
    //}

    this.GetFuctionalApprovals = function (complaintNo) {
        return $http.get('/QMS/FunctionalApproval/GetFunctionalApproval?complaintNo=' + complaintNo)
    }

    this.GetInialReview = function (complaintNo) {
        return $http.get('/QMS/ComplaintReview/Get?complaintNo=' + complaintNo)
    }

    this.GetUserByType = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }

    this.AddOrUpdate = function (model) {
        return $http.post('/QMS/FunctionalApproval/FunctionalApproval', model);
    }

    this.GetInvestigator = function (complaintNo) {
        return $http.get('/QMS/ComplaintReview/GetInvestigator?complaintNo=' + complaintNo)
    }

    this.GetCapa = function (id) {
        return $http.get('/QMS/Investigation/GetCapa?id=' + id);
    }


    this.GetFunctionalApprover = function (complaintNo) {
        return $http.get(`/QMS/ComplaintStatus/GetFunctionalApprover?complaintNo=` + complaintNo);
    }

    this.GetQualityApprover = function (complaintNo) {
        return $http.get(`/QMS/ComplaintStatus/GetQualityApprover?complaintNo=` + complaintNo);
    }
})