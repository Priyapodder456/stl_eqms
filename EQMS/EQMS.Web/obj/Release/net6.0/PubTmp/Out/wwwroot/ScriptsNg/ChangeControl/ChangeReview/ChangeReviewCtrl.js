ngApp.controller('ngGridCtrl', ['$scope', 'Service', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, Service, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'

    $scope.model = {
        CC_RAISE_ID: 0,
        REVIEW_ID: 0,
        REVIEW_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        RAISED_BY: '',
        REVIEW_COMMENT: '',
        REVIEW_STATUS: ''
    };
    $scope.SaveBtnText = "Save";

    $scope.RaiseCC = [];
    $scope.CCRaise = {};
    $scope.Users = [];
    $scope.Accessors = [];
    $scope.filterData = {}

    $scope.getCCRaiseList = function () {
        Service.getCCRaiseList().then(response => {
            $scope.RaiseCC = response.data;
        })
    }
    $scope.UserData = function () {
        Service.LoadDataUser(11).then(response => {
            $scope.Users = response.data;
        })

        Service.LoadDataUser(10).then(response => {
            $scope.Accessors = response.data;
        })
    }
    $scope.UserData();

    $scope.onRaiseChange = function () {
        var ccRaise = $scope.RaiseCC.find(e => e.CC_RAISE_NO == $scope.model.CC_RAISE_NO)
        $scope.model.CC_RAISE_DATE = ccRaise.CC_RAISE_DATE;

        Service.GetCCRaiseNo($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise = { ...$scope.CCRaise, ...response.data[0] };
        });
        Service.GetReview($scope.model.CC_RAISE_NO).then(response => {
            $scope.model = { ...$scope.model, ...response.data[0] }
            delete $scope.model.REVIEW_DATE
        });

        Service.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise.CC_ATTACHMENTs = response.data;
        })
    }

    $scope.LoadData = function () {
        Service.GetEmployeename().then(response => {
            $scope.model.RAISED_BY = response.data;
        })
    }
    $scope.LoadData();
    $scope.getCCRaiseList();
    $scope.ChangeNumbers = []
    $scope.Statuses = ['Approved', 'Further Information Required', 'Reject-Cancelled'];

    $scope.gridOptions = (gridregistrationservice.GridRegistration("Review of Proposed Change"));
    $scope.gridOptions.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptions.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'IMPACT_ASSESSOR_ID',
            field: 'IMPACT_ASSESSOR_ID',
            enableColumnMenus: false,
            displayName: 'NAME',
            enableFiltering: false,
            cellTemplate:
                `<select name="IMPACT_ASSESSOR_ID" class="pl-sm form-control select2-single" style="width: 100%" ng-change="grid.appScope.onChangeGridUser(row.entity)"
                    ng-model="row.entity.IMPACT_ASSESSOR_ID" required
                    ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.Accessors">
                </select>`
        },
        {
            name: 'DESIGNATION', field: 'DESIGNATION', displayName: 'Designation', enableFiltering: false, enableColumnMenu: false
        },
        {
            name: 'EMAIL',
            field: 'EMAIL',
            displayName: 'Email',
            visible: true,
            enableFiltering: false,
        },
        {
            name: 'ACTION',
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewRow()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeRow(row.entity, grid.appScope.invoiceGridList.data)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]

    $scope.gridOptions.data = [];
    $scope.rowNumberGenerate = function () {
        for (let i = 0; i < $scope.gridOptions.data.length; i++) {
            $scope.gridOptions.data[i].ROW_NO = i + 1;
            $scope.onChangeGridUser($scope.gridOptions.data[i]);
        }
    }
    $scope.addNewRow = function () {
        $scope.gridOptions.data.push({

        });

        setTimeout(() => {
            $('select.select2-single').select2()
        }, 100)

        $scope.rowNumberGenerate();
    }
    $scope.removeRow = function (rowEntity) {
        var index = $scope.gridOptions.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.gridOptions.data.splice(index, 1);
        }
        $scope.rowNumberGenerate();
    };

    $scope.OnChangeReview = function () {
        if ($scope.gridOptions.data.length == 0) {
            $scope.gridOptions.data = [{ ROW_NO: 1 }]
        }
        setTimeout(() => {
            $('select.select2-single').select2()
        }, 100)
    }

    $scope.onChangeGridUser = function (rowEntity) {
        let user = $scope.Accessors.find(e => e.USER_ID === rowEntity.IMPACT_ASSESSOR_ID);
        rowEntity.DESIGNATION = user?.DESIGNATION;
        rowEntity.EMAIL = user?.EMAIL;
    }


    $scope.SaveData = function () {
        $scope.showLoader = true;

        if (permissionProvider.IsNullorEmpty($scope.model.CC_RAISE_NO)) {
            notificationservice.Notification("Select CC Record No", false, "");
            $scope.showLoader = false;
            return;
        }

        if (permissionProvider.IsNullorEmpty($scope.model.REVIEW_COMMENT)) {
            notificationservice.Notification("Review Comment is required!", false, "");
            $scope.showLoader = false;
            return
        }
        if (permissionProvider.IsNullorEmpty($scope.model.REVIEW_STATUS)) {
            notificationservice.Notification("Approval is required!", false, "");
            $scope.showLoader = false;
            return
        }
        if ($scope.model.REVIEW_STATUS == "Approved") {
            if (permissionProvider.IsNullorEmpty($scope.model.COORDINATOR_ID)) {
                notificationservice.Notification("Coordinator is required!", false, "");
                $scope.showLoader = false;
                return
            }
            if (permissionProvider.IsNullorEmpty($scope.gridOptions.data[0]?.IMPACT_ASSESSOR_ID)) {
                notificationservice.Notification("Impact accessor is required!", false, "");
                $scope.showLoader = false;
                return
            }
        }

        $scope.model.START_DATE = $scope.convertToDate($scope.model.START_DATE_VW);
        $scope.model.END_DATE = $scope.convertToDate($scope.model.END_DATE_VW);

        $scope.model.CC_REVIEW_IMPACT_ASSESSORs = [];
        $scope.model.CC_REVIEW_IMPACT_ASSESSORs = $scope.gridOptions.data.map(e => ({
            IMPACT_ASSESSOR_ID: e.IMPACT_ASSESSOR_ID,
            ID: e.ID ?? 0
        }));

        Service.addOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.showLoader = false;
                $scope.model.REVIEW_ID = response.data.Data.REVIEW_ID;

                if (response.data.Data.IS_SUBMIT == "Y") {
                    $scope.disableSubmitBtn = true;
                    //$scope.SendNotification();
                }

                $scope.SaveBtnText = "Update";
            }
            $scope.showLoader = false;
        })
    }


    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Change Controll List");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'CC_RAISE_NO', displayName: 'Raise CC No', width: '10%' },
        { name: 'CC_RAISE_DATE', displayName: 'Raise Date', width: '10%', enableColumnMenu: false },
        { name: 'PRODUCT', displayName: 'Product', width: '20%' },
        { name: 'CC_TITLE', displayName: 'Title', width: '15%' },
        { name: 'NATURE_OF_CHANGE', displayName: 'Change Nature', width: '10%' },
        { name: 'REVIEW_DATE', displayName: 'Review Date', width: '10%' },
        { name: 'REVIEW_STATUS', displayName: 'Review Status', width: '10%' },
        { name: 'SUBMIT_STATUS', displayName: 'Submit Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view details. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>"

    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        let objectExists = $scope.RaiseCC.some(obj => obj.CC_RAISE_NO == entity.CC_RAISE_NO);
        if (!objectExists) {
            $scope.RaiseCC.push({ CC_RAISE_NO: entity.CC_RAISE_NO, CC_TITLE: entity.CC_TITLE });
        }

        $scope.model.REVIEW_ID = entity.REVIEW_ID;
        $scope.model.CC_RAISE_NO = entity.CC_RAISE_NO;
        $scope.model.REVIEW_COMMENT = entity.REVIEW_COMMENT;
        $scope.model.COORDINATOR_ID = entity.COORDINATOR_ID;
        $scope.model.REVIEW_STATUS = entity.REVIEW_STATUS;
        $scope.model.IS_SUBMIT = entity.IS_SUBMIT;
        $scope.model.CC_RAISE_DATE = entity.CC_RAISE_DATE;
        $scope.model.START_DATE_VW = entity.START_DATE_VW;
        $scope.model.END_DATE_VW = entity.END_DATE_VW;

        Service.GetCCRaiseNo($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise = { ...$scope.CCRaise, ...response.data[0] };
        });

        Service.GetAccessor($scope.model.CC_RAISE_NO).then(response => {
            $scope.gridOptions.data = response.data;
            var sl = 0;
            $scope.gridOptions.data.forEach((item, index) => {
                item.ROW_NO = ++sl;
            });
        });
        Service.GetAttachment($scope.model.CC_RAISE_NO).then(response => {
            $scope.CCRaise.CC_ATTACHMENTs = response.data;
        })

        $scope.BackToForm();
        $scope.SaveBtnText = "Update";
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.convertToDate($scope.filterData?.START_DATE_VW),
            DATE_TO: $scope.convertToDate($scope.filterData?.END_DATE_VW)
        }
        Service.getCCReviews(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }

    $scope.Search = function () {
        $scope.gridOptionsList.data = []
        $scope.listBlockShow = true;
        //$scope.LoadData();
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }

    $scope.convertToDate = function (dateString) {
        if (dateString != '' && dateString != null && dateString != null) {
            let dateParts = dateString.split("/");
            let day = parseInt(dateParts[0]);
            let month = parseInt(dateParts[1]);
            let year = parseInt(dateParts[2]);
            return year + "/" + month + "/" + day;
        } else {
            return '';
        }
    }

    $scope.ClearForm = function () {
        window.location.href = "/ChangeControl/ChangeReview/Index";
    }
 
    FilterService.GetComplainNature().then(response => {
        $scope.NatureOfChanges = response.data;
    })
    $scope.Print = function () {
        var href = "/ChangeControl/Report/GenerateReport?REPORT_ID=11"
            + "&RAISE_NO=" + $scope.model.CC_RAISE_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    var url_string = window.location.href;
    var url = new URL(url_string);
    var status = url.searchParams.get("submit_status");
    if (status != undefined) {
        $scope.listBlockShow = true;
        $scope.filterData.SUBMIT_STATUS = status == "draft" ? "N" : "Y";
        $scope.Filter();
    }
}]);
