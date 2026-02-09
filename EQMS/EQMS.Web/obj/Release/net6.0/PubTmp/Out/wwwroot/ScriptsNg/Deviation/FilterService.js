ngApp.service("FilterService", function ($http) {

    this.GetBrands = function () {
        return $http.get('/QMS/Master/GetBrands');
    }

    this.GetProductsByBrands = function (id) {
        return $http.get('/QMS/Master/GetProductsByBrandId?id=' + id);
    }

    this.GetComplainNature = function () {
        return $http.get('/QMS/MASTER/GetComplainNature');
    }
    this.GetAttachment = function (deviationNo) {
        return $http.get('/Deviation/RaiseDeviation/GetAttachment?complaintNo=' + deviationNo)
    }

    this.DeleteAttachment = function (model) {
        return $http.post('/Deviation/RaiseDeviation/DeleteAttachment', model);
    }
})