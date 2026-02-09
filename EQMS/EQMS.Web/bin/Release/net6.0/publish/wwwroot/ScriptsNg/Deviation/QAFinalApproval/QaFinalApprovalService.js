ngApp.service("QaApprovalService", ['$http', function ($http) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetPendingDeviationList = function () {
        return $http.get('/Deviation/QAFinalApproval/GetPendingDeviationList');
    }
    this.GetSearchData = function (model) {
        return $http.post('/Deviation/QAFinalApproval/GetSearchData', model);
    }
    this.GetDetails = function (deviationNo) {
        return $http.get('/Deviation/QAFinalApproval/GetDetails?deviationNo=' + deviationNo)
    }
    this.AddOrUpdate = function (model) {
        return $http.post('/Deviation/QAFinalApproval/AddOrUpdate', model);
    }
    this.getAttachment = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?deviationNo=' + deviationNo)
    }
    this.GetFunctionalApproverDetails = function (deviationNo) {
        return $http.get(`/Deviation/DeviationStatus/GetFunctionalApprover?deviationNo=` + deviationNo);
    }
    this.GetQualityApproverDetails = function (deviationNo) {
        return $http.get(`/Deviation/InvestigationCapa/GetReviewData?deviationNo=` + deviationNo);
    }
    this.GetInitialAssessment = function (deviationNo) {
        return $http.get('/Deviation/InitialAssessment/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetFunctionalApproval = function (deviationNo) {
        return $http.get('/Deviation/CapaFunctionalApproval/GetFunctionalDetails?deviationNo=' + deviationNo)
    }
    this.GetInvestigation = function (deviationNo) {
        return $http.get('/Deviation/InvestigationCapa/GetInvestigationDetails?deviationNo=' + deviationNo)
    }
    this.GetQualityApproval = function (deviationNo) {
        return $http.get('/Deviation/CapaQualityApproval/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetDeviationDetails = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetCapaDetails = function (id) {
        return $http.get('/Deviation/InvestigationCapa/GetCapa?id=' + id);
    }
    this.GetCapaFinalReview = function (DEVIATION_NO) {
        return $http.get('/Deviation/CapaExecution/GetCapa?DEVIATION_NO=' + DEVIATION_NO);
    }
    this.GetFinalReview = function (deviationNo) {
        return $http.get('/Deviation/CapaExecution/GetReviewData?deviationNo=' + deviationNo)
    }
}]);