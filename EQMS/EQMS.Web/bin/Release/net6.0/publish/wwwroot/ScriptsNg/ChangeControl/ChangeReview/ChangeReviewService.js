ngApp.service("Service", function ($http) {
    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }
    this.getCCRaiseList = function () {
        return $http.get('/ChangeControl/ChangeReview/GetCCRaiseList');
    }
    this.GetCCRaiseNo = function (raiseCCNo) {
        return $http.get('/ChangeControl/RaiseCC/GetRaiseCC?raiseCCNo=' + raiseCCNo);
    }
    this.LoadDataUser = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }

    this.addOrUpdate = function (model) {
        return $http.post('/ChangeControl/ChangeReview/AddOrUpdate', model)
    }

    this.getCCReviews = function (data) {
        return $http.post('/ChangeControl/ChangeReview/ReviewList', data);
    }

    this.GetReview = function (raiseCCNo) {
        return $http.get('/ChangeControl/ChangeReview/GetCCReview?ccRaiseNo='+raiseCCNo);
    }
    this.GetAccessor = function (ccRaiseNo) {
        return $http.get('/ChangeControl/ChangeReview/GetAccessor?ccRaiseNo=' + ccRaiseNo);
    }
    this.GetAttachment = function (raiseNo) {
        return $http.get('/ChangeControl/RaiseCC/GetAttachment?raiseNo=' + raiseNo);
    }
})