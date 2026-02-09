ngApp.service("CapaStatusService", function ($http) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }

    this.GetComplaintList = function () {
        return $http.get('/QMS/CapaStatus/GetComplaintList');
    }

    this.GetCapaStatusReview = function (complaintNo) {
        return $http.get('/QMS/CapaStatus/GetCapaStatusReview?complaintNo=' + complaintNo);
    }

    this.AddOrUpdate = function (data, files) {
        var formData = new FormData();
        formData.append("ID", data.ID??0);
        formData.append("COMPLAINT_NO", data.COMPLAINT_NO);
        formData.append("IS_SUBMIT", data.IS_SUBMIT);

        for (var i = 0; i < files.length; i++) {
            formData.append("files", files[i])
            //data.append(files[i].name, files[i]);
        }

        data?.CapaList?.forEach((obj, index) => {
            for (const key in obj) {
                if (obj.hasOwnProperty(key)) {
                    formData.append(`capaList[${index}].${key}`, obj[key]??"");
                }
            }
        });

        return $http.post('/QMS/CapaStatus/AddOrUpdate', formData, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }

    this.DeleteAttachment = function (model) {
        return $http.post('/QMS/Complaint/DeleteAttachment', model);
    }

    this.Search = function (model) {
        return $http.post('/QMS/CapaStatus/Search', model);
    }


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

    //this.GetReview = function (complaintNo) {
    //    return $http.get(`/QMS/ReviewInvestigation/GetLastReview?complaintNo=` + complaintNo);
    //}

    this.GetFunctionalApproval = function (complaintNo) {
        return $http.get(`/QMS/FunctionalApproval/GetFunctionalApproval?complaintNo=` + complaintNo);
    }

    this.GetQualityApproval = function (complaintNo) {
        return $http.get(`/QMS/QualityApproval/GetQualityApproval?complaintNo=` + complaintNo);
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

    this.GetFunctionalApprover = function (complaintNo) {
        return $http.get(`/QMS/ComplaintStatus/GetFunctionalApprover?complaintNo=` + complaintNo);
    }

    this.GetQualityApprover = function (complaintNo) {
        return $http.get(`/QMS/ComplaintStatus/GetQualityApprover?complaintNo=` + complaintNo);
    }
})