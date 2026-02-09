ngApp.service("InvestigationOutcomeService", function ($http, Upload) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetDeviationList = function () {
        return $http.get('/Deviation/InvestigationCapa/GetDeviationList');
    }
    this.GetAttachment = function (raiseDVNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?raiseDVNo=' + raiseDVNo);
    }
    this.GetReviewData = function (deviationNo) {
        return $http.get('/Deviation/InvestigationCapa/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetUserByType = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }
    this.getAssessmentData = function (deviationNo) {
        return $http.get('/Deviation/InitialAssessment/GetReviewData?deviationNo=' + deviationNo)
    }
    this.getAttachment = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?deviationNo=' + deviationNo)
    }
    this.GetDeviationDetails = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetFunctionalApprover = function (id) {
        return $http.get('/Deviation/InvestigationCapa/GetFunctionalApprover?id=' + id)
    }

    this.GetCapa = function (id) {
        return $http.get('/Deviation/InvestigationCapa/GetCapa?id=' + id);
    }
    this.AddOrUpdate = function (model) {
        var fd = new FormData();

        for (var i = 0; i < model.FILES.length; i++) {
            fd.append("files", model.FILES[i])
        }
        
        fd.append("ID", model.ID ?? 0);
        fd.append("INVESTIGATION_DETAILS", model.INVESTIGATION_DETAILS ?? "");
        fd.append("ROOT_CAUSE_ANALYSIS", model.ROOT_CAUSE_ANALYSIS ?? "")
        fd.append("INVESTIGATION_FINDINGS", model.INVESTIGATION_FINDINGS ?? "")
        fd.append("DEVIATION_NO", model.DEVIATION_NO ?? "")
        fd.append("IS_SUBMIT", model.IS_SUBMIT ?? 'N')
        fd.append("QUALITY_APPROVER_ID", model.QUALITY_APPROVER_ID ?? "")
        fd.append("RISK_ASSESSMENT", model.RISK_ASSESSMENT ?? "")
        fd.append("CO_TARGET_DATE", model.CA_TARGET_DATE)
        fd.append("CA_TARGET_DATE", model.CA_TARGET_DATE)
        fd.append("PA_TARGET_DATE", model.PA_TARGET_DATE)

        model.DV_CAPA_PLANs?.forEach((e, index) => {
            fd.append(`DV_CAPA_PLANs[${index}].ACTION`, e.ACTION)
            fd.append(`DV_CAPA_PLANs[${index}].RESPONSIBILITY`, e.RESPONSIBILITY ?? "")
            fd.append(`DV_CAPA_PLANs[${index}].TARGET_DATE`, ConvertDate(e.TARGET_DATE))
            fd.append(`DV_CAPA_PLANs[${index}].TYPE`, e.TYPE)
        })
        model.DV_FUNCTIONAL_APPROVERs.forEach((e, index) => {
            fd.append(`DV_FUNCTIONAL_APPROVERs[${index}].APPROVER_ID`, e.APPROVER_ID)
            //fd.append(`DV_FUNCTIONAL_APPROVERs[${index}].USER_ID`, e.USER_ID); 
            fd.append(`DV_FUNCTIONAL_APPROVERs[${index}].INVESTIGATION_ID`, e.INVESTIGATION_ID)
        })
        return $http.post('/Deviation/InvestigationCapa/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        })
    }
    
    this.GetFilteredReview = function (model) {
        return $http.post('/Deviation/InvestigationCapa/GetFilteredReview', model);
    }

    let ConvertDate = function (date) {
        var dt = date?.split('/');
        if (dt != null && dt.length > 0) {
            return dt[2] + "/" + dt[1] + "/" + dt[0];
        }
        else
            return null;
    }

});