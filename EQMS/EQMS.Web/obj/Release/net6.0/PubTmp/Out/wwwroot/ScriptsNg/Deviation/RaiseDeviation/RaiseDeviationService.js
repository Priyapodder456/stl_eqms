ngApp.service("RaiseDeviationService", ['$http', function ($http) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetDVRaiseNo = function (raiseDVNo) {
        return $http.get('/Deviation/RaiseDeviation/GetRaiseDV?raiseDVNo=' + raiseDVNo);
    }
    this.GetDepartmentVw = function () {
        return $http.get('/Deviation/RaiseDeviation/GetDepartmentVw');
    }
    this.GetReviewData = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo);
    }
    this.GetRaiserDeratment = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetReviewData?deviationNo=' + deviationNo);
    }
    this.GetFactory = function () {
        return $http.get('/Deviation/RaiseDeviation/GetFactory');
    } 
    this.GetMeasurementUnit = function () {
        return $http.get('/Deviation/RaiseDeviation/GetMeasurementUnit');
    }   
    this.GetDeviation = function () {
        return $http.get('/Deviation/RaiseDeviation/GetDeviation');
    }
    this.GetProduct = function () {
        return $http.get('/Deviation/RaiseDeviation/GetProduct');
    }
    this.GetManufacture = function () {
        return $http.get('/Deviation/RaiseDeviation/GetManufacture');
    }
    this.GetAssignedEmployee = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }
    this.GetDeviationAreaList = function () {
        return $http.get('/Deviation/RaiseDeviation/GetDeviationAreaList');
    }
    this.AddOrUpdate = function (model, files) {
        var fd = new FormData();

        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
        }

        for (var key in model) {
            if (model[key] != undefined && model[key] != null) {
                fd.append(`${key}`, model[key]);
            }
        }

        return $http.post('/Deviation/RaiseDeviation/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }

    this.GetDVRaises = function (model) {
        return $http.post('/Deviation/RaiseDeviation/GetDVRaises', model);
    }
    
    this.GetAttachment = function (raiseDVNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?raiseDVNo=' + raiseDVNo);
    }

    this.DeleteAttachment = function (model) {
        return $http.post('/Deviation/RaiseDeviation/DeleteAttachment', model);

    }
    
}]);