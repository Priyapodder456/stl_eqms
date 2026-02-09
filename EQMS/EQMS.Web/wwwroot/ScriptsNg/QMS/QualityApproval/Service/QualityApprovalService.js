ngApp.service("QualityApprovalService", function ($http) {
    this.GetComplaints = function () {
        return $http.get('/QMS/QualityApproval/GetComplaintList');
    }

    this.GetReviewList = function (data) {
        return $http.post('/QMS/QualityApproval/GetList', data);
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

    this.GetInialReview = function (complaintNo) {
        return $http.get('/QMS/ComplaintReview/Get?complaintNo=' + complaintNo)
    }

    this.GetFunctionalApproval = function (complaintNo, investigationId) {
        return $http.get('/QMS/FunctionalApproval/GetFunctionalApproval?complaintNo=' + complaintNo)
    }

    this.AddOrUpdate = function (model) {
        return $http.post('/QMS/QualityApproval/AddOrUpdate', model);
    }

    this.GetCapa = function (id) {
        return $http.get('/QMS/Investigation/GetCapa?id=' + id);
    }

    this.GetInvestigator = function (complaintNo) {
        return $http.get('/QMS/ComplaintReview/GetInvestigator?complaintNo=' + complaintNo)
    }

    this.GetQualityApproval = function (complaintNo) {
        return $http.get(`/QMS/QualityApproval/GetQualityApproval?complaintNo=` + complaintNo);
    }


    this.GetFunctionalApprover = function (complaintNo) {
        return $http.get(`/QMS/ComplaintStatus/GetFunctionalApprover?complaintNo=` + complaintNo);
    }

    this.GetQualityApprover = function (complaintNo) {
        return $http.get(`/QMS/ComplaintStatus/GetQualityApprover?complaintNo=` + complaintNo);
    }
})