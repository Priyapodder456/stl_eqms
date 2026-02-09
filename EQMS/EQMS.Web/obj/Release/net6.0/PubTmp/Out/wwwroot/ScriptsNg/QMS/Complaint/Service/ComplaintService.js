ngApp.service("ComplaintService", function ($http) {

    this.GetEmployeename = function () {
        return $http.get('/Security/User/GetEmployeename');
    }

    this.GetProducts = function () {
        return $http.get('/QMS/Master/GetProducts');
    }
    this.GetGroupMail = function () {
        return $http.get('/QMS/Complaint/GetGroupMail');
    }

    this.GetEmployee = function (typeId) {
        return $http.get('/Security/User/GetUserByType?typeId=' + typeId);
    }

    this.GetComplainNature = function () {
        return $http.get('/QMS/MASTER/GetComplainNature');
    }

    this.GetManufacturingSites = function () {
        return $http.get('/QMS/MASTER/GetManufacturingSites');
    }

    this.AddOrUpdate = function (files, model) {
        var fd = new FormData();
        console.log('GROUP_ID being sent:', model.GROUP_ID);
        for (var i = 0; i < files.length; i++) {
            fd.append("files", files[i])
            //data.append(files[i].name, files[i]);
        }
        fd.append("COMPLAINT_NO", model.COMPLAINT_NO);
        fd.append("COMPLAINT_RECEIVE_DATE", model.COMPLAINT_RECEIVE_DATE)
        fd.append("SEND_TO", model.SEND_TO)
        fd.append("SEND_CC", model.SEND_CC??"")
        fd.append("GROUP_ID", model.GROUP_ID ??"")
        fd.append("COMPLAINT_DETAILS", model.COMPLAINT_DETAILS??"")
        fd.append("PRODUCT_CODE", model.PRODUCT_CODE??"")
        fd.append("TITLE_OF_COMPLAINT", model.TITLE_OF_COMPLAINT)
        fd.append("NATURE_OF_COMPLAINT_CODE", model.NATURE_OF_COMPLAINT_CODE??"")
        fd.append("MANUFACTURING_SITE_CODE", model.MANUFACTURING_SITE_CODE??"")
        fd.append("BATCH_NO", model.BATCH_NO)
        fd.append("COMPLAINT_RECEIVE_FROM", model.COMPLAINT_RECEIVE_FROM??"")
        fd.append("IS_SUBMIT", model.IS_SUBMIT??'N')
        fd.append("IS_CANCELED", model.IS_CANCELED ??'N')

        return $http.post('/QMS/Complaint/AddOrUpdate', fd, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        });
    }

    this.GetComplaints = function (model) {
        return $http.post('/QMS/Complaint/GetComplaints', model);
    }

    this.DeleteAttachment = function (model) {
        return $http.post('/QMS/Complaint/DeleteAttachment', model);
    }

    this.getAttachment = function (complaintNo) {
        return $http.get('/QMS/Complaint/GetAttachment?complaintNo=' + complaintNo)
    }

    this.GetComplaintCC = function (complaintNo) {
        return $http.get('/QMS/Complaint/GetCC?complaintNo=' + complaintNo)
    }
})