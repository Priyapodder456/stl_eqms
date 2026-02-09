ngApp.service("UserTypeServices", function($http) {
    this.LoadData = function() {
        return $http.get('../UserType/LoadData');
    }

    this.AddOrUpdate = function(model) {
        var dataType = 'application/json; charset=utf-8';
        return $http({
            type: 'POST',
            method: 'POST',
            url: "../UserType/AddOrUpdate",
            dataType: 'json',
            contentType: dataType,
            data: model,
            headers: { 'Content-Type': 'application/json; charset=utf-8' },
        });
    }

    this.Delete = function (id) {
        return $http.delete('../UserType/Delete?id='+id)
    }
});