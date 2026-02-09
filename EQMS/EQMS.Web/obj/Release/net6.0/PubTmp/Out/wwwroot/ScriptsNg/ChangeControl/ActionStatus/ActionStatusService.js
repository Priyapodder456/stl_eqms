ngApp.service("Service", function ($http) {

    this.GetActions = function (model) {
        return $http.post('/ChangeControl/ActionStatus/GetActions', model)
    }

})