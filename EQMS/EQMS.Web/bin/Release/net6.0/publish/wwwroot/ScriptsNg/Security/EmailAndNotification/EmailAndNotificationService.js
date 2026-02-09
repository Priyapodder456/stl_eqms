ngApp.service("HttpService", function ($http, Upload) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }    
    this.GetReviewData = function (mstId) {
        return $http.get('/Security/EmailAndNotification/GetReviewData?mstId=' + mstId)
    }
    this.GetAllUser = function () {
        return $http.get('/Security/EmailAndNotification/GetAllUser' );
    }
    this.AddOrUpdate = function (model) {
        var fd = new FormData();               

        model.EMAIL_GROUP_DTLs?.forEach((e, index) => {
            fd.append(`EMAIL_GROUP_DTLs[${index}].USER_ID`, e.USER_ID)
            fd.append(`EMAIL_GROUP_DTLs[${index}].DTL_ID`, e.DTL_ID)
            fd.append(`EMAIL_GROUP_DTLs[${index}].MST_ID`, e.MST_ID)
            fd.append(`EMAIL_GROUP_DTLs[${index}].EMAIL`, e.EMAIL)
        })

        delete model.EMAIL_GROUP_DTLs
        for (var key in model) {
            if (model[key] != undefined && model[key] != null) {
                fd.append(`${key}`, model[key]);
            }
        }       

        return $http.post('/Security/EmailAndNotification/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }
    this.GetFilteredReview = function (model) {
        return $http.post('/Security/EmailAndNotification/GetFilteredReview', model);
    }
});