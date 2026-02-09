ngApp.service("Service", function ($http) {
    this.GetCCRecords = function () {
        return $http.get('/ChangeControl/ChangeControlStatus/GetCCRecords')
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
    this.GetFunctionalApprovalData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangePlanApproval/GetFunctionalApproval?raiseCCNo=' + raiseCCNo)
    }
    this.GetPlanApprovalData = function (raiseCCNo) {
        return $http.get('/ChangeControl/Implementation/GetPlanApproval?raiseCCNo=' + raiseCCNo)
    }
    this.GetImplementationStatus = function (ccRaiseNo) {
        return $http.get('/ChangeControl/Implementation/GetImplementationStatusDetails?raiseCCNo=' + ccRaiseNo);
    }
    this.GetImplementationData = function (raiseCCNo) {
        return $http.get('/ChangeControl/QualityReview/GetImplementationData?raiseCCNo=' + raiseCCNo)
    }
    this.GetQualityReviewData = function (raiseCCNo) {
        return $http.get('/ChangeControl/QualityReview/GetQualityReviewData?raiseCCNo=' + raiseCCNo)
    }
    this.GetAttachment = function (raiseNo) {
        return $http.get('/ChangeControl/RaiseCC/GetAttachment?raiseNo=' + raiseNo);
    }

    this.Search = function (model) {
        return $http.post('/ChangeControl/ChangeControlStatus/Search', model)
    }
})