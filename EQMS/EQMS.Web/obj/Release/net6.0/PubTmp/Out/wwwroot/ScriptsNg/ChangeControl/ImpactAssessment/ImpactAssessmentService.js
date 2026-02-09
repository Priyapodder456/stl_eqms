ngApp.service("ImpactAssessmentService", function ($http) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.getReviewList = function () {
        return $http.get('/ChangeControl/ImpactAssessment/GetRaiseCCList');
    }

    this.GetImpactAssessors = function (ccRaiseNo) {debugger
        return $http.get("/ChangeControl/ChangeReview/GetAccessor?ccRaiseNo=" + ccRaiseNo);
    }

    this.GetCCRaiseNo = function (raiseCCNo) {
        return $http.get('/ChangeControl/RaiseCC/GetRaiseCC?raiseCCNo=' + raiseCCNo);
    }
    this.LoadDataUser = function () {
        return $http.get('/Security/User/LoadData');
    }
    this.GetReviewData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangeReview/GetCCReview?ccRaiseNo=' + raiseCCNo)
    }
    this.GetImpactData = function (raiseCCNo) {
        return $http.get('/ChangeControl/ImpactAssessment/GetImpactAssessmentByUserId?ccRaiseNo=' + raiseCCNo)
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

    this.addOrUpdate = function (model) {
        return $http.post('/ChangeControl/ImpactAssessment/AddOrUpdate', model)
    }

    this.FilterAssessment = function (data) {
        return $http.post('/ChangeControl/ImpactAssessment/FilterAssessment' , data);
    }
    this.GetAttachment = function (raiseNo) {
        return $http.get('/ChangeControl/RaiseCC/GetAttachment?raiseNo=' + raiseNo);
    }
})