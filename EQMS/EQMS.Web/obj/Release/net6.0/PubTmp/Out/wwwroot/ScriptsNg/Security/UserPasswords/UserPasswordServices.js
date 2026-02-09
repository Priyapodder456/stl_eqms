ngApp.service("UserPasswordServices", function ($http) {
    this.GetUsers = function () {
        return $http.get('/Security/UserPasswords/GetUsers');
    }

    this.GetPassword = function (userId) {
        return $http.post('/Security/UserPasswords/GetPassword?userId=' + userId)
    }

    this.SaveChanges = function (model) {
        return $http.post('/Security/UserPasswords/SaveChanges', model)
    }
})