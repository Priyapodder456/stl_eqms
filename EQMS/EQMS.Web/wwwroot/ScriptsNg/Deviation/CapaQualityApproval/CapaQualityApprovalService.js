ngApp.service("HttpService", function ($http, Upload) {
    this.GetDeviationList = function () {
        return $http.get('/Deviation/CapaQualityApproval/GetDeviationList');
    }
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }

    this.GetReviewData = function (deviationNo) {
        return $http.get('/Deviation/CapaQualityApproval/GetReviewData?deviationNo=' + deviationNo)
    }
    this.AddOrUpdate = function (model) {
        var fd = new FormData();

        for (var key in model) {
            if (model[key] != undefined && model[key] != null) {
                fd.append(`${key}`, model[key]);
            }
        }

        return $http.post('/Deviation/CapaQualityApproval/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }
    this.GetFilteredReview = function (model) {
        return $http.post('/Deviation/CapaQualityApproval/GetFilteredReview', model);
    }
    this.GetInvestigation = function (deviationNo) {
        return $http.get('/Deviation/InvestigationCapa/GetPartialData?deviationNo=' + deviationNo)
    }
    this.GetCapa = function (id) {
        return $http.get('/Deviation/InvestigationCapa/GetCapa?id=' + id);
    }
    this.GetFunctionalApprover = function (deviationNo) {
        return $http.get(`/Deviation/DeviationStatus/GetFunctionalApprover?deviationNo=` + deviationNo);
    }
    this.GetQualityApprover = function (deviationNo) {
        return $http.get(`/Deviation/InvestigationCapa/GetReviewData?deviationNo=` + deviationNo);
    }
    this.GetInitialAssessment = function (deviationNo) {
        return $http.get('/Deviation/InitialAssessment/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetFunctionalApproval = function (deviationNo) {
        return $http.get('/Deviation/CapaFunctionalApproval/GetFunctionalDetails?deviationNo=' + deviationNo)
    }
    this.GetDeviationDetails = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo)
    }
    this.getAttachment = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?deviationNo=' + deviationNo)
    }
});