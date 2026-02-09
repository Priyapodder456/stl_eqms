ngApp.service("Service", function ($http) {
    this.GetPlanRaiseList = function () {
        return $http.get('/ChangeControl/FunctionalApproval/GetPlanList');
    }
    this.LoadDataUser = function () {
        return $http.get('/Security/User/LoadData');
    }
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetCCRaiseNo = function (raiseCCNo) {
        return $http.get('/ChangeControl/RaiseCC/GetRaiseCC?raiseCCNo=' + raiseCCNo);
    }
    this.GetImpactAssessors = function (ccRaiseNo) {
        return $http.get("/ChangeControl/ChangeReview/GetAccessor?ccRaiseNo=" + ccRaiseNo);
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
    this.GetAttachment = function (raiseNo) {
        return $http.get('/ChangeControl/RaiseCC/GetAttachment?raiseNo=' + raiseNo);
    }
    this.GetAttachmentChangePlan = function (raiseNo) {
        return $http.get('/ChangeControl/ChangePlan/GetAttachment?raiseNo=' + raiseNo);
    }
    this.FilterFuncApproval = function (data) {
        return $http.post('/ChangeControl/FunctionalApproval/FilterFuncApprovalList', data);
    }
    this.AddOrUpdate = function (model) {
        return $http.post('/ChangeControl/FunctionalApproval/AddOrUpdate', model)
    }

    this.GetFunctionalApprovalData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangePlanApproval/GetFunctionalApproval?raiseCCNo=' + raiseCCNo)
    }
})