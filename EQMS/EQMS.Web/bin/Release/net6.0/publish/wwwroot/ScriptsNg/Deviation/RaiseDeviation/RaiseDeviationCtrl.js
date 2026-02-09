ngApp.controller('ngGridCtrl', ['$scope', '$compile', 'RaiseDeviationService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', function ($scope, $compile,RaiseDeviationService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q) {
    'use strict'

    $scope.SaveBtnText = "Save";
    $scope.Classifications = ['Planned', 'Unplanned'];
    $scope.showLoader = false;
    $scope.listBlockShow = false;
    $scope.Reviewers = [];
    $scope.disableSubmitBtn = false;
    $scope.filterData = {};
    $scope.modelDefult = { ID: 0, ENTRY_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), DEVIATION_NO: "", FILES: [] }; 
    $scope.Areas = {};
    $scope.Products = {};
    $scope.Deviations = {};
    $scope.Factories = {};
    $scope.Departments = {};
    $scope.Manufacturers = {};
    $scope.AssignedEmployees = {};
    $scope.Complaints = []
    $scope.model = {
        ID: 0,
        DEVIATION_NO: '',
        ENTRY_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        ORIGINATED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'),
        RAISE_BY:'',
        FILES: []

    };
    RaiseDeviationService.GetDVRaiseNo($scope.model.DEVIATION_NO).then(response => {
        $scope.DVRaise = { ...$scope.DVRaise, ...response.data[0] };
    });

    RaiseDeviationService.GetDepartmentVw().then(response => {
        if (response.data.length > 0) {
            console.log(response.data[0]);
            $scope.model.DEPARTMENT_VW = response.data[0].DEPARTMENT_VW; 
        }
    });

    $scope.LoadData = function () {
        $scope.showloader = true;
        RaiseDeviationService.GetEmployeename().then(response => {
            $scope.model.RAISE_BY_NAME = response.data;
            $scope.model.ORIGINATED_BY_NAME = response.data;
        })
        RaiseDeviationService.GetAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.Attachments = response.data;
        });
       /* RaiseDeviationService.GetDepartment().then(response => {
            $scope.Departments = response.data;
        }); */       
        RaiseDeviationService.GetProduct().then(response => {
            $scope.Products = response.data;
        });
        RaiseDeviationService.GetDeviation().then(response => {
            $scope.Deviations = response.data;
        });
        RaiseDeviationService.GetFactory().then(response => {
            $scope.Factories = response.data;
        });
        RaiseDeviationService.GetManufacture().then(response => {
            $scope.Manufacturers = response.data;
        });
        RaiseDeviationService.GetAssignedEmployee(15).then(response => {
            $scope.AssignedEmployees = response.data;
        });       
        RaiseDeviationService.GetDeviationAreaList().then(response => {
            $scope.Areas = response.data;
        })
        RaiseDeviationService.GetMeasurementUnit().then(response => {
            $scope.Units = response.data;
        })
    }
    $scope.LoadData();
    $scope.OnCopyChange = function () {
        $scope.model.ASSIGNED_TO = $scope.model.ASSIGNED_TO?.join(',');
    }
    $scope.GetReviewData = function (deviationNo) {
        RaiseDeviationService.GetReviewData(deviationNo).then(response => {
            if (response.data.length != 0) {
                const data = response.data[0];
                $timeout(function () {
                    $('#ASSIGNED_TO').trigger('change');
                });

                if (data.OCCURRENCE_DATE) {
                    data.OCCURRENCE_DATE_VW = $scope.ConvertDate(data.OCCURRENCE_DATE);
                }
                $scope.model = { ...$scope.model, ...response.data[0] }

                $scope.SaveBtnText = "Update";
                if ($scope.model.IS_SUBMIT == 'N')
                    $scope.disableSubmitBtn = false;
                else {
                    $scope.disableSubmitBtn = true;
                }
            }
            else {
                $scope.model = {
                    ...$scope.modelDefult, ...$scope.model,
                    DEVIATION_NO: $scope.model.DEVIATION_NO
                };
                $scope.SaveBtnText = "Save";
            }
            $scope.model.ASSIGNED_TO = $scope.model.ASSIGNED_TO.toString();
        });
    }
    $scope.SaveData = function () {
        var valid = true;
        if (permissionProvider.IsNullorEmpty($scope.model.TITLE_OF_DEVIATION)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.DESCRIPTION)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.OCCURRENCE_DATE_VW)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.FACTORY)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.ASSIGNED_TO)) valid = false;
        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            $scope.model.IS_SUBMIT == 'N'
            return;
        }
        $scope.showLoader = true;
        $scope.model.MFG_DATE = $scope.ConvertDate($scope.model.MFG_DATE_VW);
        $scope.model.EXP_DATE = $scope.ConvertDate($scope.model.EXP_DATE_VW);
        $scope.model.ORIGINATED_DATE = $scope.ConvertDate($scope.model.ORIGINATED_DATE_VW);
        $scope.model.OCCURRENCE_DATE = $scope.ConvertDate($scope.model.OCCURRENCE_DATE_VW);
        var files = document.getElementById("FILES").files;
        $scope.model.FILES = files;
        RaiseDeviationService.AddOrUpdate($scope.model, files).then(response => {
            $scope.showLoader = false;
            $scope.saveButtonShow = false;
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                document.getElementById("FILES").value = '';
                $scope.model = { ...$scope.model, ...response.data.Data }
                $scope.model.ASSIGNED_TO = $scope.model.ASSIGNED_TO.toString();
                // Set the flag for the submit button
                $scope.disableSubmitBtn = $scope.model.IS_SUBMIT === 'Y';
                $scope.Attachments = [...$scope.Attachments, ...response.data.Data.ATTACHMENTs];
                $scope.SaveBtnText = "Update";
            } else {
                console.error("Error: ", response.data.ExceptionMessage);
                if (response.data.InnerException)
                    console.error("Inner Exception: ", response.data.InnerException);
            }
        })
    }

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Raise Deviation");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridOptionApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'DEVIATION_NO', displayName: 'Deviation No', width: '12%' },
        { name: 'OCCURRENCE_DATE', displayName: 'Occurrence Date', width: '10%' },
        { name: 'DEPARTMENT', displayName: 'Department', width: '10%' },
        { name: 'FACTORY', displayName: 'Factory', width: '10%' },
        { name: 'TITLE_OF_DEVIATION', displayName: 'Title', width: '15%' },
        { name: 'CLASSIFICATION', displayName: 'Classification', width: '20%' },
        { name: 'RAISE_BY', displayName: 'Deviation Receive From', width: '15%' },
        { name: 'SUBMIT_STATUS', displayName: 'Status', width: '10%', pinnedRight: true }
        
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];
    
    $scope.EditListItem = function (entity) {
        let objectExists = $scope.Complaints.some(obj => obj.DEVIATION_NO == entity.DEVIATION_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.Complaints.push({ DEVIATION_NO: entity.DEVIATION_NO });
        }
        
        RaiseDeviationService.GetAttachment(entity.DEVIATION_NO).then(response => {
            $scope.Attachments = response.data;
        })
        $scope.GetReviewData(entity.DEVIATION_NO);
        $scope.BackToForm();
        $scope.SaveBtnText = "Update";
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        $scope.gridOptionApi.core.refresh()
    }

    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Delete this attachment? You will not be able to undo this action.")) {
            var item = $scope.Attachments.find(e => e.ATTACHMENT_ID == id);
            RaiseDeviationService.DeleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    var index = $scope.Attachments.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.Attachments.splice(index, 1);
                }
            })
        }
    }
   
    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        RaiseDeviationService.GetDVRaises(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.OCCURRENCE_DATE = $filter("date")(e.OCCURRENCE_DATE, 'dd/MM/yyyy');
                e.SUBMIT_STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }
   
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.ResetForm = function () {
        window.location.href = "/Deviation/RaiseDeviation/Index";
    }

    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y'
        $scope.SaveData();
    }

    $scope.Print = function () {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=1"
            + "&DEVIATION_NO=" + $scope.model.DEVIATION_NO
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