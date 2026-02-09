ngApp.service("InvestigationService", function ($http) {
    this.GetComplaints = function () {
        return $http.get('/QMS/Investigation/GetComplaintList');
    }
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetUserByType = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }

    this.GetAttachment = function (complaintNo) {
        return $http.get('/QMS/Complaint/GetAttachment?complaintNo=' + complaintNo)
    }
    
    this.GetComplaintDetails = function (complaintNo) {
        return $http.get('/QMS/Investigation/GetComplaintDetails?complaintNo=' + complaintNo)
    }

    this.GetInvestigationList = function (model) {
        return $http.post('/QMS/Investigation/GetInvestigationList', model)
    }

    this.GetInvestigationDetails = function (complaintNo) {
        return $http.get('/QMS/Investigation/GetInvestigationDetails?complaintNo=' + complaintNo)
    }

    this.GetInialReview = function (complaintNo) {
        return $http.get('/QMS/ComplaintReview/Get?complaintNo=' + complaintNo)
    }

    this.GetFunctionalApprover = function (id) {
        return $http.get('/QMS/Investigation/GetFunctionalApprover?id=' + id)
    }

    this.GetQualityApprover = function (id) {
        return $http.get('/QMS/Investigation/GetQualityApprover?id=' + id)
    }

    this.GetCapa = function (id) {
        return $http.get('/QMS/Investigation/GetCapa?id=' + id);
    }

    this.AddOrUpdate = function (files, model) {
        var fd = new FormData();
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
            //data.append(files[i].name, files[i]);
        }
        fd.append("ID", model.ID ?? 0);
        fd.append("INVESTIGATION_DETAILS", model.INVESTIGATION_DETAILS??"");
        fd.append("ROOT_CAUSE", model.ROOT_CAUSE??"")
        fd.append("INVESTIGATION_RESULT", model.INVESTIGATION_RESULT ??"")
        fd.append("CORRECTIVE_ACTION", model.CORRECTIVE_ACTION??"")
        fd.append("PREVENTIVE_ACTION", model.PREVENTIVE_ACTION??"")
        fd.append("CA_RESPONSIBILITY", model.CA_RESPONSIBILITY ?? "")
        fd.append("PA_RESPONSIBILITY", model.PA_RESPONSIBILITY ?? "")
        fd.append("CA_TARGET_DATE", model.CA_TARGET_DATE)
        fd.append("PA_TARGET_DATE", model.PA_TARGET_DATE)
        fd.append("COMPLAINT_NO", model.COMPLAINT_NO ?? "")
        fd.append("IS_SUBMIT", model.IS_SUBMIT ?? 'N')
        fd.append("REVIEW_INVESTIGATION_ID", model.REVIEW_INVESTIGATION_ID ?? "")
        fd.append("FUNCTIONAL_REVIEW_ID", model.FUNCTIONAL_REVIEW_ID ?? "")
        fd.append("QUALITY_APPROVAL_ID", model.QUALITY_APPROVAL_ID ?? "")
        fd.append("RISK_ASSESSMENT", model.RISK_ASSESSMENT ?? "")

        model.CA_PAs?.forEach((e, index) => {
            fd.append(`CA_PAs[${index}].ACTION`, e.ACTION)
            fd.append(`CA_PAs[${index}].RESPONSIBILITY`, e.RESPONSIBILITY ?? "")
            fd.append(`CA_PAs[${index}].TARGET_DATE`, convertToDate(e.TARGET_DATE))
            fd.append(`CA_PAs[${index}].TYPE`, e.TYPE)
        })

        model.FUNCTIONAL_APPROVERs.forEach((e, index) => {
            fd.append(`FUNCTIONAL_APPROVERs[${index}].USER_ID`, e.USER_ID)
            fd.append(`FUNCTIONAL_APPROVERs[${index}].USER_TYPE_ID`, e.USER_TYPE_ID)
            fd.append(`FUNCTIONAL_APPROVERs[${index}].REVIEWER_TYPE`, e.REVIEWER_TYPE)
        })

        model.QUALITY_APPROVERs.forEach((e, index) => {
            fd.append(`QUALITY_APPROVERs[${index}].USER_ID`, e.USER_ID)
            fd.append(`QUALITY_APPROVERs[${index}].USER_TYPE_ID`, e.USER_TYPE_ID)
            fd.append(`QUALITY_APPROVERs[${index}].REVIEWER_TYPE`, e.REVIEWER_TYPE)
        })

        return $http.post('/QMS/Investigation/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }

    this.GetInvestigator = function (complaintNo) {
        return $http.get('/QMS/ComplaintReview/GetInvestigator?complaintNo=' + complaintNo)
    }

    //this.GetReview = function (complaintNo) {
    //    return $http.get(`/QMS/ReviewInvestigation/GetLastReview?complaintNo=` + complaintNo);
    //}

    this.GetFunctionalApproval = function (complaintNo) {
        return $http.get('/QMS/FunctionalApproval/GetFunctionalApproval?complaintNo=' + complaintNo)
    }

    this.GetQualityApproval = function (complaintNo) {
        return $http.get(`/QMS/QualityApproval/GetQualityApproval?complaintNo=` + complaintNo);
    }

    this.DeleteAttachment = function (model) {
        return $http.post('/QMS/Complaint/DeleteAttachment', model);
    }

    convertToDate = function (dateString) {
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
})