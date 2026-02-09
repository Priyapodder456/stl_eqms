ngApp.service("Service", function ($http) {
    this.GetPlanApprovalRaiseList = function () {
        return $http.get('/ChangeControl/Implementation/GetPlanApprovalList');
    }

    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }

    this.GetImpactAssessors = function (ccRaiseNo) {
        return $http.get("/ChangeControl/ChangeReview/GetAccessor?ccRaiseNo=" + ccRaiseNo);
    }

    this.GetUserByType = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }

    this.GetCCRaiseNo = function (raiseCCNo) {
        return $http.get('/ChangeControl/RaiseCC/GetRaiseCC?raiseCCNo=' + raiseCCNo);
    }

    this.GetChangeReviewData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangeReview/GetCCReview?ccRaiseNo=' + raiseCCNo)
    }

    this.GetImpactData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ImpactAssessment/GetImpactAssessment?ccRaiseNo=' + raiseCCNo)
    }

    this.GetChangePlanData = function (raiseCCNo) {
        return $http.get('/ChangeControl/FunctionalApproval/GetChangePlan?raiseCCNo=' + raiseCCNo)
    }
    this.GetChangePlanSummaries = function (raiseCCNo) {
        return $http.get('/ChangeControl/FunctionalApproval/GetChangePlanSummaries?raiseCCNo=' + raiseCCNo)
    }

    this.GetFunctionalApprovalData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangePlanApproval/GetFunctionalApproval?raiseCCNo=' + raiseCCNo)
    }
    this.GetQualityReviewData = function (raiseCCNo) {
        return $http.get('/ChangeControl/QualityReview/GetQualityReviewData?raiseCCNo=' + raiseCCNo)
    }
    this.GetAttachment = function (raiseNo) {
        return $http.get('/ChangeControl/RaiseCC/GetAttachment?raiseNo=' + raiseNo);
    }
    this.DeleteAttachment = function (model) {
        return $http.post('/ChangeControl/RaiseCC/DeleteAttachment', model);
    }

    this.GetPlanApprovalData = function (raiseCCNo) {
        return $http.get('/ChangeControl/Implementation/GetPlanApproval?raiseCCNo=' + raiseCCNo)
    }


    this.GetImplementationData = function (raiseCCNo) {
        return $http.get('/ChangeControl/QualityReview/GetImplementationData?raiseCCNo=' + raiseCCNo)
    }

    this.GetImplementationStatusDetails = function (raiseCCNo) {
        return $http.get('/ChangeControl/Implementation/GetImplementationStatusDetails?raiseCCNo=' + raiseCCNo);
    }

    this.FilterImplementationData = function (data) {
        return $http.post('/ChangeControl/Implementation/FilterImplementationList', data);
    }

    this.AddOrUpdate = function (model, files) {
        var fd = new FormData();
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
        }

        fd.append("IMPLEMENTATION_ID", model.IMPLEMENTATION_ID);
        fd.append("CC_RAISE_ID", model.CC_RAISE_ID);
        fd.append("CC_RAISE_NO", model.CC_RAISE_NO);
        fd.append("QUALITY_FINAL_APPROVER_ID", model.QUALITY_FINAL_APPROVER_ID);
        fd.append("IMPLEMENTATION_DATE", model.IMPLEMENTATION_DATE);
        fd.append("IMPLEMENTED_BY_ID", model.QUALITY_APPROVER_ID);
        fd.append("IS_SUBMIT", model.IS_SUBMIT ?? 'N');


        model.CC_IMPLEMENTATION_PLAN_STATUSes.forEach((e, index) => {
            fd.append(`CC_IMPLEMENTATION_PLAN_STATUSes[${index}].ACTION`, e.ACTION??"")
            fd.append(`CC_IMPLEMENTATION_PLAN_STATUSes[${index}].RESPONSIBILITY`, e.RESPONSIBILITY??"")
            fd.append(`CC_IMPLEMENTATION_PLAN_STATUSes[${index}].TARGET_DATE`, e.TARGET_DATE)
            fd.append(`CC_IMPLEMENTATION_PLAN_STATUSes[${index}].STATUS`, e.STATUS??"")
            fd.append(`CC_IMPLEMENTATION_PLAN_STATUSes[${index}].REMARKS`, e.REMARKS??"")
            fd.append(`CC_IMPLEMENTATION_PLAN_STATUSes[${index}].ID`, 0)
        })

        return $http.post('/ChangeControl/Implementation/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        })
    }
})