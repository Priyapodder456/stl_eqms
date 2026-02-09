ngApp.service("homeService", function ($http) {
    this.GetData = function (siteCode) {
        return $http.get('/Home/GetData?siteCode=' + (siteCode??'All'));
    }

    this.GetSites = function () {
        return $http.get('/QMS/MASTER/GetManufacturingSites');
    }
})