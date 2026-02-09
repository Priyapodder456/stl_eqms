ngApp.service("NotificationConfigServices", function ($http) {
    this.GetNotificationConfigurations = function () {
        return $http.get('/Security/NotificationConfiguration/GetConfigurations')
    }
    this.GetUsers = function () {
        return $http.get('/Security/NotificationConfiguration/GetUsers');
    }
    this.AddOrUpdate = function (data) {
        return $http.post('/Security/NotificationConfiguration/AddOrUpdate', data)
    }
})