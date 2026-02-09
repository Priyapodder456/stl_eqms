ngApp.controller('ngGridCtrl', ['$scope', 'HttpService', 'FilterService', 'permissionProvider', 'gridregistrationservice', 'notificationservice', '$http', '$log', '$filter', '$timeout', '$interval', '$q', 'Upload', function ($scope, HttpService, FilterService, permissionProvider, gridregistrationservice, notificationservice, $http, $log, $filter, $timeout, $interval, $q, Upload) {
    'use strict'
    $scope.deviations = [];
    $scope.model = { ID: 0, DEVIATION_NO: "", UPDATED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), FILES: [] }
    $scope.modelDefault = { ID: 0, DEVIATION_NO: "", FINAL_REVIWER_ID: '', UPDATED_DATE_VW: $filter("date")(new Date(), 'dd/MM/yyyy'), INVESTIGATION_DETAILS:"", FILES: [] }
    $scope.filterData = {};
    $scope.listBlockShow = false;
    $scope.filterData = {};
    $scope.Statuses = ['Closed-Complete', 'Closed-Not done'];
    $scope.brands = [];
    $scope.Attachments = [];
    $scope.products = [];
    $scope.SaveBtnText = "Save";
    $scope.disableSubmitBtn = false;
    $scope.ResponsibleUsers = [];
    $scope.QualityUsers = [];
    $scope.investigation = {};
    $scope.qualityApprovers = [];
    $scope.functionalApprovers = [];
    $scope.deviation = {};
    $scope.GetDeviationList = function () {
        HttpService.GetDeviationList().then(response => {
            $scope.deviations = response.data;})
    }
    $scope.GetEmployeename = function () {
        HttpService.GetEmployeename().then(response => {
            $scope.model.UPDATED_BY = response.data
        })
    }

    $scope.GetEmployeename();
    $scope.GetDeviationList(); 

    $scope.GetInitialAssessment = function (DEVIATION_NO) {
        HttpService.GetInitialAssessment(DEVIATION_NO).then(response => {
            $scope.initialAssessment = response.data[0];
        })
    }
    $scope.GetFunctionalApproval = function (DEVIATION_NO) {
        HttpService.GetFunctionalApproval(DEVIATION_NO).then(response => {
            $scope.functionalApproval = response.data;
        })
    }

    $scope.GetQualityApproval = function (DEVIATION_NO) {

        HttpService.GetQualityApproval(DEVIATION_NO).then(response => {
            $scope.qualityApproval = response.data[0];
        })
    }

    $scope.GetCapa = function (deviationNo) {
        // Clear existing grid data before loading new data
        $scope.coGridOptionsList.data = [];
        $scope.caGridOptionsList.data = [];
        $scope.paGridOptionsList.data = [];

        HttpService.GetCapa(deviationNo).then(response => {
            if (response.data.length != 0) {
                // Check if data is submitted
                $scope.isSubmitted = response.data[0].IS_SUBMIT === 'Y';
                // Set specific fields disabled state
                $scope.disableActionField = true;
                $scope.disableResponsibilityField = true;
                $scope.disableTargetDateField = true;
                // If submitted, all fields should be disabled
                $scope.disableAllFields = $scope.isSubmitted;

                // Function to check if a row has been updated
                const isRowUpdated = (row) => {
                    return row.STATUS || row.REMARKS || row.COMPLETION_DATE;
                };

                // Filter and format each type for display
                let coData = response.data.filter(e => e.TYPE == "CO").map(row => ({
                    ...row,
                    TARGET_DATE_VW: row.TARGET_DATE ? $filter('date')(new Date(row.TARGET_DATE), 'dd/MM/yyyy') : '',
                    TARGET_DATE: row.TARGET_DATE
                }));
                let caData = response.data.filter(e => e.TYPE == "CA").map(row => ({
                    ...row,
                    TARGET_DATE_VW: row.TARGET_DATE ? $filter('date')(new Date(row.TARGET_DATE), 'dd/MM/yyyy') : '',
                    TARGET_DATE: row.TARGET_DATE
                }));
                let paData = response.data.filter(e => e.TYPE == "PA").map(row => ({
                    ...row,
                    TARGET_DATE_VW: row.TARGET_DATE ? $filter('date')(new Date(row.TARGET_DATE), 'dd/MM/yyyy') : '',
                    TARGET_DATE: row.TARGET_DATE
                }));

                // Check if any row in any grid has been updated
                const hasUpdatedRows = [
                    ...coData,
                    ...caData,
                    ...paData
                ].some(isRowUpdated);

                // Update grid data
                $scope.coGridOptionsList.data = coData;
                $scope.caGridOptionsList.data = caData;
                $scope.paGridOptionsList.data = paData;

                $scope.coGridOptionsList.data.forEach((e, index) => {
                    e.ROW_NO = index+1
                })
                $scope.caGridOptionsList.data.forEach((e, index) => {
                    e.ROW_NO = index+1
                })
                $scope.paGridOptionsList.data.forEach((e, index) => {
                    e.ROW_NO = index+1
                })

                //$timeout(function () {
                //    $('.select2-single').trigger('change');
                //});
                $(window).trigger('resize');

                // Set button text based on whether any row has been updated
                $scope.SaveBtnText = hasUpdatedRows ? "Update" : "Save";
            } else {
                // Reset all disabled states for new entry
                $scope.isSubmitted = false;
                $scope.disableActionField = false;
                $scope.disableResponsibilityField = false;
                $scope.disableTargetDateField = false;
                $scope.disableAllFields = false;
                $scope.SaveBtnText = "Save";
            }
        }).finally(() => {
            //$timeout(function () {
            //    $('.select2-single').trigger('change');
            //});
        });
    };

    $scope.$watchCollection('[coGridOptionsList.data, caGridOptionsList.data, paGridOptionsList.data]',
        function (newValue, oldValue) {
            if (newValue !== oldValue) {
                const allGridData = [
                    ...($scope.coGridOptionsList.data || []),
                    ...($scope.caGridOptionsList.data || []),
                    ...($scope.paGridOptionsList.data || [])
                ];

                const hasUpdatedRows = allGridData.some(row =>
                    row.STATUS || row.REMARKS || row.COMPLETION_DATE
                );

                $scope.SaveBtnText = hasUpdatedRows ? "Update" : "Save";
            }
        }, true); 

    $scope.GetReviewData = function (deviationNo) {
        HttpService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        HttpService.GetReviewData(deviationNo).then(response => {
            if (response.data.length != 0) {
                // Set flag to disable fields
                $scope.disableFields = true;

                HttpService.getAttachment($scope.model.DEVIATION_NO).then(response => {
                    $scope.Attachments = response.data;
                });
                $scope.model = {
                    ...$scope.model,
                    ...response.data[0]
                };
                if ($scope.model.IS_SUBMIT == 'N')
                    $scope.disableSubmitBtn = false;
                else {
                    $scope.disableSubmitBtn = true;
                }
               // $scope.SaveBtnText = "Update";
            } else {
                // Enable fields for new entry
                $scope.disableFields = false;

                $scope.model = {
                    ...$scope.modelDefault,
                    DEVIATION_NO: $scope.model.DEVIATION_NO
                };
                //$scope.SaveBtnText = "Save";
            }
        }).finally(() => {
            //$timeout(function () {
            //    $('.select2-single').trigger('change');
            //});
        });
    };    

    $scope.UserData = function () {
        HttpService.GetUserByType(19).then(response => {
            $scope.QualityUsers = response.data;
        })
    }
    $scope.UserData();
    $scope.LoadData = function () {
        HttpService.GetUserByType('All').then(response => {
            $scope.ResponsibleUsers = response.data;
        })
    }
    $scope.LoadData();
    $scope.GetDeviationDetails = function (DEVIATION_NO) {
        HttpService.GetDeviationDetails(DEVIATION_NO).then(response => {
            $scope.deviation = response.data[0];
        })
    }
    $scope.OnComplaintChange = function () {
        HttpService.getAttachment($scope.model.DEVIATION_NO).then(response => {
            $scope.deviation.Attachments = response.data;
        });
        $scope.model.RAISE_BY_NAME = $scope.deviations.find(x => x.DEVIATION_NO == $scope.model.DEVIATION_NO).RAISE_BY_NAME;
        $scope.model.RAISE_BY = $scope.deviations.find(x => x.DEVIATION_NO == $scope.model.DEVIATION_NO).RAISE_BY;
        $scope.GetReviewData($scope.model.DEVIATION_NO);
        $scope.GetCapa($scope.model.DEVIATION_NO); // Remove ID parameter
        $scope.GetInitialAssessment($scope.model.DEVIATION_NO);
        $scope.GetInvestigationData($scope.model.DEVIATION_NO);
        $scope.GetFunctionalApproval($scope.model.DEVIATION_NO);
        $scope.GetQualityApproval($scope.model.DEVIATION_NO);
        $scope.GetDeviationDetails($scope.model.DEVIATION_NO);
    }

    $scope.GetInvestigationData = function (deviationNo) {
        HttpService.GetInvestigation(deviationNo).then(response => {
            $scope.investigation = { ...$scope.investigation, ...response.data[0] };
            $scope.investigation.CA_TARGET_DATE = $filter("date")($scope.investigation.CA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.PA_TARGET_DATE = $filter("date")($scope.investigation.PA_TARGET_DATE, 'dd/MM/yyyy')
            $scope.investigation.CO_TARGET_DATE = $filter("date")($scope.investigation.CO_TARGET_DATE, 'dd/MM/yyyy')
            $scope.GetCapaDetails($scope.investigation.ID);
        })

        HttpService.GetInvestigation($scope.model.DEVIATION_NO).then(response => {
            $scope.Investigators = response.data;
            var sl = 0;
            $scope.Investigators?.forEach(d => d.ROW_NO = ++sl)
        });

        HttpService.GetFunctionalApproverDetails($scope.model.DEVIATION_NO).then(response => {
            $scope.functionalApprovers = response.data;
            $scope.functionalApprovers.forEach((e, index) => e.sl = index + 1);
        })

        HttpService.GetQualityApproverDetails($scope.model.DEVIATION_NO).then(response => {
            $scope.qualityApprovers = response.data;
            $scope.qualityApprovers.forEach((e, index) => e.sl = index + 1);
        })
    }
    $scope.GetCapaDetails = function (investigationID) {
        HttpService.GetCapaDetails(investigationID).then(response => {
            $scope.investigation.correctiveActions = response.data.filter(e => e.TYPE == "CA");
            $scope.investigation.preventiveActions = response.data.filter(e => e.TYPE == "PA");
            $scope.investigation.qualityActions = response.data.filter(e => e.TYPE == "CO");

            $scope.investigation.correctiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.preventiveActions.forEach((e, index) => {
                e.sl = index + 1
            })
            $scope.investigation.qualityActions.forEach((e, index) => {
                e.sl = index + 1
            })
        })
    }


    $scope.Print = function () {
        var href = "/Deviation/Report/GenerateReport?REPORT_ID=6"
            + "&DEVIATION_NO=" + $scope.model.DEVIATION_NO
            + "&REPORT_EXTENSION=" + 'Pdf';
        window.open(href, '_blank');
    }
 
    $scope.SaveData = function () {
        var valid = true;
        if (permissionProvider.IsNullorEmpty($scope.model.DEVIATION_NO)) valid = false;
        if (permissionProvider.IsNullorEmpty($scope.model.FINAL_REVIWER_ID)) valid = false;
        if (!valid) {
            notificationservice.Notification("Fill the form properly!", false, "");
            $scope.model.IS_SUBMIT == 'N';
            return;
        }

        // Format dates in each grid using existing ConvertDate function
        var formatGridData = function (data, planType) {
            return data.map(item => ({
                ...item,
                PLAN_TYPE: planType,
                TARGET_DATE: $scope.ConvertDate(item.TARGET_DATE),
                ACTUAL_DATE: $scope.ConvertDate(item.ACTUAL_DATE)
            }));
        };

        // Apply formatting to each grid
        var coGridData = formatGridData($scope.coGridOptionsList.data, 'CO');
        var caGridData = formatGridData($scope.caGridOptionsList.data, 'CA');
        var paGridData = formatGridData($scope.paGridOptionsList.data, 'PA');

        // Combine all grid data
        var allGridData = [...coGridData, ...caGridData, ...paGridData];

        var files = document.getElementById("FILES").files;
        $scope.model.FILES = files;
        $scope.model.GRID_DATA = allGridData;

        HttpService.AddOrUpdate($scope.model, files).then(response => {
            notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
            if (response.data.Success) {
                document.getElementById("FILES").value = '';

                $scope.model = { ...$scope.model, ...response.data.Data }
                $scope.disableSubmitBtn = $scope.model.IS_SUBMIT === 'Y';
                $scope.Attachments = [...$scope.Attachments, ...response.data.Data.ATTACHMENTs];

                $scope.SaveBtnText = "Update";
            }
        });
    };
    

    $scope.DeleteAttachment = function (id) {
        if (window.confirm("Delete this attachment? You will not be able to undo this action.")) {
            var item = $scope.Attachments.find(e => e.ATTACHMENT_ID == id);
            FilterService.DeleteAttachment(item).then(response => {
                notificationservice.Notification(response.data.Message, response.data.Success, response.data.Message);
                if (response.data.Success) {
                    var index = $scope.Attachments.findIndex(e => e.ATTACHMENT_ID == id);
                    $scope.Attachments.splice(index, 1);
                }
            })
        }
    }

    $scope.Submit = function () {
        $scope.model.IS_SUBMIT = 'Y';
        $scope.SaveData();
    }
    //Correction Starts
    $scope.coGridOptionsList = gridregistrationservice.GridRegistration("grid 1");
    $scope.coGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
   
    // First, modify your grid column definitions to include ng-disabled
    $scope.coGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION',
            displayName: 'Action',
            width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="ACTION" rows="6" 
                ng-style="{ 'height': '100px' }" 
                ng-model="row.entity.ACTION" 
                ng-disabled="grid.appScope.disableActionField || grid.appScope.disableAllFields"
                class="pl-sm form-control">
            </textarea>`
        },
        {
            name: 'RESPONSIBILITY',
            displayName: 'Responsible',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init 
                name="RESPONSIBILITY" 
                style="width: 100%" 
                class="pl-sm form-control" 
                ng-model="row.entity.RESPONSIBILITY" 
                ng-disabled="grid.appScope.disableResponsibilityField || grid.appScope.disableAllFields"
                required
                ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
            </select>`
        },
        {
            name: 'TARGET_DATE',
            displayName: 'Target Date',
            enableFiltering: false,
            cellTemplate: `
        <div>
            <div ng-if="!grid.appScope.disableTargetDateField && !grid.appScope.disableAllFields" class="input-group date">
                <div class="input-group-prepend">
                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                </div>
                <input datepicker type="text" class="form-control" 
                    ng-model="row.entity.TARGET_DATE" 
                    ng-disabled="grid.appScope.disableTargetDateField || grid.appScope.disableAllFields"/>
            </div>
            <div ng-if="grid.appScope.disableTargetDateField || grid.appScope.disableAllFields" class="form-control-plaintext">
                {{row.entity.TARGET_DATE | date:'dd/MM/yyyy'}}
            </div>
        </div>
    `
        },
        {
            name: 'STATUS',
            displayName: 'Status',
            enableFiltering: false,
            cellTemplate: `
        <select name="STATUS" class="pl-sm form-control" 
                ng-change="grid.appScope.onChangeGridUser1(row.entity)" 
                ng-model="row.entity.STATUS" required 
                ng-disabled="grid.appScope.disableAllFields || grid.appScope.isSubmitted" 
                ng-options="item as item for item in grid.appScope.Statuses">
        </select>`
        },
        {
            name: 'REMARKS',
            displayName: 'Remarks',
            width: '20%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="REMARKS" 
                rows="6" 
                ng-style="{ 'height': '100px' }" 
                ng-model="row.entity.REMARKS"
                ng-disabled="grid.appScope.disableAllFields"
                class="pl-sm form-control">
            </textarea>`
        },
        {
            name: 'COMPLETION_DATE',
            displayName: 'Date Completed',
            enableFiltering: false,
            cellTemplate: `
            <div  class="simple-date2">
                <div class="input-group date">
                    <div class="input-group-prepend">
                        <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                    </div>
                    <input datepicker type="text" class="form-control" 
                        ng-model="row.entity.COMPLETION_DATE"
                        ng-disabled="grid.appScope.disableAllFields"
                </div>
            </div>
            <div class="form-control-plaintext">
                {{row.entity.COMPLETION_DATE}}
            </div>`
        }
    ];  

    $scope.coGridOptionsList.data = [];


    //Corrective Action Starts
    $scope.caGridOptionsList = gridregistrationservice.GridRegistration("grid 2");
    $scope.caGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.caGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION',
            displayName: 'Action',
            width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="ACTION" rows="6" 
                ng-style="{ 'height': '100px' }" 
                ng-model="row.entity.ACTION" 
                ng-disabled="grid.appScope.disableActionField || grid.appScope.disableAllFields"
                class="pl-sm form-control">
            </textarea>`
        },
        {
            name: 'RESPONSIBILITY',
            displayName: 'Responsible',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init 
                name="RESPONSIBILITY" 
                style="width: 100%" 
                class="pl-sm form-control" 
                ng-model="row.entity.RESPONSIBILITY" 
                ng-disabled="grid.appScope.disableResponsibilityField || grid.appScope.disableAllFields"
                required
                ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
            </select>`
        },
        {
            name: 'TARGET_DATE',
            displayName: 'Target Date',
            enableFiltering: false,
            cellTemplate: `
        <div>
            <div ng-if="!grid.appScope.disableTargetDateField && !grid.appScope.disableAllFields" class="input-group date">
                <div class="input-group-prepend">
                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                </div>
                <input datepicker type="text" class="form-control" 
                    ng-model="row.entity.TARGET_DATE" 
                    ng-disabled="grid.appScope.disableTargetDateField || grid.appScope.disableAllFields"/>
            </div>
            <div ng-if="grid.appScope.disableTargetDateField || grid.appScope.disableAllFields" class="form-control-plaintext">
                {{row.entity.TARGET_DATE | date:'dd/MM/yyyy'}}
            </div>
        </div>
    `
        },        
        {
            name: 'STATUS',
            displayName: 'Status',
            enableFiltering: false,
            cellTemplate:
                `<select name="STATUS" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser1(row.entity)" 
                ng-model="row.entity.STATUS" required
                ng-disabled="grid.appScope.disableAllFields"
                ng-options="item as item for item in grid.appScope.Statuses">
                </select>`
        },
        {
            name: 'REMARKS',
            displayName: 'Remark',
            width: '20%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="REMARKS" 
                rows="6" 
                ng-style="{ 'height': '100px' }" 
                ng-model="row.entity.REMARKS"
                ng-disabled="grid.appScope.disableAllFields"
                class="pl-sm form-control">
            </textarea>`
        },
        {
            name: 'COMPLETION_DATE',
            displayName: 'Date Completed',
            enableFiltering: false,
            cellTemplate: `
        <div  class="simple-date2">
            <div class="input-group date">
                <div class="input-group-prepend">
                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                </div>
                <input datepicker type="text" class="form-control" 
                    ng-model="row.entity.COMPLETION_DATE"
                    ng-disabled="grid.appScope.disableAllFields"
            </div>
        </div>
        <div class="form-control-plaintext">
            {{row.entity.COMPLETION_DATE}}
        </div>`
        }      
    ];
    $scope.caGridOptionsList.data = [];
    

    //Preventive Action Starts
    $scope.paGridOptionsList = gridregistrationservice.GridRegistration("grid 3");
    $scope.paGridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    
    // Define the paGridOptionsList column definitions
    $scope.paGridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        {
            name: 'ACTION',
            displayName: 'Action',
            width: '25%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="ACTION" rows="6" 
                ng-style="{ 'height': '100px' }" 
                ng-model="row.entity.ACTION" 
                ng-disabled="grid.appScope.disableActionField || grid.appScope.disableAllFields"
                class="pl-sm form-control">
            </textarea>`
        },
        {
            name: 'RESPONSIBILITY',
            displayName: 'Responsible',
            enableFiltering: false,
            cellTemplate:
                `<select select2-init 
                name="RESPONSIBILITY" 
                style="width: 100%" 
                class="pl-sm form-control" 
                ng-model="row.entity.RESPONSIBILITY" 
                ng-disabled="grid.appScope.disableResponsibilityField || grid.appScope.disableAllFields"
                required
                ng-options="user.USER_ID as (user.EMPLOYEE_NAME + ' (' + user.DESIGNATION + ')') for user in grid.appScope.ResponsibleUsers">
            </select>`
        },
        {
            name: 'TARGET_DATE',
            displayName: 'Target Date',
            enableFiltering: false,
            cellTemplate: `
                <div>
                    <div ng-if="!grid.appScope.disableTargetDateField && !grid.appScope.disableAllFields" class="input-group date">
                        <div class="input-group-prepend">
                            <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                        </div>
                        <input datepicker type="text" class="form-control" 
                            ng-model="row.entity.TARGET_DATE" 
                            ng-disabled="grid.appScope.disableTargetDateField || grid.appScope.disableAllFields"/>
                    </div>
                    <div ng-if="grid.appScope.disableTargetDateField || grid.appScope.disableAllFields" class="form-control-plaintext">
                        {{row.entity.TARGET_DATE | date:'dd/MM/yyyy'}}
                    </div>
                </div>`
        },        
        {
            name: 'STATUS',
            displayName: 'Status',
            enableFiltering: false,
            cellTemplate:
                `<select name="STATUS" class="pl-sm form-control" ng-change="grid.appScope.onChangeGridUser1(row.entity)" 
                ng-model="row.entity.STATUS" required
                ng-disabled="grid.appScope.disableAllFields"
                ng-options="item as item for item in grid.appScope.Statuses">
                </select>`
        },
        {
            name: 'REMARKS',
            displayName: 'Remark',
            width: '20%',
            enableFiltering: false,
            cellTemplate:
                `<textarea name="REMARKS" 
                rows="6" 
                ng-style="{ 'height': '100px' }" 
                ng-model="row.entity.REMARKS"
                ng-disabled="grid.appScope.disableAllFields"
                class="pl-sm form-control">
            </textarea>`
        },
        {
            name: 'COMPLETION_DATE',
            displayName: 'Date Completed',
            enableFiltering: false,
            cellTemplate: `
        <div  class="simple-date2">
            <div class="input-group date">
                <div class="input-group-prepend">
                    <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                </div>
                <input datepicker type="text" class="form-control" 
                    ng-model="row.entity.COMPLETION_DATE"
                    ng-disabled="grid.appScope.disableAllFields"
            </div>
        </div>
        <div class="form-control-plaintext">
            {{row.entity.COMPLETION_DATE}}
        </div>`
        }
    ];
    
    $scope.paGridOptionsList.data = [];
    

    //Functional  Approvar
 
    //Approver grid Ends

    $scope.gridOptionsList = gridregistrationservice.GridRegistration("Deviation Filter Data");
    $scope.gridOptionsList.onRegisterApi = function (gridApi) {
        $scope.gridApi = gridApi;
    }
    $scope.gridOptionsList.columnDefs = [
        { name: 'Sl.', field: 'ROW_NO', enableFiltering: false, width: 50 },
        { name: 'DEVIATION_NO', displayName: 'Deviation No', width: '12%' },
        { name: 'OCCURRENCE_DATE', displayName: 'Occurrence Date', width: '10%' },
        { name: 'TITLE_OF_DEVIATION', displayName: 'Title' },
        { name: 'CLASSIFICATION', displayName: 'Classification', width: '15%' },
        { name: 'RAISE_BY_NAME', displayName: 'Deviation Receive From', width: '15%' },
        { name: 'STATUS', displayName: 'Status', width: '10%' }
    ]
    $scope.gridOptionsList.rowTemplate = "<div ng-dblclick=\"grid.appScope.EditListItem(row.entity)\" title=\"Please double click to view/Edit. \" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" class=\"ui-grid-cell\" ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ui-grid-cell></div>";
    $scope.gridOptionsList.data = [];
    $scope.EditListItem = function (entity) {
        let objectExists = $scope.deviations.some(obj => obj.DEVIATION_NO == entity.DEVIATION_NO);
        if (!objectExists) {
            $scope.deviations.push({ DEVIATION_NO: entity.DEVIATION_NO, TITLE_OF_DEVIATION: entity.TITLE_OF_DEVIATION });
        }
        $scope.GetReviewData(entity.DEVIATION_NO);
        $scope.BackToForm();
        $timeout(function () {
            $scope.model.DEVIATION_NO = entity.DEVIATION_NO;
            $('.select2-single').val(entity.DEVIATION_NO).trigger('change');
            $scope.$apply();
        });
        $scope.SaveBtnText = "Update";
    }
    $scope.Search = function () {
        $scope.listBlockShow = true;
    }
    $scope.BackToForm = function () {
        $scope.listBlockShow = false;
    }
    $scope.LoadData = function () {
        HttpService.getCompliantReviews().then(response => {
            $scope.gridOptionsList.data = response.data;
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
            })
            var sl = 0;
            $scope.gridOptionsList.data.forEach(e => {
                e.ROW_NO = ++sl;
                e.COMPLAINT_DATE = $filter("date")(e.COMPLAINT_DATE, 'dd/MM/yyyy');
                e.STATUS = e.IS_SUBMIT === 'Y' ? "Submitted" : "Draft";
            })
        })
    }
    $scope.ClearForm = function () {
        window.location.href = "/Deviation/CapaExecution/Index";
    }
    $scope.Filter = function () {
        var data = {
            ...$scope.filterData,
            DATE_FROM: $scope.ConvertDate($scope.filterData.START_DATE_VW),
            DATE_TO: $scope.ConvertDate($scope.filterData.END_DATE_VW)
        }
        HttpService.GetFilteredReview(data).then(response => {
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
