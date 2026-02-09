ngApp.service("HttpService", function ($http, Upload) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetDeviationList = function () {
        return $http.get('/Deviation/CapaExecution/GetDeviationList');
    }
    this.GetAttachment = function (raiseDVNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?raiseDVNo=' + raiseDVNo);
    }
    this.GetReviewData = function (deviationNo) {
        return $http.get('/Deviation/CapaExecution/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetUserByType = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }
    this.GetFunctionalApprover = function (id) {
        return $http.get('/Deviation/CapaExecution/GetFunctionalApprover?id=' + id)
    }
    this.getAttachment = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?deviationNo=' + deviationNo)
    }
    this.GetQualityApprover = function (id) {
        return $http.get('/Deviation/CapaExecution/GetQualityApprover?id=' + id)
    }
    this.GetCapa = function (DEVIATION_NO) {
        return $http.get('/Deviation/CapaExecution/GetCapa?DEVIATION_NO=' + DEVIATION_NO);
    }
    this.AddOrUpdate = function (model, files) {
        var fd = new FormData();

        // Append combined grid data
        fd.append("gridData", JSON.stringify(model.GRID_DATA));

        // Append files
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i]);
        }

        // Append other model data
        for (var key in model) {
            if (key !== 'GRID_DATA') {
                fd.append(`${key}`, model[key]);
            }
        }

        return $http.post('/Deviation/CapaExecution/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    };
    
    this.GetFilteredReview = function (model) {
        return $http.post('/Deviation/CapaExecution/GetFilteredReview', model);
    }
    this.GetCapaDetails = function (id) {
        return $http.get('/Deviation/InvestigationCapa/GetCapa?id=' + id);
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
        return $http.get('/Deviation/InvestigationCapa/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetQualityApproval = function (deviationNo) {
        return $http.get('/Deviation/CapaQualityApproval/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetDeviationDetails = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo)
    }
});