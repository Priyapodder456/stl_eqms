ngApp.service("FilterService", function ($http) {

    //this.GetBrands = function () {
    //    return $http.get('/QMS/Master/GetBrands');
    //}

    //this.GetProductsByBrands = function (id) {
    //    return $http.get('/QMS/Master/GetProductsByBrandId?id=' + id);
    //}

    this.GetComplainNature = function () {
        return $http.get('/ChangeControl/RaiseCC/GetNatureOfChange');
    }
})