ngApp.service("RaiseCCService", ['$http', function ($http) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.GetNatureOfChange = function () {
        return $http.get('/ChangeControl/RaiseCC/GetNatureOfChange');
    }

    this.GetProducts = function () {
        return $http.get('/QMS/Master/GetProducts');
    }

    this.GetManufacturingSites = function () {
        return $http.get('/QMS/MASTER/GetManufacturingSites');
    }

    this.GetTypeOfChangeList = function () {
        return $http.get('/ChangeControl/RaiseCC/TypeOfChangeList');
    }
    this.LoadDataUser = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }
    this.GetLocationOfChangeList = function () {
        return $http.get('/ChangeControl/RaiseCC/LocationOfChangeList');
    }
    this.AddOrUpdate = function (model, files) {
        var fd = new FormData();
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
        }

        fd.append("CC_RAISE_ID", model.CC_RAISE_ID);
        fd.append("CC_RAISE_NO", model.CC_RAISE_NO);
        fd.append("CC_TITLE", model.CC_TITLE);
        fd.append("MANUFACTURING_SITE", model.MANUFACTURING_SITE ?? "");
        fd.append("LOCATION_OF_CHANGE", model.LOCATION_OF_CHANGE ?? "");
        fd.append("PRODUCT", model.PRODUCT ?? "");
        fd.append("TYPE_OF_CHANGE", model.TYPE_OF_CHANGE ?? "");
        fd.append("NATURE_OF_CHANGE", model.NATURE_OF_CHANGE ?? "");
        fd.append("DESCRIPTION_OF_THE_CHANGE", model.DESCRIPTION_OF_THE_CHANGE ?? "");
        fd.append("JUSTIFICATION_OF_CHANGS", model.JUSTIFICATION_OF_CHANGS ?? "");
        fd.append("MILESTONE", model.MILESTONE ?? "");
        fd.append("REVIEWER_ID", model.REVIEWER_ID);
        fd.append("IS_SUBMIT", model.IS_SUBMIT??'N');


        return $http.post('/ChangeControl/RaiseCC/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }

    this.GetCCRaises = function (model) {
        return $http.post('/ChangeControl/RaiseCC/GetCCRaises', model);
    }

    this.GetAttachment = function (raiseNo) {
        return $http.get('/ChangeControl/RaiseCC/GetAttachment?raiseNo=' + raiseNo);
    }

    this.DeleteAttachment = function (model) {
        return $http.post('/ChangeControl/RaiseCC/DeleteAttachment', model);
    }
}]);