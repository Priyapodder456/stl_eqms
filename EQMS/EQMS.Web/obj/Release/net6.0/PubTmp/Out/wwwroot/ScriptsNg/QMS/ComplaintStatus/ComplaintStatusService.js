ngApp.service("Service", function ($http) {
    this.GetComplaintNumbers = function () {
        return $http.post('/QMS/ComplaintStatus/GetComplaintNumbers');
    }

    this.GetManufacturingSite = function () {
        return $http.post('/QMS/ComplaintStatus/GetManufacturingSites');
    }

    this.GetComplaints = function (data) {
        return $http.post('/QMS/ComplaintStatus/GetComplaints', data);
    }

    // for details
    this.GetComplaintDetail = function (complaintNo) {
        return $http.get(`/QMS/Complaint/GetComplaint?complaintNo=` + complaintNo);
    }

    this.GetAssessment = function (complaintNo) {
        return $http.get(`/QMS/InitialAssessment/GetAssessment?complaintNo=` + complaintNo);
    }

    this.GeInitialReview = function (complaintNo) {
        return $http.get(`/QMS/ComplaintReview/Get?complaintNo=` + complaintNo);
    }

    this.GetInvestigation = function (complaintNo) {
        return $http.get(`/QMS/Investigation/GetInvestigationDetails?complaintNo=` + complaintNo);
    }

    this.GetFunctionalApproval = function (complaintNo) {
        return $http.get(`/QMS/FunctionalApproval/GetFunctionalApproval?complaintNo=` + complaintNo);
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

    this.GetCapaStatusReview = function (complaintNo) {
        return $http.get('/QMS/CapaStatus/GetCapaStatusReview?complaintNo=' + complaintNo);
    }

    this.GetAttachment = function (complaintNo) {
        return $http.get('/QMS/Complaint/GetAttachment?complaintNo=' + complaintNo)
    }

    this.GetCapa = function (id) {
        return $http.get('/QMS/Investigation/GetCapa?id=' + id);
    }

    this.GetCapaDetails = function (COMPLAINT_NO) {
        return $http.get('/QMS/CapaStatus/GetDetails?COMPLAINT_NO=' + COMPLAINT_NO);
    }
})