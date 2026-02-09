ngApp.service("Service", function ($http) {
    this.GetDeviationNumbers = function () {
        return $http.post('/Deviation/DeviationStatus/GetDeviationNumbers');
    }
    this.GetDeviations = function (data) {
        return $http.post('/Deviation/DeviationStatus/GetDeviations', data);
    }
    this.GetCAPADeviationList = function (data) {
        return $http.post('/Deviation/DeviationStatus/GetCAPADeviationList', data);
    }
    this.GetDeviationDetail = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetAssessment = function (deviationNo) {
        return $http.get('/Deviation/InitialAssessment/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetInvestigation = function (deviationNo) {
        return $http.get('/Deviation/InvestigationCapa/GetInvestigationDetails?deviationNo=' + deviationNo)
    }
    this.GetFunctionalApprover = function (deviationNo) {
        return $http.get(`/Deviation/DeviationStatus/GetFunctionalApprover?deviationNo=` + deviationNo);
    }
    this.GetCapa = function (id) {
        return $http.get('/Deviation/InvestigationCapa/GetCapa?id=' + id);
    }
    this.GetFunctionalApproval = function (deviationNo) {
        return $http.get('/Deviation/CapaFunctionalApproval/GetFunctionalDetails?deviationNo=' + deviationNo)
    }
    this.GetQualityApproval = function (deviationNo) {
        return $http.get('/Deviation/CapaQualityApproval/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetFinalReview = function (deviationNo) {
        return $http.get('/Deviation/CapaExecution/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetCapaFinalReview = function (DEVIATION_NO) {
        return $http.get('/Deviation/CapaExecution/GetCapa?DEVIATION_NO=' + DEVIATION_NO);
    }
    this.GetFinalApproval = function (deviationNo) {
        return $http.get('/Deviation/QaFinalApproval/GetDetails?deviationNo=' + deviationNo);
    }
})