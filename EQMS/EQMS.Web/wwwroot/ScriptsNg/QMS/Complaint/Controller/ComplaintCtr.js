ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'ComplaintService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, ComplaintService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'

    $scope.showloader = false;
    $scope.model = {
        COMPLAINT_NO: '', COMPLAINT_RECEIVE_FROM: '', COMPLAINT_DETAILS: '',
        BATCH_NO: '', NATURE_OF_COMPLAINT_CODE: '', SEND_CC: '', MANUFACTURING_SITE_CODE: '', IS_CANCELED: 'N'
    }
    $scope.model.COMPLAINT_RECEIVE_DATE_VW = $filter("date")(Date.now(), 'dd/MM/yyyy')
    $scope.model.COMPLAINT_DATE_VW = $filter("date")(Date.now(), 'dd/MM/yyyy')
    $scope.products = [];
    $scope.ToEmployees = [];
    $scope.CcEmployees = [];
    $scope.ComplainNatures = [];
    $scope.disableSubmitBtn = false;
    $scope.listBlockShow = false;
    $scope.ManufacturingSites = [];
    $scope.model.CC_VW = [];
    $scope.SaveBtnText = "Save";
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.allProducts = [];
    $scope.ComplainNatures = [];

    FilterService.GetBrands().then(response => {
        $scope.brands = response.data;
    })

    FilterService.GetComplainNature().then(response => {
        $scope.ComplainNatures = response.data;
    })

    $scope.OnBrandChange = function () {
        FilterService.GetProductsByBrands($scope.filterData.BRAND_ID).then(response => {
            $scope.products = response.data;
        })
    }

    $scope.LoadData = function () {
        ComplaintService.GetEmployeename().then(response => {
            $scope.model.RAISED_BY = response.data;
        })

        ComplaintService.GetProducts().then(response => {
            $scope.allProducts = response.data;
        })

        ComplaintService.GetEmployee(1).then(response => {
            $scope.ToEmployees = response.data;
        })


        ComplaintService.GetGroupMail().then(response => {
            $scope.CcEmployees = response.data;
        })

        ComplaintService.GetComplainNature().then(response => {
            $scope.ComplainNatures = response.data;
        })

        ComplaintService.GetManufacturingSites().then(response => {
            $scope.ManufacturingSites = response.data;
        })
    }
    $scope.LoadData();

    $scope.OnProductChange = function () {
        $scope.model.PACK_SIZE = $scope.allProducts.find(e => e.PRODUCT_CODE == $scope.model.PRODUCT_CODE)?.PACK_SIZE;
    }
    
    $scope.OnCopyChange = function () {
        $scope.model.GROUP_ID = $scope.model.CC_VW
            .map(name => $scope.CcEmployees.find(x => x.NAME === name)?.MST_ID)
            .filter(id => id)
            .join(',');
    $scope.model.SEND_CC = $scope.model.CC_VW
        .map(name => $scope.CcEmployees.find(x => x.NAME === name)?.USER_ID)
        .filter(id => id) 
            .join(',');

        console.log($scope.model.CC_VW, typeof ($scope.model.CC_VW))
    };


    $scope.ClearForm = function () {
        window.location.href = "/QMS/Complaint/Index";
    }

    $scope.SaveData = function () {
        $scope.showLoader = true;
        if ($scope.model.TITLE_OF_COMPLAINT == null || $scope.model.TITLE_OF_COMPLAINT == "") {
            notificationservice.Notification("Title of Complaint Can't be empty!", false);
            $scope.model.IS_SUBMIT = 'N'
            $scope.showLoader = false;
            return
        }

        if ($scope.IS_SUBMIT == 'Y') {
            if ($scope.model.SEND_TO == undefined || $scope.model.SEND_TO == null || $scope.model.SEND_TO == "") {
                notificationservice.Notification("Select 'To' where you want to send the complaint!", false);
                $scope.model.IS_SUBMIT = 'N'
                $scope.showLoader = false;
                return
            }
        }

        $scope.model.COMPLAINT_RECEIVE_DATE = $scope.ConvertDate($scope.model.COMPLAINT_RECEIVE_DATE_VW);
        $scope.model.COMPLAINT_DATE = $scope.ConvertDate($scope.model.COMPLAINT_DATE_VW);

        var files = document.getElementById("FILES")?.files;
        //$scope.disableSubmitBtn = true;

        ComplaintService.AddOrUpdate(files, $scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model.COMPLAINT_NO = response.data.Data.COMPLAINT_NO;
                if ($scope.SaveBtnText == "Update") {
                    $scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs = [...$scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs,
                    ...response.data.Data.CUSTOMER_COMPLAINT_ATTACHMENTs]
                }
                else {
                    $scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs = response.data.Data.CUSTOMER_COMPLAINT_ATTACHMENTs
                }
                if (response.data.Data.IS_SUBMIT == "Y" || $scope.model.IS_CANCELED == 'Y') {
                    $scope.disableSubmitBtn = true;
                    $scope.SendNotification();
                }
                //$scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs?.forEach(e => e.ATTACHMENT_LINK = "\\" + e.ATTACHMENT_LINK)
                document.getElementById('FILES').value = ''
                $scope.SaveBtnText = "Update";
            }
            $scope.showLoader = false;
            //else {
            //    $scope.disableSubmitBtn = false;
            //}
        })
    }

    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }

    $scope.Cancel = function () {
        if (confirm("Are you sure?")) {
            $scope.model.IS_CANCELED = 'Y'
            $scope.SaveData();
        }
    }

    $scope.Print = function () {
        var href = "/qms/Report/GenerateReport?REPORT_ID=1"
            + "&COMPLAINT_NO=" + $scope.model.COMPLAINT_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    var connection = new signalR.HubConnectionBuilder().withUrl("/notificationhub").build();
    connection.start();

    $scope.SendNotification = function () {
        var users = [];
        $scope.model.SEND_CC?.split(',').forEach(e => {
            var id = $scope.Employees?.find(emp => emp.EMPLOYEE_ID == e);
            if (id != null)
                users.push(id.USER_ID);
        })
        connection.invoke("SendMessage", users, "New Complain has been rasie. Check out the notification for detail!!!!").catch(function (err) {
            return console.error(err.toString());
        });
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        $scope.ViewData();
    }

    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Complaint Data");

    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'COMPLAINT_NO', displayName: 'Complaint No', width: '12%' },
        { name: 'COMPLAINT_DATE', displayName: 'Date', width: '10%' },
        { name: 'PRODUCT_NAME', displayName: 'Product name', width: '20%' },
        { name: 'TITLE_OF_COMPLAINT', displayName: 'Title', width: '20%' },
        { name: 'NATURE_OF_COMPLAINT_NAME', displayName: 'Complaint Nature', width: '10%' },
        { name: 'COMPLAINT_RECEIVE_FROM', displayName: 'Complaint Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.GetDetails = function (model) {
        $scope.model.CC_VW = [];
        $scope.model = { ...$scope.model, ...model };
        $scope.model.SEND_TO = $scope.model.SEND_TO?.toString()??"";
        $scope.model.SEND_CC = '';
        $scope.model.PACK_SIZE = $scope.allProducts.find(e => e.PRODUCT_CODE == $scope.model.PRODUCT_CODE)?.PACK_SIZE;

        ComplaintService.GetComplaintCC($scope.model.COMPLAINT_NO).then(response => {
            $scope.model.CC_VW = response.data.map(item => item.Name);
        })

        if (model.IS_SUBMIT == "Y" || model.IS_CANCEL == "Y") {
            $scope.disableSubmitBtn = true;
        }
        else {
            $scope.disableSubmitBtn = false;
        }
        ComplaintService.getAttachment($scope.model.COMPLAINT_NO).then(response => {
            $scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs = response.data.filter(e => e.ATTACHMENT_FROM == "Raise")
        })

        setTimeout(() => {
            $('#PRODUCT_CODE').trigger('change');
        }, 500)

        setTimeout(() => {
            $('#CC_VW').trigger('change');
        }, 500)

        setTimeout(() => {
            $('#SEND_TO').trigger('change');
        }, 500)

        $scope.SaveBtnText = "Update";

        $scope.listBlockShow = false;
    }

    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Are you sure?")) {
            var item = $scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs.find(e => e.ATTACHMENT_ID == id);
            ComplaintService.DeleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    var index = $scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.model.CUSTOMER_COMPLAINT_ATTACHMENTs.splice(index, 1);
                }
            })
        }
    }

    $scope.ViewData = function () {
        ComplaintService.GetComplaints({}).then(response => {
            $scope.processData(response.data)
        })
    }

    $scope.processData = function (data) {
        $scope.gridOptionsList.data = data;
        var sl = 0;
        $scope.gridOptionsList.data.forEach(e => {
            e.ROW_NO = ++sl;
            e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
            e.COMPLAINT_NATURE = e.NATURE_OF_COMPLAINT_CODENavigation?.NATURE_OF_COMPLAINT_NAME;
            e.STATUS = e.IS_CANCELED == 'Y' ? "Canceled" : e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            //e.PRODUCT_NAME = $scope.products.find(p => p.PRODUCT_CODE == e.PRODUCT_CODE).PRODUCT_NAME;
        })
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        ComplaintService.GetComplaints(data).then(response => {
            $scope.processData(response.data)
        })
    }

    $scope.ConvertDate = function (date) {
        var dt = date?.split('/');
        if (dt != null && dt.length > 0) {
            return dt[2] + "/" + dt[1] + "/" + dt[0];
        }
        else
            return null;
    }


    var url_string = window.location.href;
    var url = new URL(url_string);
    var status = url.searchParams.get("submit_status");
    if (status != undefined) {
        $scope.listBlockShow = true;
        $scope.filterData.SUBMIT_STATUS = status == "draft"? "N": "Y";
        $scope.Filter();
    }
}])