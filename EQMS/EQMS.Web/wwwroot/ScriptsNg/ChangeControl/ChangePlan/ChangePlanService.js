ngApp.service("Service", function ($http) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetCCNumbers = function () {
        return $http.get('/ChangeControl/ChangePlan/GetCCNumbers');
    }
    this.GetImpactAssessors = function (ccRaiseNo) {
        return $http.get("/ChangeControl/ChangeReview/GetAccessor?ccRaiseNo=" + ccRaiseNo);
    }
    this.GetCCRaiseNo = function (raiseCCNo) {
        return $http.get('/ChangeControl/RaiseCC/GetRaiseCC?raiseCCNo=' + raiseCCNo);
    }
    this.GetReviewData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangeReview/GetCCReview?ccRaiseNo=' + raiseCCNo)
    }
    this.GetImapctData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ImpactAssessment/GetImpactAssessment?ccRaiseNo=' + raiseCCNo);
    }
    this.GetChangePlanData = function (raiseCCNo) {
        return $http.get('/ChangeControl/FunctionalApproval/GetChangePlan?raiseCCNo=' + raiseCCNo)
    }
    this.GetFunctionalApprovalData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangePlanApproval/GetFunctionalApproval?raiseCCNo=' + raiseCCNo)
    }

    this.GetPlanApprovalData = function (raiseCCNo) {
        return $http.get('/ChangeControl/Implementation/GetPlanApproval?raiseCCNo=' + raiseCCNo)
    }

    this.FilterCCPlans = function (data) {
        return $http.post('/ChangeControl/ChangePlan/PlanList', data);
    }

    this.GetFuncApprover = function (ccRaiseNo) {
        return $http.get('/ChangeControl/ChangePlan/GetFuncApprover?ccRaiseNo=' + ccRaiseNo);
    }
    this.GetActionSummery = function (ccRaiseNo) {
        return $http.get('/ChangeControl/ChangePlan/GetActionSummery?ccRaiseNo=' + ccRaiseNo);
    }

    this.GetAttachment = function (raiseNo) {
        return $http.get('/ChangeControl/RaiseCC/GetAttachment?raiseNo=' + raiseNo);
    }
    this.GetUserByType = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }
    this.DeleteAttachment = function (model) {
        return $http.post('/ChangeControl/RaiseCC/DeleteAttachment', model);
    }

    this.AddOrUpdate = function (model, files) {
        var fd = new FormData();
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
        }

        fd.append("CHANGE_PLAN_ID", model.CHANGE_PLAN_ID);
        fd.append("CC_RAISE_ID", model.CC_RAISE_ID);
        fd.append("CC_RAISE_NO", model.CC_RAISE_NO);
        fd.append("RISK_ASSESSMENT_COMMENT", model.RISK_ASSESSMENT_COMMENT??"");
        fd.append("ACTION_COMPLETION_DATE", model.ACTION_COMPLETION_DATE);
        fd.append("QUALITY_APPROVER_ID", model.QUALITY_APPROVER_ID);
        fd.append("CHANGE_CATEGORY", model.CHANGE_CATEGORY);
        fd.append("IS_SUBMIT", model.IS_SUBMIT ?? 'N');

        model.CC_CHANGE_PLAN_FUNC_APPROVERs.forEach((e, index) => {
            fd.append(`CC_CHANGE_PLAN_FUNC_APPROVERs[${index}].FUNCTIONAL_APPROVER_ID`, e.FUNCTIONAL_APPROVER_ID)
            fd.append(`CC_CHANGE_PLAN_FUNC_APPROVERs[${index}].ID`, 0)
        })

        model.CC_CHANGE_PLAN_ACTION_SUMMARies.forEach((e, index) => {
            fd.append(`CC_CHANGE_PLAN_ACTION_SUMMARies[${index}].ACTION`, e.ACTION??"")
            fd.append(`CC_CHANGE_PLAN_ACTION_SUMMARies[${index}].RESPONSIBILITY`, e.RESPONSIBILITY??"")
            fd.append(`CC_CHANGE_PLAN_ACTION_SUMMARies[${index}].TARGET_DATE`, e.TARGET_DATE)
            fd.append(`CC_CHANGE_PLAN_ACTION_SUMMARies[${index}].ID`, 0)
        })

        return $http.post('/ChangeControl/ChangePlan/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        })
    }
})