ngApp.service("UserServices", function ($http) {

    this.LoadData = function () {
        return $http.get('../User/LoadData');
    }

    this.GetUserType = function () {
        return $http.get('../UserType/LoadData');
    }

    this.AddOrUpdate = function (model) {
        var dataType = 'application/json; charset=utf-8';
        return $http({
            type: 'POST',
            method: 'POST',
            url: "../User/AddOrUpdate",
            dataType: 'json',
            contentType: dataType,
            data: {
                USER_ID: parseInt(model.USER_ID),
                USER_NAME: model.USER_NAME,
                USER_TYPE_ID: model.USER_TYPE_ID,
                EMAIL: model.EMAIL,
                USER_PASSWORD: model.USER_PASSWORD,
                EMPLOYEE_ID: parseInt(model.EMPLOYEE_ID),
                UNIT_ID: parseInt(model.UNIT_ID),
                COMPANY_ID: parseInt(model.COMPANY_ID),
                DEPOT_ID: parseInt(model.DEPOT_ID),
                STATUS: model.STATUS,
                EMPLOYEE_ID: model.EMPLOYEE_ID,
                EMPLOYEE_NAME: model.EMPLOYEE_NAME,
                DESIGNATION: model.DESIGNATION,
                DEPARTMENT: model.DEPARTMENT
            },
            headers: { 'Content-Type': 'application/json; charset=utf-8' },
        });
    }

    this.GetCompanyList = function () {
        return $http.get('../Company/LoadData');
    }

    this.LoadDefaultPages = function (companyId) {
        return $http.post('../User/LoadDefaultPages', { COMPANY_ID: parseInt(companyId) });
    }

    this.LoadSearchableDefaultPages = function (comp_id, value) {
        return $http.post('../User/GetSearchableDefaultPages', { COMPANY_ID: comp_id, MENU_NAME: value });
    }
    this.AddOrUpdateDefaultPage = function (model) {
        return $http.post('../User/AddOrUpdateDefaultPage', { ID: model.ID, COMPANY_ID: parseInt(model.COMPANY_ID), MENU_ID: model.MENU_ID, USER_ID: model.USER_ID });
    }

    this.GetSearchableUsers = function (comp_id, user_name) {
        return $http.post("../MenuPermission/GetSearchableUsers", { COMPANY_ID: comp_id, USER_NAME: user_name });
    }
    this.GetCompany = function () {
        return $http.get('/security/company/GetCompany');
    }
});