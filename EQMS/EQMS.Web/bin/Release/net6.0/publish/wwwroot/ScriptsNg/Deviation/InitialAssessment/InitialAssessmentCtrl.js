ngApp.controller('ngGridCtrl', ['$scope', 'InitialAssessmentService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, InitialAssessmentService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.deviations = [];
    $scope.model = { ID: 0, DEVIATION_NO: "", ASSESS_BY: '', ASSESS_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), REPEAT_OCCURRENCE: "No", START_DATE_VIEW: $filter("date")(new Date(), 'dd/MM/yyyy'), END_DATE_VIEW: $filter("date")(new Date(), 'dd/MM/yyyy'), FILES: [] }
    $scope.modelDefault = { ID: 0, DEVIATION_NO: "", ASSESS_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), REPEAT_OCCURRENCE: "No", PREVIOUS_DEVIATION_NO: "", CATEGORIZATION: "", FILES: [] }
    $scope.filterData = {}
    $scope.complaint = {};
    $scope.deviation = {};
    $scope.Categorizations = ['Minor', 'Major', 'Critical'];
    $scope.Occurances = ['Yes', 'No'];
    $scope.listBlockShow = false;
    $scope.filterData = {}
    $scope.brands = [];
    $scope.products = [];
    $scope.Investigators = [];
    $scope.originalResponsibleUsers1 = [];
    $scope.SaveBtnText = "Save";
    $scope.filteredDeviationNumbers = [];
    $scope.model.Attachments = [];

    $scope.GetDeviationList = function () {
        InitialAssessmentService.GetDeviationList().then(response => {
            $scope.deviations = response.data;
        })
    }
    
    $scope.GetEmployeename = function () {
        InitialAssessmentService.GetEmployeename().then(response => {
            $scope.model.ASSESS_BY = response.data
        })
    }

    $scope.GetEmployeename();
    $scope.GetDeviationList();
    $scope.fetchDeviationNumbers = function () {
        InitialAssessmentService.GetPrveDeviationNo($scope.model.DEVIATION_NO).then(response => {
            $scope.filteredDeviationNumbers = response.data;
        }, function (error) {
            console.error('Error fetching deviation numbers:', error);
        });
    }

    //Watch for changes to model.REPEAT_OCCURRENCE
    $scope.$watch('model.REPEAT_OCCURRENCE', function (newValue, oldValue) {
        if (newValue === 'Yes') {
            $scope.fetchDeviationNumbers();
        } else {
            $scope.filteredDeviationNumbers = [];
        }
    });
    $scope.GetReviewData = function (deviationNo) {
        InitialAssessmentService.GetReviewData(deviationNo).then(response => {
            if (response.data.length != 0) {
                $scope.model = { ...$scope.model, ...response.data[0] }
                $scope.SaveBtnText = "Update";
            } else {
                $scope.model = {
                    ...$scope.model, ...$scope.modelDefault,
                    DEVIATION_NO: $scope.model.DEVIATION_NO
                };
                $scope.SaveBtnText = "Save";
            }
        }).finally(() => {
            $timeout(function () {
                $('.select2-single').trigger('change');
            });
        });
    }
  
    $scope.GetInvestigationTeam = function (deviationNo) {
        InitialAssessmentService.GetInvestigationTeam(deviationNo).then(response => {
            // Clear the existing grid data
            $scope.gridOptions2.data = [];

            // Check if the response contains data
            if (response.data && response.data.length > 0) {
                $scope.gridOptions2.data = response.data;
            } else {
                // Optionally handle cases where there's no data
                console.warn('No investigation team data found for deviation number:', deviationNo);
            }

            // Generate row numbers (if applicable)
            $scope.rowNumberGenerate2();
        }).finally(() => {
            $timeout(function () {
                $('.select2-single').trigger('change');
            });
        });
    }
    $scope.GetDeviationDetails = function (DEVIATION_NO) {
        InitialAssessmentService.GetDeviationDetails(DEVIATION_NO).then(response => {
            $scope.deviation = response.data[0];
        })
    }
    $scope.OnComplaintChange = function () {
        InitialAssessmentService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        $scope.GetDeviationDetails($scope.model.DEVIATION_NO);
        $scope.model.RAISE_BY_NAME = $scope.deviations.find(x => x.DEVIATION_NO == $scope.model.DEVIATION_NO).RAISE_BY_NAME;
        $scope.model.RAISE_BY = $scope.deviations.find(x => x.DEVIATION_NO == $scope.model.DEVIATION_NO).RAISE_BY;
        $scope.GetReviewData($scope.model.DEVIATION_NO);
        $scope.GetInvestigationTeam($scope.model.DEVIATION_NO);
        $timeout(function () {
            $('.select2-single').trigger('change');
        });
    }

    $scope.UserData = function () {
        InitialAssessmentService.GetUserByType(16).then(response => {
            $scope.Investigators = response.data;
        })
    }
    $scope.UserData();
    $scope.Print = function () {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=2"
            + "&DEVIATION_NO=" + $scope.model.DEVIATION_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }

    $scope.SaveData = function () {
        var valid = true;
        if (permissionProvider.IsNullorEmpty($scope.model.DEVIATION_NO)) valid = false; 
        if (permissionProvider.IsNullorEmpty($scope.model.IMPACT_ASSESSMENT)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.REPEAT_OCCURRENCE)) valid = false;
        if ($scope.model.REPEAT_OCCURRENCE === "Yes" && permissionProvider.IsNullorEmpty($scope.model.PREVIOUS_DEVIATION_NO)) {
            notificationservice.Notification("Please select Previous Deviation No", false, "");
            $scope.showLoader = false;
            return;
        }
        
        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            return;
        }
        $scope.model.START_DATE = $scope.ConvertDate($scope.model.START_DATE_VIEW);
        $scope.model.END_DATE = $scope.ConvertDate($scope.model.END_DATE_VIEW);

        $scope.model.FUNCTIONAL_APPROVERs = [];
        $scope.model.FUNCTIONAL_APPROVERs = [...$scope.gridOptions2.data];

        if ($scope.gridOptions2.data.length == 0) valid = false;
        $scope.gridOptions2.data.forEach((x, i) => {
            if (permissionProvider.IsNullorEmpty(x.INVESTIGATOR_TYPE)) {
                notificationservice.Notification("Please provide Investigator Team info", false);
                valid = false;
                return;
            }
        });


        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            return;
        }

        // Count the number of Leads
        var leadCount = $scope.model.FUNCTIONAL_APPROVERs.filter(e => e.INVESTIGATOR_TYPE == "Lead").length;

        // Validate that there is exactly one Lead
        if (leadCount == 0) {
            notificationservice.Notification("Select a Lead Investigator", false, "");
            $scope.showLoader = false;
            return;
        }

        if (leadCount > 1) {
            notificationservice.Notification("There can only be one Lead Investigator", false, "");
            $scope.showLoader = false;
            return;
        }

        if ($scope.model.FUNCTIONAL_APPROVERs.filter(e => e.INVESTIGATOR_TYPE == "Lead").length == 0) {
            notificationservice.Notification("Select a Lead Investigator", false, "");
            $scope.showLoader = false;
            return;
        }

        $scope.model.DV_INVESTIGATION_TEAMs = $scope.gridOptions2.data.map((item, index) => ({
            ...item,
            ID: item.ID == null ? 0 : item.ID

        }));
        // Function to replace null properties with empty strings
        function replaceNullWithEmptyString(obj) {
            for (let key in obj) {
                if (obj[key] === null) {
                    obj[key] = '';
                } else if (typeof obj[key] === 'object' && !Array.isArray(obj[key])) {
                    replaceNullWithEmptyString(obj[key]);
                }
            }
            return obj;
        }
        // Apply the function to the model before making the service call
        $scope.model = replaceNullWithEmptyString($scope.model);
        InitialAssessmentService.AddOrUpdate($scope.model).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                $scope.model = { ...$scope.model, ...response.data.Data }
                $scope.SaveBtnText = "Update";
            }
        })
    }
    
    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y';
        $scope.SaveData();
    }
    $scope.gridOptions2 = gridregistrationservice.GridRegistration("grid 2");
    $scope.gridOptions2.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptions2.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'USER_ID',
            field: 'USER_ID',
            enableColumnMenus: false,
            displayName: 'Name',
            width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init name="USER_ID" class="pl-sm form-control" 
            ng-change="grid.appScope.onChangeGridUser2(row.entity)"
            ng-model="row.entity.USER_ID" required style="width: 100%"
            ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.getAvailableUsers(row.entity)">
        </select>`
        },
        {
            name: 'INVESTIGATOR_TYPE', displayName: 'Investigator Type', enableFiltering: false, width: '20%',
            cellTemplate:
                `<select select2-single name="INVESTIGATOR_TYPE" class="pl-sm form-control "
             ng-model="row.entity.INVESTIGATOR_TYPE" required style="width: 100%">
                 <option value="Lead">Lead</option>
                 <option value="Member">Member</option>
             </select>`
        },
        { name: 'DESIGNATION', displayName: 'Designation', enableFiltering: false, width: '20%' },
        { name: 'DEPARTMENT', displayName: 'Department', enableFiltering: false, width: '20%' },
        {
            name: 'ACTION',
            headerCellTemplate: '<div class="ui-grid-cell-contents">' +
                '   <button class="plus-button" ng-click="grid.appScope.addNewRow2()">' +
                '       <img src="/img/plus-icon.png" height="15px">' +
                '   </button>' +
                '   <span class="ui-grid-header-cell-label">  Add</span>' +
                '</div>',
            enableFiltering: false,
            enableColumnMenu: false,
            cellTemplate: '<div style="margin:1px;"><button style="margin-bottom: 5px;" ng-click="grid.appScope.removeRow2(row.entity)" type="button" class="btn btn-outline-danger mb-1"><img src="/img/minus-icon.png" height="15px"></button></div>'
        }
    ]
    $scope.gridOptions2.data = [];
    $scope.getAvailableUsers = function (currentRow) {
        // If this is the first time loading users, store the original list
        if ($scope.originalResponsibleUsers1.length === 0) {
            $scope.originalResponsibleUsers1 = angular.copy($scope.Investigators);
        }

        // Get all currently selected users except for the current row
        const selectedUsers = $scope.gridOptions2.data
            .filter(row => row !== currentRow && row.USER_ID)
            .map(row => row.USER_ID);

        // Return only users that aren't selected in other rows
        return $scope.originalResponsibleUsers1.filter(user =>
            !selectedUsers.includes(user.USER_ID));
    };

    // Function to handle user selection change
    $scope.updateAvailableUsers = function (row) {
        // Force refresh of other dropdowns
        $scope.$apply();
    };
    $scope.addNewRow2 = function () {
        $scope.gridOptions2.data.push({
        });
        $scope.rowNumberGenerate2();
    }
    $scope.removeRow2 = function (rowEntity) {
        var index = $scope.gridOptions2.data.indexOf(rowEntity);
        if (index !== -1) {
            $scope.gridOptions2.data.splice(index, 1);
        }
        $scope.rowNumberGenerate2();
    };
    $scope.rowNumberGenerate2 = function () {
        for (let i = 0; i < $scope.gridOptions2.data.length; i++) {
            $scope.gridOptions2.data[i].ROW_NO = i + 1;
            $scope.onChangeGridUser2($scope.gridOptions2.data[i]);
        }
    }
    $scope.onChangeGridUser2 = function (rowEntity) {
        console.log(rowEntity)
        var user = $scope.Investigators.find(obj => obj.USER_ID === rowEntity.USER_ID)
        rowEntity.EMPLOYEE_NAME = user?.USER_NAME;
        rowEntity.USER_ID = user?.USER_ID;
        rowEntity.DESIGNATION = user?.DESIGNATION;
        rowEntity.DEPARTMENT = user?.DEPARTMENT;
        rowEntity.FUNCTIONAL_APPROVER_EMAIL = user?.EMAIL;
        rowEntity.USER_TYPE_ID = user?.USER_TYPE_ID;
    }
    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Deviation Data");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'DEVIATION_NO', displayName: 'Deviation No', width: '12%' },
        { name: 'OCCURRENCE_DATE', displayName: 'Occurrence Date', width: '10%' },
        { name: 'FACTORY', displayName: 'Deviation Area', width: '17%' },
        { name: 'TITLE_OF_DEVIATION', displayName: 'Title', width: '17%' },
        { name: 'CLASSIFICATION', displayName: 'Classification', width: '15%' },
        { name: 'RAISE_BY_NAME', displayName: 'Deviation Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];

    $scope.EditListItem = function (entity) {
        let objectExists = $scope.deviations.some(obj => obj.DEVIATION_NO == entity.DEVIATION_NO);
        if (!objectExists) {
            // Push the object into the array
            $scope.deviations.push({ DEVIATION_NO: entity.DEVIATION_NO, TITLE_OF_DEVIATION: entity.TITLE_OF_DEVIATION });
        }
        $scope.GetReviewData(entity.DEVIATION_NO);
        InitialAssessmentService.GetComplaintDetail(entity.DEVIATION_NO).then(response => {
            $scope.deviation = response.data[0];
        })
        $scope.BackToForm();
        $timeout(function () {
            $scope.model.DEVIATION_NO = entity.DEVIATION_NO;
            $('.select2-single').val(entity.DEVIATION_NO).trigger('change');
            $scope.$apply(); // Manually trigger the digest cycle
        });
        $scope.SaveBtnText = "Update";
    }

    $scope.Search = function () {
        $scope.listBlockShow = true;
        //$scope.LoadData();
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.LoadData = function () {
        InitialAssessmentService.GetEmployeename().then(response => {
            $scope.model.ASSESS_BY_NAME = response.data;
        })
        
    }
    $scope.LoadData();
    $scope.ClearForm = function () {
        window.location.href = "/Deviation/InitialAssessment/Index";
    }

    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        InitialAssessmentService.GetFilteredReview(data).then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.OCCURRENCE_DATE = $filter("date")(e.OCCURRENCE_DATE, 'dd/MM/yyyy');
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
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
        $scope.filterData.SUBMIT_STATUS = status == "draft" ? "N" : "Y";
        $scope.Filter();
    }
}])
