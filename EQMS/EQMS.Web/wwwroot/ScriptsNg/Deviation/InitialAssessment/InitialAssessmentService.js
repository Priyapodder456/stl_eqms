ngApp.service("InitialAssessmentService", function ($http, Upload) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    
    this.GetDeviationList = function () {
        return $http.get('/Deviation/InitialAssessment/GetDeviationList');
    };

    this.GetReviewData = function (deviationNo) {
        return $http.get('/Deviation/InitialAssessment/GetReviewData?deviationNo=' + deviationNo)
    }
    this.GetInvestigationTeam = function (deviationNo) {
        return $http.get('/Deviation/InitialAssessment/GetInvestigationTeam?deviationNo=' + deviationNo)
    }
    this.GetUserByType = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }
    this.GetPrveDeviationNo = function (deviationNo) {
        return $http.get('/Deviation/InitialAssessment/GetPrveDeviationNo?deviationNo=' + deviationNo)
    }
    this.GetComplaintDetail = function (deviationNo) {
        return $http.get(`/Deviation/RaiseDeviation/GetReviewData?deviationNo=` + deviationNo);
    }
    this.getAttachment = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?deviationNo=' + deviationNo)
    }
    this.AddOrUpdate = function (model) {
        var fd = new FormData();

        model.DV_INVESTIGATION_TEAMs?.forEach((e, index) => {
            fd.append(`DV_INVESTIGATION_TEAMs[${index}].ID`, e.ID)
            fd.append(`DV_INVESTIGATION_TEAMs[${index}].USER_ID`, e.USER_ID)
            fd.append(`DV_INVESTIGATION_TEAMs[${index}].DEVIATION_NO`, e.DEVIATION_NO)
            fd.append(`DV_INVESTIGATION_TEAMs[${index}].INVESTIGATOR_TYPE`, e.INVESTIGATOR_TYPE)
        })

        delete model.DV_INVESTIGATION_TEAMs
        for (var key in model) {
            if (model[key] != undefined && model[key] != null) {
                fd.append(`${key}`, model[key]);
            }
        }

        return $http.post('/Deviation/InitialAssessment/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }
    this.GetFilteredReview = function (model) {
        return $http.post('/Deviation/InitialAssessment/GetFilteredReview', model);
    }
    this.GetDeviationDetails = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo)
    }
});