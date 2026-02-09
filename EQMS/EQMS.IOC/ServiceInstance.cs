using EQMS.Domain.Entities;
using EQMS.Repository.Implementation;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Implementation;
using EQMS.Service.Implementation.ChangeControl;
using EQMS.Service.Implementation.Deviation;
using EQMS.Service.Implementation.QMS;
using EQMS.Service.Implementation.Security;
using EQMS.Service.Interface;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Service.Interface.Deviation;
using EQMS.Service.Interface.QMS;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EQMS.IOC
{
    public static class ServiceInstance
    {
        public static void RegisterServiceInstance(this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(nameof(EQMSDbContext));
            services.AddDbContextPool<EQMSDbContext>(options =>
                options.UseOracle(connectionString, config =>
                    config.UseOracleSQLCompatibility("11")
                )
            );

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));
            services.AddScoped<ICommonServices, CommonServices>();
            services.AddTransient<ILogError, LogError>();

            #region Security
            services.AddTransient<ICompanyService, CompanyService>();
            services.AddTransient<IMenuPermissionService, MenuPermissionService>();
            services.AddTransient<IMenuMasterService, MenuMasterService>();
            services.AddTransient<IMenuCategoryService, MenuCategoryService>();
            services.AddTransient<IMenuPermissionService, MenuPermissionService>();
            services.AddTransient<IRoleService, RoleService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IUserMenuConfigService, UserMenuConfigService>();
            services.AddTransient<IUserLogService, UserLogService>();
            services.AddTransient<IReportConfigurationService, ReportConfigurationService>();
            services.AddTransient<IUserPasswordService, UserPasswordService>();
            services.AddTransient<IEmailAndNotificationService, EmailAndNotificationService>();

            #endregion

            #region QMS
            services.AddTransient<IMasterDataService, MasterDataService>();

            services.AddTransient<IComplaintService, ComplaintService>();
            services.AddTransient<IInvestigationService, InvestigationService>();
            services.AddTransient<Service.Interface.QMS.IInitialAssessmentService, Service.Implementation.QMS.InitialAssessmentService>();
            services.AddTransient<IFunctionalApprovalService, FunctionalApprovalService>();
            services.AddTransient<IQualityApprovalService, QualityApprovalService>();
            services.AddTransient<IChangePlanApprovalService, ChangePlanApprovalService>();
            services.AddTransient<IComplaintReviewService, ComplaintReviewService>();
            services.AddTransient<IComplaintStatusService, ComplaintStatusService>();
            services.AddTransient<ICapaStatusService, CapaStatusService>();
            #endregion

            #region ChangeControl
            services.AddTransient<ICCDashBoardService, CCDashBoardService>();
            services.AddTransient<IRaiseCCService, RaiseCCService>();
            services.AddScoped<IChangeReviewService, ChangeReviewService>();
            services.AddScoped<IImpactAssessmentService, ImpactAssessmentService>();
            services.AddScoped<IChangePlanService, ChangePlanService>();
            services.AddScoped<IPlanFunctionalApprovalService, PlanFunctionalApprovalService>();
            services.AddScoped<IChangePlanApprovalService, ChangePlanApprovalService>();
            services.AddScoped<IImplementationService, ImplementationService>();
            services.AddScoped<IQualityReviewerService, QualityReviewerService>();
            services.AddScoped<IChangeControlStatusService, ChangeControlStatusService>();
            services.AddScoped<IActionStatusService, ActionStatusService>();
            #endregion

            #region Deviation
            services.AddScoped<IRaiseDeviationService, RaiseDeviationService>();
            services.AddScoped<Service.Interface.Deviation.IInitialAssessmentService, Service.Implementation.Deviation.InitialAssessmentService>();
            services.AddTransient<IQaFinalApprovalService, QaFinalApprovalService>();
            services.AddScoped<IInvestigationCapaService, InvestigationCapaService>();
            services.AddScoped<ICapaFunctionalApprovalService, CapaFunctionalApprovalService>();
            services.AddScoped<ICapaQualityApprovalService, CapaQualityApprovalService>();
            services.AddTransient<IDeviationStatusService, DeviationStatusService>();

            services.AddScoped<IDVDashboardService, DVDashboardService>();
            services.AddTransient<ICapaExecutionService, CapaExecutionService>();
   
            #endregion

            services.AddTransient<IDashBoardService, DashBoardService>();
            services.AddTransient<INotificationService, NotificationService>();
            services.AddTransient<INotificationConfigurationService, NotificationConfigurationService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            services.AddTransient<IRaiseDeviationService, RaiseDeviationService>();
        }
    }
}
