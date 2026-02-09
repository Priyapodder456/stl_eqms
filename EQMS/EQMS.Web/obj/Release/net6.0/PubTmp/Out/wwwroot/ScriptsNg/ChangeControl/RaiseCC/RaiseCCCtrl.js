ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'RaiseCCService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile, RaiseCCService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'

    $scope.SaveBtnText = "Save";
    $scope.model = {
        CC_RAISE_ID: 0,
        CC_RAISE_NO: '',
        CC_RAISE_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        CC_TITLE: '',
        SITE: '',
        LOCATION_OF_CHANGE: '',
        PRODUCT_CODE: '',
        TYPE_OF_CHANGE: '',
        NATURE_OF_CHANGE: '',
        DESCRIPTION_OF_THE_CHANGE: '',
        JUSTIFICATION_OF_CHANGS: '',
        QUALITY_APPROVER_ID: 0,
        MILESTONE: '',
        REVIEWER_ID: null,
        RISER_ID: null,
        IS_SUBMIT: 'N',
        //RAISED_BY:
        ENTERED_BY: null,
        ENTERED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        ENTERED_TERMINAL: '',
        UPDATED_BY: null,
        UPDATED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        CC_ATTACHMENTs: []
    };

    $scope.ManufacturingSites = [];
    $scope.products = [];
    $scope.NatureOfChanges = [];
    $scope.Reviewers = [];
    $scope.filterData = {}

    $scope.LoadData = function () {
        $scope.showloader = true;
        RaiseCCService.GetEmployeename().then(response => {
            $scope.model.RAISED_BY = response.data;
        })
        RaiseCCService.LoadDataUser(9).then(response => {
            $scope.Reviewers = response.data;
        })
        RaiseCCService.GetProducts().then(response => {
            $scope.products = response.data;
        })
        RaiseCCService.GetManufacturingSites().then(response => {
            $scope.ManufacturingSites = response.data;
        })
        RaiseCCService.GetTypeOfChangeList().then(response => {
            $scope.Types = response.data;
        })
        RaiseCCService.GetLocationOfChangeList().then(response => {
            $scope.Locations = response.data;
        })

        RaiseCCService.GetNatureOfChange().then(response => {
            $scope.NatureOfChanges = response.data;
        })
    }
    $scope.LoadData();


    $scope.SaveData = function () {
        $scope.showLoader = true;

        if (permissionProvider.IsNullorEmpty($scope.model.CC_TITLE)) {
            notificationservice.Notification("Title is required!", false, "");
            $scope.showLoader = false;
            return
        }
        if (permissionProvider.IsNullorEmpty($scope.model.NATURE_OF_CHANGE)) {
            notificationservice.Notification("Nature of changed is required!", false, "");
            $scope.showLoader = false;
            return
        }

        if (permissionProvider.IsNullorEmpty($scope.model.REVIEWER_ID)) {
            notificationservice.Notification("Reviewer is required!", false, "");
            $scope.showLoader = false;
            return
        }


        $scope.model.CC_RAISE_DATE = $scope.ConvertDate($scope.model.CC_RAISE_DATE_VW);
        $scope.model.ENTERED_DATE = $scope.ConvertDate($scope.model.ENTERED_DATE_VW);
        $scope.model.UPDATED_DATE = $scope.ConvertDate($scope.model.UPDATED_DATE_VW);

        var files = document.getElementById("FILES")?.files;
        //$scope.model.ENTERED_BY = $scope.model.RAISED_BY;
        RaiseCCService.AddOrUpdate($scope.model, files).then(response => {
            $scope.showLoader = false;
            $scope.saveButtonShow = false;
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model.CC_RAISE_NO = response.data.Data.CC_RAISE_NO;
                $scope.model.CC_RAISE_ID = response.data.Data.CC_RAISE_ID;

                $scope.model.CC_ATTACHMENTs = [...$scope.model.CC_ATTACHMENTs, ...response.data.Data.CC_ATTACHMENTs];
                $scope.SaveBtnText = "Update";

                if ($scope.model.IS_SUBMIT == 'Y') {
                    $scope.disableSubmitBtn = true;
                }
                document.getElementById('FILES').value = ''
            }
            else {
                $scope.saveButtonShow = true;
            }
        })
    }

    $scope.Search = function () {
        $scope.gridOptionsList.data = []
        $scope.listBlockShow = true;
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Raise Change Control");

    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }

    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'CC_RAISE_NO', displayName: 'Raise CC No', width: '12%' },
        { name: 'CC_RAISE_DATE_VW', displayName: 'Raise Date', width: '10%' },
        { name: 'PRODUCT', displayName: 'Product', width: '25%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '20%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Nature of Change', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '15%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.GetDetails(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.processData = function (data) {
        $scope.gridOptionsList.data = data;
        var sl = 0;
        $scope.gridOptionsList.data.forEach(e => {
            e.ROW_NO = ++sl;
            // e.CC_RAISE_DATE; //= $filter("date")(e.CC_RAISE_DATE_VW, 'dd/MM/yyyy');
            //e.COMPLAINT_NATURE = e.NATURE_OF_COMPLAINT_CODENavigation?.NATURE_OF_COMPLAINT_NAME;
            e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            e.PRODUCT_NAME = $scope.products.find(p => p.PRODUCT_CODE == e.PRODUCT_CODE)?.PRODUCT_NAME;
        })
    }

    $scope.GetDetails = function (model) {
        $scope.model.CC_RAISE_VW = [];
        $scope.model = { ...$scope.model, ...model };

        if (model.IS_SUBMIT == "Y" || model.IS_CANCEL == "Y") {
            $scope.disableSubmitBtn = true;
        }
        else {
            $scope.disableSubmitBtn = false;
        }

        RaiseCCService.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.model.CC_ATTACHMENTs = response.data.filter(e => e.ATTACHMENT_FROM == "Raise")
        })

        setTimeout(() => {
            $('#PRODUCT_CODE').trigger('change');
        }, 500)

        setTimeout(() => {
            $('#REVIEWER_ID').trigger('change');
        }, 500)

        $scope.SaveBtnText = "Update";

        $scope.listBlockShow = false;
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData?.END_DATE_VW),
        }
        RaiseCCService.GetCCRaises(data).then(response => {
            $scope.processData(response.data)
        })
    }

    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Are you sure?")) {
            var item = $scope.model.CC_ATTACHMENTs.find(e => e.ATTACHMENT_ID == id);
            RaiseCCService.DeleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    var index = $scope.model.CC_ATTACHMENTs.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.model.CC_ATTACHMENTs.splice(index, 1);
                }
            })
        }
    }

    $scope.ResetForm = function () {
        window.location.href = "/ChangeControl/RaiseCC/Index";
    }

    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }

    $scope.Print = function () {
        var href = "/ChangeControl/Report/GenerateReport?REPORT_ID=10"
            + "&RAISE_NO=" + $scope.model.CC_RAISE_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    $scope.ConvertDate = function (date) {
        //'dd/mm/yyyy' => 'yyyy/mm/dd';
        var dt = date?.split('/');
        if (dt?.length > 0) {
            return dt[2] + "/" + dt[1] + "/" + dt[0];
        }
    }

    var url_string = window.location.href;
    var url = new URL(url_string);
    var status = url.searchParams.get("submit_status");
    if (status != undefined) {
        $scope.listBlockShow = true;
        $scope.filterData.SUBMIT_STATUS = status == "draft" ? "N" : "Y";
        $scope.Filter();
    }
}])