using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EQMS.Domain.Entities
{
    public partial class EQMSDbContext : DbContext
    {
        public EQMSDbContext(DbContextOptions<EQMSDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<CAPA_STATUS_REVIEW> CAPA_STATUS_REVIEWs { get; set; } = null!;
        public virtual DbSet<CA_PA> CA_PAs { get; set; } = null!;
        public virtual DbSet<CC_ATTACHMENT> CC_ATTACHMENTs { get; set; } = null!;
        public virtual DbSet<CC_CHANGE_PLAN> CC_CHANGE_PLANs { get; set; } = null!;
        public virtual DbSet<CC_CHANGE_PLAN_ACTION_SUMMARY> CC_CHANGE_PLAN_ACTION_SUMMARies { get; set; } = null!;
        public virtual DbSet<CC_CHANGE_PLAN_APPROVAL> CC_CHANGE_PLAN_APPROVALs { get; set; } = null!;
        public virtual DbSet<CC_CHANGE_PLAN_FUNC_APPROVAL> CC_CHANGE_PLAN_FUNC_APPROVALs { get; set; } = null!;
        public virtual DbSet<CC_CHANGE_PLAN_FUNC_APPROVER> CC_CHANGE_PLAN_FUNC_APPROVERs { get; set; } = null!;
        public virtual DbSet<CC_GROUP> CC_GROUPs { get; set; } = null!;
        public virtual DbSet<CC_IMPACT_ASSESSMENT> CC_IMPACT_ASSESSMENTs { get; set; } = null!;
        public virtual DbSet<CC_IMPLEMENTATION> CC_IMPLEMENTATIONs { get; set; } = null!;
        public virtual DbSet<CC_IMPLEMENTATION_PLAN_STATUS> CC_IMPLEMENTATION_PLAN_STATUSes { get; set; } = null!;
        public virtual DbSet<CC_QUALITY_FINAL_APPROVAL> CC_QUALITY_FINAL_APPROVALs { get; set; } = null!;
        public virtual DbSet<CC_RAISE> CC_RAISEs { get; set; } = null!;
        public virtual DbSet<CC_REVIEW> CC_REVIEWs { get; set; } = null!;
        public virtual DbSet<CC_REVIEW_IMPACT_ASSESSOR> CC_REVIEW_IMPACT_ASSESSORs { get; set; } = null!;
        public virtual DbSet<COMPANY_INFO> COMPANY_INFOs { get; set; } = null!;
        public virtual DbSet<COMPLAINT_INVESTIGATION> COMPLAINT_INVESTIGATIONs { get; set; } = null!;
        public virtual DbSet<COMPLAINT_INVESTIGATOR> COMPLAINT_INVESTIGATORs { get; set; } = null!;
        public virtual DbSet<COMPLAINT_REVIEW> COMPLAINT_REVIEWs { get; set; } = null!;
        public virtual DbSet<COMPLAINT_REVIEW_ASSESMENT> COMPLAINT_REVIEW_ASSESMENTs { get; set; } = null!;
        public virtual DbSet<CUSTOMER_COMPLAINT> CUSTOMER_COMPLAINTs { get; set; } = null!;
        public virtual DbSet<CUSTOMER_COMPLAINT_ATTACHMENT> CUSTOMER_COMPLAINT_ATTACHMENTs { get; set; } = null!;
        public virtual DbSet<CUSTOMER_COMPLAINT_CC_BACK> CUSTOMER_COMPLAINT_CC_BACKs { get; set; } = null!;
        public virtual DbSet<DEPARTMENT_INFO> DEPARTMENT_INFOs { get; set; } = null!;
        public virtual DbSet<DEPOT_INFO> DEPOT_INFOs { get; set; } = null!;
        public virtual DbSet<DEVIATION_USER> DEVIATION_USERs { get; set; } = null!;
        public virtual DbSet<DV_ATTACHMENT> DV_ATTACHMENTs { get; set; } = null!;
        public virtual DbSet<DV_CAPA_EXECUTION> DV_CAPA_EXECUTIONs { get; set; } = null!;
        public virtual DbSet<DV_CAPA_PLAN> DV_CAPA_PLANs { get; set; } = null!;
        public virtual DbSet<DV_DEVIATION_AREA> DV_DEVIATION_AREAs { get; set; } = null!;
        public virtual DbSet<DV_DEVIATION_TYPE> DV_DEVIATION_TYPEs { get; set; } = null!;
        public virtual DbSet<DV_FUNCTIONAL_APPROVAL> DV_FUNCTIONAL_APPROVALs { get; set; } = null!;
        public virtual DbSet<DV_FUNCTIONAL_APPROVER> DV_FUNCTIONAL_APPROVERs { get; set; } = null!;
        public virtual DbSet<DV_IMMEDIATE_ACTION> DV_IMMEDIATE_ACTIONs { get; set; } = null!;
        public virtual DbSet<DV_IMPACT_ASSESSMENT> DV_IMPACT_ASSESSMENTs { get; set; } = null!;
        public virtual DbSet<DV_INITIAL_ASSESSMENT> DV_INITIAL_ASSESSMENTs { get; set; } = null!;
        public virtual DbSet<DV_INVESTIGATION> DV_INVESTIGATIONs { get; set; } = null!;
        public virtual DbSet<DV_INVESTIGATION_TEAM> DV_INVESTIGATION_TEAMs { get; set; } = null!;
        public virtual DbSet<DV_QA_EVALUATION> DV_QA_EVALUATIONs { get; set; } = null!;
        public virtual DbSet<DV_QA_FINAL_REVIEW> DV_QA_FINAL_REVIEWs { get; set; } = null!;
        public virtual DbSet<DV_QUALITY_APPROVAL> DV_QUALITY_APPROVALs { get; set; } = null!;
        public virtual DbSet<DV_RAISE> DV_RAISEs { get; set; } = null!;
        public virtual DbSet<DV_ROOT_CAUSE_ANALYSI> DV_ROOT_CAUSE_ANALYses { get; set; } = null!;
        public virtual DbSet<EMAIL_GROUP_DTL> EMAIL_GROUP_DTLs { get; set; } = null!;
        public virtual DbSet<EMAIL_GROUP_MST> EMAIL_GROUP_MSTs { get; set; } = null!;
        public virtual DbSet<FUNCTIONAL_APPROVAL> FUNCTIONAL_APPROVALs { get; set; } = null!;
        public virtual DbSet<FUNCTIONAL_APPROVER> FUNCTIONAL_APPROVERs { get; set; } = null!;
        public virtual DbSet<LOCATION_OF_CHANGE> LOCATION_OF_CHANGEs { get; set; } = null!;
        public virtual DbSet<MANUFACTURING_SITE_INFO> MANUFACTURING_SITE_INFOs { get; set; } = null!;
        public virtual DbSet<MENU_CONFIGURATION> MENU_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<MENU_USER_CONFIGURATION> MENU_USER_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<MODULE_INFO> MODULE_INFOs { get; set; } = null!;
        public virtual DbSet<NATURE_OF_CHANGE> NATURE_OF_CHANGEs { get; set; } = null!;
        public virtual DbSet<NATURE_OF_COMPLAINT_INFO> NATURE_OF_COMPLAINT_INFOs { get; set; } = null!;
        public virtual DbSet<NOTIFICATION> NOTIFICATIONs { get; set; } = null!;
        public virtual DbSet<NOTIFICATION_CONFIGURATION> NOTIFICATION_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<NOTIFICATION_POLICY> NOTIFICATION_POLICies { get; set; } = null!;
        public virtual DbSet<NOTIFICATION_VIEW> NOTIFICATION_VIEWs { get; set; } = null!;
        public virtual DbSet<NOTIFICATION_VIEW_POLICY> NOTIFICATION_VIEW_POLICies { get; set; } = null!;
        public virtual DbSet<QUALITY_APPROVER> QUALITY_APPROVERs { get; set; } = null!;
        public virtual DbSet<QUALITY_APROVAL> QUALITY_APROVALs { get; set; } = null!;
        public virtual DbSet<RAISE_CHANGE> RAISE_CHANGEs { get; set; } = null!;
        public virtual DbSet<REPORT_CONFIGURATION> REPORT_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<REPORT_USER_CONFIGURATION> REPORT_USER_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<ROLE_INFO> ROLE_INFOs { get; set; } = null!;
        public virtual DbSet<ROLE_MENU_CONFIGURATION> ROLE_MENU_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<ROLE_REPORT_CONFIGURATION> ROLE_REPORT_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<ROLE_USER_CONFIGURATION> ROLE_USER_CONFIGURATIONs { get; set; } = null!;
        public virtual DbSet<ROLE_USER_CONFIGURATION_15JAN> ROLE_USER_CONFIGURATION_15JANs { get; set; } = null!;
        public virtual DbSet<TYPE_OF_CHANGE> TYPE_OF_CHANGEs { get; set; } = null!;
        public virtual DbSet<USER_ACCESS> USER_ACCESSes { get; set; } = null!;
        public virtual DbSet<USER_DEFAULT_PAGE> USER_DEFAULT_PAGEs { get; set; } = null!;
        public virtual DbSet<USER_INFO> USER_INFOs { get; set; } = null!;
        public virtual DbSet<USER_INFO_BACKUP> USER_INFO_BACKUPs { get; set; } = null!;
        public virtual DbSet<USER_INFO_BACKUP_14JAN> USER_INFO_BACKUP_14JANs { get; set; } = null!;
        public virtual DbSet<USER_LOG> USER_LOGs { get; set; } = null!;
        public virtual DbSet<USER_TYPE> USER_TYPEs { get; set; } = null!;
        public virtual DbSet<VW_CC_STATUS> VW_CC_STATUSes { get; set; } = null!;
        public virtual DbSet<VW_COMPLAINT_STATUS> VW_COMPLAINT_STATUSes { get; set; } = null!;
        public virtual DbSet<VW_DEVIATION_STATUS> VW_DEVIATION_STATUSes { get; set; } = null!;
        public virtual DbSet<VW_PRODUCT_INFO> VW_PRODUCT_INFOs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("STL_EQMS");

            modelBuilder.Entity<CAPA_STATUS_REVIEW>(entity =>
            {
                entity.ToTable("CAPA_STATUS_REVIEW");

                entity.HasIndex(e => e.COMPLAINT_NO, "SYS_C0017670")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithOne(p => p.CAPA_STATUS_REVIEW)
                    .HasForeignKey<CAPA_STATUS_REVIEW>(d => d.COMPLAINT_NO)
                    .HasConstraintName("SYS_C0017664");
            });

            modelBuilder.Entity<CA_PA>(entity =>
            {
                entity.ToTable("CA_PA");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ACTION).IsUnicode(false);

                entity.Property(e => e.CLOSER_DATE).HasColumnType("DATE");

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.INVESTIGATION_ID).HasPrecision(9);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.REMARKS).IsUnicode(false);

                entity.Property(e => e.RESPONSIBILITY).HasPrecision(9);

                entity.Property(e => e.REVIEW_COMMENT).IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TARGET_DATE).HasColumnType("DATE");

                entity.Property(e => e.TYPE)
                    .HasMaxLength(2)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.CA_PAs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .HasConstraintName("SYS_C0013927");

                entity.HasOne(d => d.INVESTIGATION)
                    .WithMany(p => p.CA_PAs)
                    .HasForeignKey(d => d.INVESTIGATION_ID)
                    .HasConstraintName("SYS_C0013928");

                entity.HasOne(d => d.RESPONSIBILITYNavigation)
                    .WithMany(p => p.CA_PAs)
                    .HasForeignKey(d => d.RESPONSIBILITY)
                    .HasConstraintName("FK_RESPONSIBILITY_USER_ID");
            });

            modelBuilder.Entity<CC_ATTACHMENT>(entity =>
            {
                entity.HasKey(e => e.ATTACHMENT_ID);

                entity.ToTable("CC_ATTACHMENT");

                entity.Property(e => e.ATTACHMENT_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ATTACHMENT_DATE).HasColumnType("DATE");

                entity.Property(e => e.ATTACHMENT_FILE).HasColumnType("LONG RAW");

                entity.Property(e => e.ATTACHMENT_FROM)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ATTACHMENT_LINK)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ATTACHMENT_NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_ATTACHMENTs)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .HasConstraintName("SYS_C0014236");

                entity.HasOne(d => d.USER)
                    .WithMany(p => p.CC_ATTACHMENTs)
                    .HasForeignKey(d => d.USER_ID)
                    .HasConstraintName("FK1_CC_ATTACHMENT");
            });

            modelBuilder.Entity<CC_CHANGE_PLAN>(entity =>
            {
                entity.HasKey(e => e.CHANGE_PLAN_ID)
                    .HasName("PK1_CC_CHANGE_PLAN");

                entity.ToTable("CC_CHANGE_PLAN");

                entity.HasIndex(e => e.CC_RAISE_NO, "UK1_CC_CHANGE_PLAN")
                    .IsUnique();

                entity.Property(e => e.CHANGE_PLAN_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ACTION_COMPLETION_DATE).HasColumnType("DATE");

                entity.Property(e => e.CAME_FROM)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'Impact Assessment'");

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CHANGE_CATEGORY)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.CHANGE_PLAN_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.PLANNED_BY).HasPrecision(9);

                entity.Property(e => e.QUALITY_APPROVER_ID).HasPrecision(9);

                entity.Property(e => e.RISK_ASSESSMENT_COMMENT).IsUnicode(false);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithOne(p => p.CC_CHANGE_PLAN)
                    .HasPrincipalKey<CC_RAISE>(p => p.CC_RAISE_NO)
                    .HasForeignKey<CC_CHANGE_PLAN>(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CC_CHANGE_PLAN_CC_RAISE");

                entity.HasOne(d => d.QUALITY_APPROVER)
                    .WithMany(p => p.CC_CHANGE_PLANs)
                    .HasForeignKey(d => d.QUALITY_APPROVER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_CC_CHANGE_PLAN");
            });

            modelBuilder.Entity<CC_CHANGE_PLAN_ACTION_SUMMARY>(entity =>
            {
                entity.ToTable("CC_CHANGE_PLAN_ACTION_SUMMARY");

                entity.Property(e => e.ID).HasColumnType("NUMBER");

                entity.Property(e => e.ACTION)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CHANGE_PLAN_ID).HasPrecision(9);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.RESPONSIBILITY).HasPrecision(9);

                entity.Property(e => e.TARGET_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_CHANGE_PLAN_ACTION_SUMMARies)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CC_RAISE_CHANGE_PLAN");

                entity.HasOne(d => d.CHANGE_PLAN)
                    .WithMany(p => p.CC_CHANGE_PLAN_ACTION_SUMMARies)
                    .HasForeignKey(d => d.CHANGE_PLAN_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_CHANGE_PLAN_ACTION_SUMMARY");
            });

            modelBuilder.Entity<CC_CHANGE_PLAN_APPROVAL>(entity =>
            {
                entity.HasKey(e => e.CHANGE_PLAN_APPROVAL_ID)
                    .HasName("PK1_CC_CHANGE_PLAN_APPROVAL");

                entity.ToTable("CC_CHANGE_PLAN_APPROVAL");

                entity.HasIndex(e => e.CC_RAISE_NO, "UK1_CC_CHANGE_PLAN_APPROVAL")
                    .IsUnique();

                entity.Property(e => e.CHANGE_PLAN_APPROVAL_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CHANGE_PLAN_APPROVAL_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.QUALITY_APPROVAL_COMMENT).IsUnicode(false);

                entity.Property(e => e.QUALITY_APPROVAL_STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.QUALITY_APPROVER_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithOne(p => p.CC_CHANGE_PLAN_APPROVAL)
                    .HasPrincipalKey<CC_RAISE>(p => p.CC_RAISE_NO)
                    .HasForeignKey<CC_CHANGE_PLAN_APPROVAL>(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0014444");

                entity.HasOne(d => d.QUALITY_APPROVER)
                    .WithMany(p => p.CC_CHANGE_PLAN_APPROVALs)
                    .HasForeignKey(d => d.QUALITY_APPROVER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CC_CHANGE_PLAN_APPROVAL");
            });

            modelBuilder.Entity<CC_CHANGE_PLAN_FUNC_APPROVAL>(entity =>
            {
                entity.HasKey(e => e.CHANGE_PLAN_FUC_APPROVAL_ID)
                    .HasName("PK1_CHANGE_PLAN_FUNC_APPROVAL");

                entity.ToTable("CC_CHANGE_PLAN_FUNC_APPROVAL");

                entity.Property(e => e.CHANGE_PLAN_FUC_APPROVAL_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CHANGE_PLAN_FUC_APPROVAL_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FUNCTIONAL_APPROVAL_COMMENT).IsUnicode(false);

                entity.Property(e => e.FUNCTIONAL_APPROVAL_STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FUNCTIONAL_APPROVER_ID).HasPrecision(9);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_CHANGE_PLAN_FUNC_APPROVALs)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0014445");

                entity.HasOne(d => d.FUNCTIONAL_APPROVER)
                    .WithMany(p => p.CC_CHANGE_PLAN_FUNC_APPROVALs)
                    .HasForeignKey(d => d.FUNCTIONAL_APPROVER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CHANGE_PLAN_FUNC_APPROVAL");
            });

            modelBuilder.Entity<CC_CHANGE_PLAN_FUNC_APPROVER>(entity =>
            {
                entity.ToTable("CC_CHANGE_PLAN_FUNC_APPROVER");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CHANGE_PLAN_ID).HasPrecision(9);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.FUNCTIONAL_APPROVER_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_CHANGE_PLAN_FUNC_APPROVERs)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0014446");

                entity.HasOne(d => d.CHANGE_PLAN)
                    .WithMany(p => p.CC_CHANGE_PLAN_FUNC_APPROVERs)
                    .HasForeignKey(d => d.CHANGE_PLAN_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CHANGE_PLAN_APPROVER");

                entity.HasOne(d => d.FUNCTIONAL_APPROVER)
                    .WithMany(p => p.CC_CHANGE_PLAN_FUNC_APPROVERs)
                    .HasForeignKey(d => d.FUNCTIONAL_APPROVER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK3_CHANGE_PLAN_FUNC_APPROVER");
            });

            modelBuilder.Entity<CC_GROUP>(entity =>
            {
                entity.ToTable("CC_GROUP");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.GROUP_ID).HasPrecision(9);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.CC_GROUPs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_CC_GROUP");

                entity.HasOne(d => d.GROUP)
                    .WithMany(p => p.CC_GROUPs)
                    .HasForeignKey(d => d.GROUP_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CC_GROUP");
            });

            modelBuilder.Entity<CC_IMPACT_ASSESSMENT>(entity =>
            {
                entity.HasKey(e => e.IMPACT_ASSESSMENT_ID)
                    .HasName("PK1_CC_IMPACT_ASSESSMENT");

                entity.ToTable("CC_IMPACT_ASSESSMENT");

                entity.HasIndex(e => new { e.CC_RAISE_NO, e.ASSESSMENT_BY }, "SYS_C0014418")
                    .IsUnique();

                entity.Property(e => e.IMPACT_ASSESSMENT_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ASSESSMENT_BY).HasPrecision(9);

                entity.Property(e => e.CAME_FROM)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'Raise'");

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IMPACT_ASSESSMENT_DATE).HasColumnType("DATE");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.RISK_ASSESSMENT).IsUnicode(false);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_IMPACT_ASSESSMENTs)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_CC_IMPACT_ASSESSMENT");
            });

            modelBuilder.Entity<CC_IMPLEMENTATION>(entity =>
            {
                entity.HasKey(e => e.IMPLEMENTATION_ID)
                    .HasName("PK1_CC_IMPLEMENTATION");

                entity.ToTable("CC_IMPLEMENTATION");

                entity.HasIndex(e => e.CC_RAISE_NO, "UK1_CC_IMPLEMENTATION")
                    .IsUnique();

                entity.Property(e => e.IMPLEMENTATION_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IMPLEMENTATION_DATE).HasColumnType("DATE");

                entity.Property(e => e.IMPLEMENTED_BY_ID).HasPrecision(9);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.QUALITY_FINAL_APPROVER_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithOne(p => p.CC_IMPLEMENTATION)
                    .HasPrincipalKey<CC_CHANGE_PLAN_APPROVAL>(p => p.CC_RAISE_NO)
                    .HasForeignKey<CC_IMPLEMENTATION>(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_CC_IMPLEMENTATION");

                entity.HasOne(d => d.IMPLEMENTED_BY)
                    .WithMany(p => p.CC_IMPLEMENTATIONIMPLEMENTED_Bies)
                    .HasForeignKey(d => d.IMPLEMENTED_BY_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CC_IMPLEMENTATION");

                entity.HasOne(d => d.QUALITY_FINAL_APPROVER)
                    .WithMany(p => p.CC_IMPLEMENTATIONQUALITY_FINAL_APPROVERs)
                    .HasForeignKey(d => d.QUALITY_FINAL_APPROVER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK3_CC_IMPLEMENTATION");
            });

            modelBuilder.Entity<CC_IMPLEMENTATION_PLAN_STATUS>(entity =>
            {
                entity.ToTable("CC_IMPLEMENTATION_PLAN_STATUS");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ACTION)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IMPLEMENTATION_ID).HasPrecision(9);

                entity.Property(e => e.REMARKS)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.RESPONSIBILITY)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_IMPLEMENTATION_PLAN_STATUSes)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0014839");

                entity.HasOne(d => d.IMPLEMENTATION)
                    .WithMany(p => p.CC_IMPLEMENTATION_PLAN_STATUSes)
                    .HasForeignKey(d => d.IMPLEMENTATION_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_IMPLEMENTATION_PLAN_STATUS");
            });

            modelBuilder.Entity<CC_QUALITY_FINAL_APPROVAL>(entity =>
            {
                entity.HasKey(e => e.QUALITY_FINAL_APPROVAL_ID)
                    .HasName("PK1_QUALITY_FINAL_APPROVAL");

                entity.ToTable("CC_QUALITY_FINAL_APPROVAL");

                entity.Property(e => e.QUALITY_FINAL_APPROVAL_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.QUALITY_FINAL_APPROVAL_DATE).HasColumnType("DATE");

                entity.Property(e => e.REVIEWER_ID).HasPrecision(9);

                entity.Property(e => e.REVIEW_STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.REVIEW_SUMMARY).IsUnicode(false);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_QUALITY_FINAL_APPROVALs)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0017740");

                entity.HasOne(d => d.REVIEWER)
                    .WithMany(p => p.CC_QUALITY_FINAL_APPROVALs)
                    .HasForeignKey(d => d.REVIEWER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_QUALITY_FINAL_APPROVAL");
            });

            modelBuilder.Entity<CC_RAISE>(entity =>
            {
                entity.HasKey(e => e.CC_RAISE_ID)
                    .HasName("PK1_CC_RAISE");

                entity.ToTable("CC_RAISE");

                entity.HasIndex(e => e.CC_RAISE_NO, "UK1_CC_RAISE")
                    .IsUnique();

                entity.Property(e => e.CC_RAISE_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_DATE).HasColumnType("DATE");

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CC_TITLE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DESCRIPTION_OF_THE_CHANGE).IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.JUSTIFICATION_OF_CHANGS).IsUnicode(false);

                entity.Property(e => e.LOCATION_OF_CHANGE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.MANUFACTURING_SITE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.MILESTONE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.NATURE_OF_CHANGE)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PRODUCT)
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.REVIEWER_ID).HasPrecision(9);

                entity.Property(e => e.RISER_ID).HasPrecision(9);

                entity.Property(e => e.TYPE_OF_CHANGE)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.REVIEWER)
                    .WithMany(p => p.CC_RAISEREVIEWERs)
                    .HasForeignKey(d => d.REVIEWER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_CC_RAISE");

                entity.HasOne(d => d.RISER)
                    .WithMany(p => p.CC_RAISERISERs)
                    .HasForeignKey(d => d.RISER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CC_RAISE");
            });

            modelBuilder.Entity<CC_REVIEW>(entity =>
            {
                entity.HasKey(e => e.REVIEW_ID)
                    .HasName("PK1_CC_REVIEW");

                entity.ToTable("CC_REVIEW");

                entity.HasIndex(e => e.CC_RAISE_NO, "UK1_CC_REVIEW")
                    .IsUnique();

                entity.Property(e => e.REVIEW_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.COORDINATOR_ID).HasPrecision(9);

                entity.Property(e => e.END_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.REVIEWER_ID).HasPrecision(9);

                entity.Property(e => e.REVIEW_COMMENT).IsUnicode(false);

                entity.Property(e => e.REVIEW_DATE).HasColumnType("DATE");

                entity.Property(e => e.REVIEW_STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.START_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithOne(p => p.CC_REVIEW)
                    .HasPrincipalKey<CC_RAISE>(p => p.CC_RAISE_NO)
                    .HasForeignKey<CC_REVIEW>(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK3_CC_REVIEW");

                entity.HasOne(d => d.COORDINATOR)
                    .WithMany(p => p.CC_REVIEWCOORDINATORs)
                    .HasForeignKey(d => d.COORDINATOR_ID)
                    .HasConstraintName("FK2_CC_REVIEW");

                entity.HasOne(d => d.REVIEWER)
                    .WithMany(p => p.CC_REVIEWREVIEWERs)
                    .HasForeignKey(d => d.REVIEWER_ID)
                    .HasConstraintName("FK1_CC_REVIEW");
            });

            modelBuilder.Entity<CC_REVIEW_IMPACT_ASSESSOR>(entity =>
            {
                entity.ToTable("CC_REVIEW_IMPACT_ASSESSOR");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IMPACT_ASSESSOR_ID).HasPrecision(9);

                entity.Property(e => e.REVIEW_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.CC_RAISE_NONavigation)
                    .WithMany(p => p.CC_REVIEW_IMPACT_ASSESSORs)
                    .HasPrincipalKey(p => p.CC_RAISE_NO)
                    .HasForeignKey(d => d.CC_RAISE_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0014375");

                entity.HasOne(d => d.IMPACT_ASSESSOR)
                    .WithMany(p => p.CC_REVIEW_IMPACT_ASSESSORs)
                    .HasForeignKey(d => d.IMPACT_ASSESSOR_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK2_CC_REVIEW_IMPACT_ASSESSOR");

                entity.HasOne(d => d.REVIEW)
                    .WithMany(p => p.CC_REVIEW_IMPACT_ASSESSORs)
                    .HasForeignKey(d => d.REVIEW_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK1_CC_REVIEW_IMPACT_ASSESSOR");
            });

            modelBuilder.Entity<COMPANY_INFO>(entity =>
            {
                entity.HasKey(e => e.COMPANY_ID);

                entity.ToTable("COMPANY_INFO");

                entity.Property(e => e.COMPANY_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ADDRESS1)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_ADDRESS2)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_CODE)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_SHORT_NAME)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");
            });

            modelBuilder.Entity<COMPLAINT_INVESTIGATION>(entity =>
            {
                entity.ToTable("COMPLAINT_INVESTIGATION");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.INVESTIGATED_BY).HasPrecision(9);

                entity.Property(e => e.INVESTIGATION_DETAILS).IsUnicode(false);

                entity.Property(e => e.INVESTIGATION_RESULT).IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.REINVESTIGATION_FROM)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.RISK_ASSESSMENT).IsUnicode(false);

                entity.Property(e => e.ROOT_CAUSE).IsUnicode(false);

                entity.Property(e => e.SUBMIT_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.COMPLAINT_INVESTIGATIONs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013613");

                entity.HasOne(d => d.INVESTIGATED_BYNavigation)
                    .WithMany(p => p.COMPLAINT_INVESTIGATIONs)
                    .HasForeignKey(d => d.INVESTIGATED_BY)
                    .HasConstraintName("SYS_C0013614");
            });

            modelBuilder.Entity<COMPLAINT_INVESTIGATOR>(entity =>
            {
                entity.ToTable("COMPLAINT_INVESTIGATOR");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ACTIVE)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'Y'\n");

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.INVESTIGATOR_TYPE)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.COMPLAINT_INVESTIGATORs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .HasConstraintName("SYS_C0013608");

                entity.HasOne(d => d.USER)
                    .WithMany(p => p.COMPLAINT_INVESTIGATORs)
                    .HasForeignKey(d => d.USER_ID)
                    .HasConstraintName("SYS_C0013609");
            });

            modelBuilder.Entity<COMPLAINT_REVIEW>(entity =>
            {
                entity.ToTable("COMPLAINT_REVIEW");

                entity.HasIndex(e => e.COMPLAINT_NO, "SYS_C0016483")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMMENTS).IsUnicode(false);

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.END_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.REVIEWED_BY).HasPrecision(9);

                entity.Property(e => e.START_DATE).HasColumnType("DATE");

                entity.Property(e => e.STATUS)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.SUBMIT_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithOne(p => p.COMPLAINT_REVIEW)
                    .HasForeignKey<COMPLAINT_REVIEW>(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013730");

                entity.HasOne(d => d.REVIEWED_BYNavigation)
                    .WithMany(p => p.COMPLAINT_REVIEWs)
                    .HasForeignKey(d => d.REVIEWED_BY)
                    .HasConstraintName("SYS_C0013731");
            });

            modelBuilder.Entity<COMPLAINT_REVIEW_ASSESMENT>(entity =>
            {
                entity.ToTable("COMPLAINT_REVIEW_ASSESMENT");

                entity.HasIndex(e => e.COMPLAINT_NO, "UK_COMPLAINT_REVIEW_ASSESMENT")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ASSESMENT_BY).HasPrecision(9);

                entity.Property(e => e.ASSESMENT_COMMENT).IsUnicode(false);

                entity.Property(e => e.COMMENTS).IsUnicode(false);

                entity.Property(e => e.COMPLAINT_CATEGORY)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IMMEDIATE_ACTION).IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.REVIEWED_BY).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.SUBMIT_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.ASSESMENT_BYNavigation)
                    .WithMany(p => p.COMPLAINT_REVIEW_ASSESMENTASSESMENT_BYNavigations)
                    .HasForeignKey(d => d.ASSESMENT_BY)
                    .HasConstraintName("SYS_C0013611");

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithOne(p => p.COMPLAINT_REVIEW_ASSESMENT)
                    .HasForeignKey<COMPLAINT_REVIEW_ASSESMENT>(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013610");

                entity.HasOne(d => d.REVIEWED_BYNavigation)
                    .WithMany(p => p.COMPLAINT_REVIEW_ASSESMENTREVIEWED_BYNavigations)
                    .HasForeignKey(d => d.REVIEWED_BY)
                    .HasConstraintName("SYS_C0013612");
            });

            modelBuilder.Entity<CUSTOMER_COMPLAINT>(entity =>
            {
                entity.HasKey(e => e.COMPLAINT_NO);

                entity.ToTable("CUSTOMER_COMPLAINT");

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.BATCH_NO)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.COMPLAINT_DATE).HasColumnType("DATE");

                entity.Property(e => e.COMPLAINT_DETAILS).IsUnicode(false);

                entity.Property(e => e.COMPLAINT_RECEIVE_DATE).HasColumnType("DATE");

                entity.Property(e => e.COMPLAINT_RECEIVE_FROM)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IS_CANCELED)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'")
                    .IsFixedLength();

                entity.Property(e => e.MANUFACTURING_SITE_CODE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.NATURE_OF_COMPLAINT_CODE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PRODUCT_CODE)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.RAISE_BY).HasPrecision(9);

                entity.Property(e => e.REVIEW_STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SEND_TO).HasPrecision(9);

                entity.Property(e => e.TITLE_OF_COMPLAINT)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.MANUFACTURING_SITE_CODENavigation)
                    .WithMany(p => p.CUSTOMER_COMPLAINTs)
                    .HasPrincipalKey(p => p.MANUFACTURING_SITE_CODE)
                    .HasForeignKey(d => d.MANUFACTURING_SITE_CODE)
                    .HasConstraintName("SYS_C0013601");

                entity.HasOne(d => d.NATURE_OF_COMPLAINT_CODENavigation)
                    .WithMany(p => p.CUSTOMER_COMPLAINTs)
                    .HasPrincipalKey(p => p.NATURE_OF_COMPLAINT_CODE)
                    .HasForeignKey(d => d.NATURE_OF_COMPLAINT_CODE)
                    .HasConstraintName("SYS_C0013602");

                entity.HasOne(d => d.SEND_TONavigation)
                    .WithMany(p => p.CUSTOMER_COMPLAINTs)
                    .HasForeignKey(d => d.SEND_TO)
                    .HasConstraintName("SYS_C0013603");
            });

            modelBuilder.Entity<CUSTOMER_COMPLAINT_ATTACHMENT>(entity =>
            {
                entity.HasKey(e => e.ATTACHMENT_ID)
                    .HasName("PK_CUST_COMPLAINT_ATTACHMENT");

                entity.ToTable("CUSTOMER_COMPLAINT_ATTACHMENT");

                entity.Property(e => e.ATTACHMENT_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ATTACHMENT_DATE).HasColumnType("DATE");

                entity.Property(e => e.ATTACHMENT_FILE).HasColumnType("LONG RAW");

                entity.Property(e => e.ATTACHMENT_FROM)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ATTACHMENT_LINK)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ATTACHMENT_NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.INVESTIGATION_ID).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.CUSTOMER_COMPLAINT_ATTACHMENTs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .HasConstraintName("SYS_C0013616");

                entity.HasOne(d => d.INVESTIGATION)
                    .WithMany(p => p.CUSTOMER_COMPLAINT_ATTACHMENTs)
                    .HasForeignKey(d => d.INVESTIGATION_ID)
                    .HasConstraintName("SYS_C0013617");
            });

            modelBuilder.Entity<CUSTOMER_COMPLAINT_CC_BACK>(entity =>
            {
                entity.ToTable("CUSTOMER_COMPLAINT_CC_BACK");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.CC_ID).HasPrecision(9);

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.CC)
                    .WithMany(p => p.CUSTOMER_COMPLAINT_CC_BACKs)
                    .HasForeignKey(d => d.CC_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013604");

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.CUSTOMER_COMPLAINT_CC_BACKs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013605");
            });

            modelBuilder.Entity<DEPARTMENT_INFO>(entity =>
            {
                entity.ToTable("DEPARTMENT_INFO");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DEPOT_INFO>(entity =>
            {
                entity.HasKey(e => e.DEPOT_ID);

                entity.ToTable("DEPOT_INFO");

                entity.HasIndex(e => e.DEPOT_CODE, "UK1_DEPOT_INFO")
                    .IsUnique();

                entity.HasIndex(e => e.DEPOT_NAME, "UK2_DEPOT_INFO")
                    .IsUnique();

                entity.HasIndex(e => e.DEPOT_SHORT_NAME, "UK3_DEPOT_INFO")
                    .IsUnique();

                entity.Property(e => e.DEPOT_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.DEPOT_ADDRESS)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.DEPOT_CODE)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.DEPOT_NAME)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.DEPOT_SHORT_NAME)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DEVIATION_USER>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("DEVIATION_USER");

                entity.Property(e => e.DEPARTMENT)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.DESIGNATION)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.DEVIATION_STATUS)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.EMAIL)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_CODE)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_NAME)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.FUNTIONAL_APPROVAL)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.INITIAL_ASSESSMENT)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.INVESTIGATION_AND_CAPA)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.QA_FINAL_REVIEW)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.QUALITY_APPROVAL)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.RAISE_DEVIATION)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.SL)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.USER_NAME)
                    .HasMaxLength(500)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DV_ATTACHMENT>(entity =>
            {
                entity.HasKey(e => e.ATTACHMENT_ID)
                    .HasName("DV_ATTACHMENT_PK");

                entity.ToTable("DV_ATTACHMENT");

                entity.Property(e => e.ATTACHMENT_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ATTACHMENT_DATE).HasColumnType("DATE");

                entity.Property(e => e.ATTACHMENT_FILE).HasColumnType("LONG RAW");

                entity.Property(e => e.ATTACHMENT_FROM)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ATTACHMENT_LINK)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ATTACHMENT_NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY).HasPrecision(9);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithMany(p => p.DV_ATTACHMENTs)
                    .HasPrincipalKey(p => p.DEVIATION_NO)
                    .HasForeignKey(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0015749");
            });

            modelBuilder.Entity<DV_CAPA_EXECUTION>(entity =>
            {
                entity.ToTable("DV_CAPA_EXECUTION");

                entity.HasIndex(e => e.DEVIATION_NO, "SYS_C0016442")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.FINAL_REVIWER_ID).HasPrecision(9);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'\n");

                entity.Property(e => e.UPDATED_BY).HasPrecision(9);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_CAPA_EXECUTION)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_CAPA_EXECUTION>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0016443");

                entity.HasOne(d => d.FINAL_REVIWER)
                    .WithMany(p => p.DV_CAPA_EXECUTIONFINAL_REVIWERs)
                    .HasForeignKey(d => d.FINAL_REVIWER_ID)
                    .HasConstraintName("SYS_C0016477");

                entity.HasOne(d => d.UPDATED_BYNavigation)
                    .WithMany(p => p.DV_CAPA_EXECUTIONUPDATED_BYNavigations)
                    .HasForeignKey(d => d.UPDATED_BY)
                    .HasConstraintName("SYS_C0016444");
            });

            modelBuilder.Entity<DV_CAPA_PLAN>(entity =>
            {
                entity.ToTable("DV_CAPA_PLAN");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ACTION).IsUnicode(false);

                entity.Property(e => e.COMPLETION_DATE).HasColumnType("DATE");

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.INVESTIGATION_ID).HasPrecision(9);

                entity.Property(e => e.REMARKS).IsUnicode(false);

                entity.Property(e => e.RESPONSIBILITY).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TARGET_DATE).HasColumnType("DATE");

                entity.Property(e => e.TYPE)
                    .HasMaxLength(2)
                    .IsUnicode(false);

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithMany(p => p.DV_CAPA_PLANs)
                    .HasPrincipalKey(p => p.DEVIATION_NO)
                    .HasForeignKey(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DV_CAPA_DTL_NO");

                entity.HasOne(d => d.INVESTIGATION)
                    .WithMany(p => p.DV_CAPA_PLANs)
                    .HasForeignKey(d => d.INVESTIGATION_ID)
                    .HasConstraintName("SYS_C0016471");
            });

            modelBuilder.Entity<DV_DEVIATION_AREA>(entity =>
            {
                entity.ToTable("DV_DEVIATION_AREA");

                entity.Property(e => e.ID).HasColumnType("NUMBER");

                entity.Property(e => e.NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DV_DEVIATION_TYPE>(entity =>
            {
                entity.ToTable("DV_DEVIATION_TYPE");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DV_FUNCTIONAL_APPROVAL>(entity =>
            {
                entity.ToTable("DV_FUNCTIONAL_APPROVAL");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.APPROVED_BY).HasPrecision(9);

                entity.Property(e => e.APPROVE_DATE).HasColumnType("DATE");

                entity.Property(e => e.COMMENTS).IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'\n");

                entity.Property(e => e.STATUS)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.HasOne(d => d.APPROVED_BYNavigation)
                    .WithMany(p => p.DV_FUNCTIONAL_APPROVALs)
                    .HasForeignKey(d => d.APPROVED_BY)
                    .HasConstraintName("SYS_C0016438");

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithMany(p => p.DV_FUNCTIONAL_APPROVALs)
                    .HasPrincipalKey(p => p.DEVIATION_NO)
                    .HasForeignKey(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0016435");
            });

            modelBuilder.Entity<DV_FUNCTIONAL_APPROVER>(entity =>
            {
                entity.ToTable("DV_FUNCTIONAL_APPROVER");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.APPROVER_ID).HasPrecision(9);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.INVESTIGATION_ID).HasPrecision(9);

                entity.HasOne(d => d.APPROVER)
                    .WithMany(p => p.DV_FUNCTIONAL_APPROVERs)
                    .HasForeignKey(d => d.APPROVER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0016427");

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithMany(p => p.DV_FUNCTIONAL_APPROVERs)
                    .HasPrincipalKey(p => p.DEVIATION_NO)
                    .HasForeignKey(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0016426");

                entity.HasOne(d => d.INVESTIGATION)
                    .WithMany(p => p.DV_FUNCTIONAL_APPROVERs)
                    .HasForeignKey(d => d.INVESTIGATION_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0016470");
            });

            modelBuilder.Entity<DV_IMMEDIATE_ACTION>(entity =>
            {
                entity.ToTable("DV_IMMEDIATE_ACTION");

                entity.HasIndex(e => e.DEVIATION_NO, "UK_IMMEDIATE_DEVIATION_NO")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ASSESS_BY)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ASSESS_DATE).HasColumnType("DATE");

                entity.Property(e => e.BRIEF_DESCRIPTION).IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IMMEDIATE_ACTION)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'                   ");

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_IMMEDIATE_ACTION)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_IMMEDIATE_ACTION>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0015698");
            });

            modelBuilder.Entity<DV_IMPACT_ASSESSMENT>(entity =>
            {
                entity.ToTable("DV_IMPACT_ASSESSMENT");

                entity.HasIndex(e => e.DEVIATION_NO, "SYS_C0015718")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ASSESS_BY)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ASSESS_DATE).HasColumnType("DATE");

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IMPACT_ASSESSMENT).IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'                   ");

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_IMPACT_ASSESSMENT)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_IMPACT_ASSESSMENT>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DV_IMPACT_ASSESSMENT_NO");
            });

            modelBuilder.Entity<DV_INITIAL_ASSESSMENT>(entity =>
            {
                entity.ToTable("DV_INITIAL_ASSESSMENT");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ASSESS_BY).HasPrecision(9);

                entity.Property(e => e.ASSESS_DATE).HasColumnType("DATE");

                entity.Property(e => e.CATEGORIZATION)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IMPACT_ASSESSMENT).IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'                   ");

                entity.Property(e => e.PREVIOUS_DEVIATION_NO)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.RECOMMENDATION).IsUnicode(false);

                entity.Property(e => e.REPEAT_OCCURRENCE)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithMany(p => p.DV_INITIAL_ASSESSMENTs)
                    .HasPrincipalKey(p => p.DEVIATION_NO)
                    .HasForeignKey(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DV_INITIAL_ASSESSMENT_DV_NO");
            });

            modelBuilder.Entity<DV_INVESTIGATION>(entity =>
            {
                entity.ToTable("DV_INVESTIGATION");

                entity.HasIndex(e => e.DEVIATION_NO, "SYS_C0015707")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.INVESTIGATE_BY).HasPrecision(9);

                entity.Property(e => e.INVESTIGATION_DATE).HasColumnType("DATE");

                entity.Property(e => e.INVESTIGATION_DETAILS).IsUnicode(false);

                entity.Property(e => e.INVESTIGATION_FINDINGS).IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'                   ");

                entity.Property(e => e.QUALITY_APPROVER_ID).HasPrecision(9);

                entity.Property(e => e.RISK_ASSESSMENT).IsUnicode(false);

                entity.Property(e => e.ROOT_CAUSE_ANALYSIS).IsUnicode(false);

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_INVESTIGATION)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_INVESTIGATION>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DV_INV_OUTCOME_DV_NO");

                entity.HasOne(d => d.QUALITY_APPROVER)
                    .WithMany(p => p.DV_INVESTIGATIONs)
                    .HasForeignKey(d => d.QUALITY_APPROVER_ID)
                    .HasConstraintName("SYS_C0016463");
            });

            modelBuilder.Entity<DV_INVESTIGATION_TEAM>(entity =>
            {
                entity.ToTable("DV_INVESTIGATION_TEAM");

                entity.HasIndex(e => e.DEVIATION_NO, "SYS_C0015734")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.INVESTIGATOR_TYPE)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_INVESTIGATION_TEAM)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_INVESTIGATION_TEAM>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0015735");
            });

            modelBuilder.Entity<DV_QA_EVALUATION>(entity =>
            {
                entity.ToTable("DV_QA_EVALUATION");

                entity.HasIndex(e => e.DEVIATION_NO, "UK_QA_EVALUATION_DV_NO")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ASSESS_BY)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ASSESS_DATE).HasColumnType("DATE");

                entity.Property(e => e.CATEGORIZATION)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.END_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.EVALUATED_BY)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.EVALUATION_DATE).HasColumnType("DATE");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'                   ");

                entity.Property(e => e.PREVIOUS_DEVIATION_NO)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.REPEAT_OCCURRENCE)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.START_DATE).HasColumnType("DATE");

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_QA_EVALUATION)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_QA_EVALUATION>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QA_EVALUATION_DV_NO");
            });

            modelBuilder.Entity<DV_QA_FINAL_REVIEW>(entity =>
            {
                entity.ToTable("DV_QA_FINAL_REVIEW");

                entity.HasIndex(e => e.DEVIATION_NO, "SYS_C0015746")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.APPROVED_BY).HasPrecision(9);

                entity.Property(e => e.APPROVED_DATE).HasColumnType("DATE");

                entity.Property(e => e.COMMENTS).IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'                   ");

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_QA_FINAL_REVIEW)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_QA_FINAL_REVIEW>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0015747");
            });

            modelBuilder.Entity<DV_QUALITY_APPROVAL>(entity =>
            {
                entity.ToTable("DV_QUALITY_APPROVAL");

                entity.HasIndex(e => e.DEVIATION_NO, "SYS_C0016436")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.APPROVED_BY).HasPrecision(9);

                entity.Property(e => e.APPROVE_DATE).HasColumnType("DATE");

                entity.Property(e => e.COMMENTS).IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'\n");

                entity.Property(e => e.STATUS)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.HasOne(d => d.APPROVED_BYNavigation)
                    .WithMany(p => p.DV_QUALITY_APPROVALs)
                    .HasForeignKey(d => d.APPROVED_BY)
                    .HasConstraintName("SYS_C0016439");

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithOne(p => p.DV_QUALITY_APPROVAL)
                    .HasPrincipalKey<DV_RAISE>(p => p.DEVIATION_NO)
                    .HasForeignKey<DV_QUALITY_APPROVAL>(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0016434");
            });

            modelBuilder.Entity<DV_RAISE>(entity =>
            {
                entity.ToTable("DV_RAISE");

                entity.HasIndex(e => e.DEVIATION_NO, "UK_DEVIATION_NO")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ASSIGNED_TO).HasColumnType("NUMBER");

                entity.Property(e => e.BATCH_NO)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.CLASSIFICATION)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CONTRACT_MANUFACTURER)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.DEPARTMENT)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.DESCRIPTION).IsUnicode(false);

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DEVIATION_TYPE)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.EXP_DATE).HasColumnType("DATE");

                entity.Property(e => e.FACTORY)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.IMMEDIATE_ACTION).IsUnicode(false);

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.MANUFACTURED_BY)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.MFG_DATE).HasColumnType("DATE");

                entity.Property(e => e.OCCURRENCE_DATE).HasColumnType("DATE");

                entity.Property(e => e.PRODUCT_CODE)
                    .HasMaxLength(120)
                    .IsUnicode(false);

                entity.Property(e => e.QUANTITY).HasColumnType("NUMBER");

                entity.Property(e => e.RAISED_DATE).HasColumnType("DATE");

                entity.Property(e => e.RAISE_BY).HasPrecision(9);

                entity.Property(e => e.SUPPLIER)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.TITLE_OF_DEVIATION)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.UNIT)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DV_ROOT_CAUSE_ANALYSI>(entity =>
            {
                entity.ToTable("DV_ROOT_CAUSE_ANALYSIS");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ANALYSIS).IsUnicode(false);

                entity.Property(e => e.ASSESS_BY)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ASSESS_DATE).HasColumnType("DATE");

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'                   ");

                entity.HasOne(d => d.DEVIATION_NONavigation)
                    .WithMany(p => p.DV_ROOT_CAUSE_ANALYSIs)
                    .HasPrincipalKey(p => p.DEVIATION_NO)
                    .HasForeignKey(d => d.DEVIATION_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DV_RC_DV_NO");
            });

            modelBuilder.Entity<EMAIL_GROUP_DTL>(entity =>
            {
                entity.HasKey(e => e.DTL_ID)
                    .HasName("EMAIL_GROUP_DTL_PK");

                entity.ToTable("EMAIL_GROUP_DTL");

                entity.Property(e => e.DTL_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.EMAIL)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.MST_ID).HasPrecision(9);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.MST)
                    .WithMany(p => p.EMAIL_GROUP_DTLs)
                    .HasForeignKey(d => d.MST_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0016830");

                entity.HasOne(d => d.USER)
                    .WithMany(p => p.EMAIL_GROUP_DTLs)
                    .HasForeignKey(d => d.USER_ID)
                    .HasConstraintName("SYS_C0016831");
            });

            modelBuilder.Entity<EMAIL_GROUP_MST>(entity =>
            {
                entity.HasKey(e => e.MST_ID)
                    .HasName("EMAIL_GROUP_MST_PK");

                entity.ToTable("EMAIL_GROUP_MST");

                entity.Property(e => e.MST_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<FUNCTIONAL_APPROVAL>(entity =>
            {
                entity.ToTable("FUNCTIONAL_APPROVAL");

                entity.HasIndex(e => new { e.COMPLAINT_NO, e.REVIEWED_BY }, "SYS_C0014130")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMMENTS)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.REVIEWED_BY).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.FUNCTIONAL_APPROVALs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013618");
            });

            modelBuilder.Entity<FUNCTIONAL_APPROVER>(entity =>
            {
                entity.ToTable("FUNCTIONAL_APPROVER");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.INVESTIGATION_ID).HasPrecision(9);

                entity.Property(e => e.REVIEWER_SLNO).HasPrecision(9);

                entity.Property(e => e.REVIEWER_TYPE)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.FUNCTIONAL_APPROVERs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013791");

                entity.HasOne(d => d.INVESTIGATION)
                    .WithMany(p => p.FUNCTIONAL_APPROVERs)
                    .HasForeignKey(d => d.INVESTIGATION_ID)
                    .HasConstraintName("FK_FUNCTIONAL_APPROVER");

                entity.HasOne(d => d.USER)
                    .WithMany(p => p.FUNCTIONAL_APPROVERs)
                    .HasForeignKey(d => d.USER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013784");
            });

            modelBuilder.Entity<LOCATION_OF_CHANGE>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("LOCATION_OF_CHANGE");

                entity.Property(e => e.ID).HasPrecision(9);

                entity.Property(e => e.NAME)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MANUFACTURING_SITE_INFO>(entity =>
            {
                entity.HasKey(e => e.MANUFACTURING_SITE_ID)
                    .HasName("MANUFACTURING_SITE_INFO_PK");

                entity.ToTable("MANUFACTURING_SITE_INFO");

                entity.HasIndex(e => e.MANUFACTURING_SITE_CODE, "SYS_C0013567")
                    .IsUnique();

                entity.Property(e => e.MANUFACTURING_SITE_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.MANUFACTURING_SITE_CODE)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.MANUFACTURING_SITE_NAME)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");
            });

            modelBuilder.Entity<MENU_CONFIGURATION>(entity =>
            {
                entity.HasKey(e => e.MENU_ID)
                    .HasName("PK_MENU_CONFIGARATION_MENU_ID");

                entity.ToTable("MENU_CONFIGURATION");

                entity.Property(e => e.MENU_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ACTION)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.AREA)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.CONTROLLER)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.HREF)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.MENU_NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.MENU_SHOW)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.MODULE_ID).HasPrecision(9);

                entity.Property(e => e.ORDER_BY_SLNO).HasPrecision(9);

                entity.Property(e => e.PARENT_MENU_ID).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MENU_USER_CONFIGURATION>(entity =>
            {
                entity.ToTable("MENU_USER_CONFIGURATION");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ADD_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.CONFIRM_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.DELETE_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.DETAIL_VIEW)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.DOWNLOAD_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.EDIT_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.LIST_VIEW)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.MENU_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);
            });

            modelBuilder.Entity<MODULE_INFO>(entity =>
            {
                entity.HasKey(e => e.MODULE_ID)
                    .HasName("PK_MODULE_INFO_MODULE_ID");

                entity.ToTable("MODULE_INFO");

                entity.Property(e => e.MODULE_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasColumnType("NUMBER");

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.MODULE_NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ORDER_BY_NO).HasColumnType("NUMBER");

                entity.Property(e => e.STATUS)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<NATURE_OF_CHANGE>(entity =>
            {
                entity.ToTable("NATURE_OF_CHANGE");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<NATURE_OF_COMPLAINT_INFO>(entity =>
            {
                entity.HasKey(e => e.NATURE_OF_COMPLAINT_ID)
                    .HasName("NATURE_OF_COMPLAINT_INFO_PK");

                entity.ToTable("NATURE_OF_COMPLAINT_INFO");

                entity.HasIndex(e => e.NATURE_OF_COMPLAINT_CODE, "SYS_C0013572")
                    .IsUnique();

                entity.Property(e => e.NATURE_OF_COMPLAINT_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.NATURE_OF_COMPLAINT_CODE)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.NATURE_OF_COMPLAINT_NAME)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");
            });

            modelBuilder.Entity<NOTIFICATION>(entity =>
            {
                entity.HasKey(e => e.NOTIFICATION_ID)
                    .HasName("SYS_C0013573");

                entity.ToTable("NOTIFICATION");

                entity.Property(e => e.NOTIFICATION_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID)
                    .HasPrecision(9)
                    .HasDefaultValueSql("1");

                entity.Property(e => e.LINK)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.NOTIFICATION_DATE).HasColumnType("DATE");

                entity.Property(e => e.NOTIFICATION_POLICY_ID).HasPrecision(9);

                entity.Property(e => e.NOTIFICATION_TITLE)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UNIT_ID)
                    .HasPrecision(9)
                    .HasDefaultValueSql("1");

                entity.Property(e => e.USER_ID).HasPrecision(9);
            });

            modelBuilder.Entity<NOTIFICATION_CONFIGURATION>(entity =>
            {
                entity.ToTable("NOTIFICATION_CONFIGURATION");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.EMAILS)
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.MENU_ID).HasPrecision(9);

                entity.Property(e => e.SYSTEM_NOTIFICATIONS)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.MENU)
                    .WithMany(p => p.NOTIFICATION_CONFIGURATIONs)
                    .HasForeignKey(d => d.MENU_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0015783");
            });

            modelBuilder.Entity<NOTIFICATION_POLICY>(entity =>
            {
                entity.HasKey(e => e.NOTIFICATION_POLICY_ID)
                    .HasName("SYS_C0013574");

                entity.ToTable("NOTIFICATION_POLICY");

                entity.Property(e => e.NOTIFICATION_POLICY_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.NOTIFICATION_TITLE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UNIT_ID).HasPrecision(9);
            });

            modelBuilder.Entity<NOTIFICATION_VIEW>(entity =>
            {
                entity.ToTable("NOTIFICATION_VIEW");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.NOTIFICATION_ID).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UNIT_ID).HasPrecision(9);

                entity.Property(e => e.USER_ID)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.VIEW_DATE).HasColumnType("DATE");
            });

            modelBuilder.Entity<NOTIFICATION_VIEW_POLICY>(entity =>
            {
                entity.ToTable("NOTIFICATION_VIEW_POLICY");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.NOTIFICATION_POLICY_ID).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UNIT_ID).HasPrecision(9);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.Property(e => e.VIEW_PERMISSION)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<QUALITY_APPROVER>(entity =>
            {
                entity.ToTable("QUALITY_APPROVER");

                entity.HasIndex(e => e.COMPLAINT_NO, "UK1_QUALITY_APPROVAL_REVIEWER")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.INVESTIGATION_ID).HasPrecision(9);

                entity.Property(e => e.REVIEWER_TYPE)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithOne(p => p.QUALITY_APPROVER)
                    .HasForeignKey<QUALITY_APPROVER>(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013809");

                entity.HasOne(d => d.INVESTIGATION)
                    .WithMany(p => p.QUALITY_APPROVERs)
                    .HasForeignKey(d => d.INVESTIGATION_ID)
                    .HasConstraintName("FK_QUALITY_APP_INVST_ID");

                entity.HasOne(d => d.USER)
                    .WithMany(p => p.QUALITY_APPROVERs)
                    .HasForeignKey(d => d.USER_ID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013787");
            });

            modelBuilder.Entity<QUALITY_APROVAL>(entity =>
            {
                entity.ToTable("QUALITY_APROVAL");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMMENTS)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ENTRY_DATE).HasColumnType("DATE");

                entity.Property(e => e.IS_SUBMIT)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.REVIEWED_BY).HasPrecision(9);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.COMPLAINT_NONavigation)
                    .WithMany(p => p.QUALITY_APROVALs)
                    .HasForeignKey(d => d.COMPLAINT_NO)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("SYS_C0013624");

                entity.HasOne(d => d.REVIEWED_BYNavigation)
                    .WithMany(p => p.QUALITY_APROVALs)
                    .HasForeignKey(d => d.REVIEWED_BY)
                    .HasConstraintName("SYS_C0013623");
            });

            modelBuilder.Entity<RAISE_CHANGE>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("RAISE_CHANGE");

                entity.Property(e => e.CHANGE_DATE).HasColumnType("DATE");

                entity.Property(e => e.CHANGE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CHANGING_OBJECT)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PRODUCT_CODE)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.TITLE_OF_CHANGE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.TYPE_OF_CHANGE)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<REPORT_CONFIGURATION>(entity =>
            {
                entity.HasKey(e => e.REPORT_ID)
                    .HasName("REPORT_CONFIGURATION_PK");

                entity.ToTable("REPORT_CONFIGURATION");

                entity.Property(e => e.REPORT_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.HAS_CSV)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.HAS_PDF)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.HAS_PREVIEW)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.MENU_ID).HasPrecision(9);

                entity.Property(e => e.ORDER_BY_SLNO).HasPrecision(9);

                entity.Property(e => e.REPORT_NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.REPORT_TITLE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<REPORT_USER_CONFIGURATION>(entity =>
            {
                entity.ToTable("REPORT_USER_CONFIGURATION");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.CSV_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PDF_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.PREVIEW_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.REPORT_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);
            });

            modelBuilder.Entity<ROLE_INFO>(entity =>
            {
                entity.HasKey(e => e.ROLE_ID)
                    .HasName("PK_ROLE_INFO_ROLE_ID");

                entity.ToTable("ROLE_INFO");

                entity.Property(e => e.ROLE_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ROLE_NAME)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UNIT_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ROLE_MENU_CONFIGURATION>(entity =>
            {
                entity.ToTable("ROLE_MENU_CONFIGURATION");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.ADD_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.CONFIRM_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.DELETE_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.DETAIL_VIEW)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.DOWNLOAD_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.EDIT_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.LIST_VIEW)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.MENU_ID).HasPrecision(9);

                entity.Property(e => e.ROLE_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ROLE_REPORT_CONFIGURATION>(entity =>
            {
                entity.ToTable("ROLE_REPORT_CONFIGURATION");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.CSV_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PDF_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.PREVIEW_PERMISSION)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.REPORT_ID).HasPrecision(9);

                entity.Property(e => e.ROLE_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ROLE_USER_CONFIGURATION>(entity =>
            {
                entity.ToTable("ROLE_USER_CONFIGURATION");

                entity.HasIndex(e => new { e.ROLE_ID, e.USER_ID }, "UNIQUE_ROLE_USER")
                    .IsUnique();

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PERMITE_DATE).HasColumnType("DATE");

                entity.Property(e => e.PERMITTED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ROLE_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);
            });

            modelBuilder.Entity<ROLE_USER_CONFIGURATION_15JAN>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ROLE_USER_CONFIGURATION_15JAN");

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ID).HasPrecision(9);

                entity.Property(e => e.PERMITE_DATE).HasColumnType("DATE");

                entity.Property(e => e.PERMITTED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ROLE_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);
            });

            modelBuilder.Entity<TYPE_OF_CHANGE>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TYPE_OF_CHANGE");

                entity.Property(e => e.ID).HasPrecision(9);

                entity.Property(e => e.NAME)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<USER_ACCESS>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("USER_ACCESS");

                entity.Property(e => e.EMAIL)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_ID)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_NAME)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.SELECT_OPTION)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.SL).HasColumnType("NUMBER");

                entity.Property(e => e.USER_NAME)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.USER_TYPE)
                    .HasMaxLength(1000)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<USER_DEFAULT_PAGE>(entity =>
            {
                entity.ToTable("USER_DEFAULT_PAGE");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.MENU_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);
            });

            modelBuilder.Entity<USER_INFO>(entity =>
            {
                entity.HasKey(e => e.USER_ID)
                    .HasName("PK_USER_INFO_USER_ID");

                entity.ToTable("USER_INFO");

                entity.HasIndex(e => e.USER_NAME, "SYS_C0014262")
                    .IsUnique();

                entity.HasIndex(e => new { e.USER_NAME, e.DEPOT_ID, e.COMPANY_ID }, "UK_USER_INFO")
                    .IsUnique();

                entity.HasIndex(e => e.EMPLOYEE_ID, "UNIQUE_EMP_ID")
                    .IsUnique();

                entity.Property(e => e.USER_ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.DEPARTMENT)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.DEPOT_ID).HasPrecision(9);

                entity.Property(e => e.DESIGNATION)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.EMAIL)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_ID)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UNIQUEACCESSKEY)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.USER_PASSWORD)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.USER_TYPE_ID)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<USER_INFO_BACKUP>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("USER_INFO_BACKUP");

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.DEPARTMENT)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.DEPOT_ID).HasPrecision(9);

                entity.Property(e => e.DESIGNATION)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.EMAIL)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_ID)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UNIQUEACCESSKEY)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.Property(e => e.USER_NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.USER_PASSWORD)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.USER_TYPE_ID)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<USER_INFO_BACKUP_14JAN>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("USER_INFO_BACKUP_14JAN");

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.DEPARTMENT)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.DEPOT_ID).HasPrecision(9);

                entity.Property(e => e.DESIGNATION)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.EMAIL)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_ID)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.EMPLOYEE_NAME)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.STATUS)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UNIQUEACCESSKEY)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.Property(e => e.USER_NAME)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.USER_PASSWORD)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.USER_TYPE_ID)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<USER_LOG>(entity =>
            {
                entity.HasKey(e => e.LOG_ID)
                    .HasName("PK_USER_LOG_LOG_ID");

                entity.ToTable("USER_LOG");

                entity.Property(e => e.LOG_ID)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ACTIVITY_TABLE)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ACTIVITY_TYPE)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.COMPANY_ID).HasPrecision(9);

                entity.Property(e => e.DTL).IsUnicode(false);

                entity.Property(e => e.ENTERED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ENTERED_DATE).HasColumnType("DATE");

                entity.Property(e => e.ENTERED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.LOCATION)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.LOG_DATE).HasColumnType("DATE");

                entity.Property(e => e.PAGE_REF)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.TRANSACTION_ID).HasColumnType("NUMBER(22,9)");

                entity.Property(e => e.UNIT_ID).HasPrecision(9);

                entity.Property(e => e.UPDATED_BY)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UPDATED_DATE).HasColumnType("DATE");

                entity.Property(e => e.UPDATED_TERMINAL)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.USER_ID).HasPrecision(9);

                entity.Property(e => e.USER_TERMINAL)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<USER_TYPE>(entity =>
            {
                entity.ToTable("USER_TYPE");

                entity.Property(e => e.ID)
                    .HasPrecision(9)
                    .ValueGeneratedNever();

                entity.Property(e => e.TYPE_NAME)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VW_CC_STATUS>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_CC_STATUS");

                entity.Property(e => e.CC_RAISE_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SLNO).HasColumnType("NUMBER");

                entity.Property(e => e.STATUS).IsUnicode(false);
            });

            modelBuilder.Entity<VW_COMPLAINT_STATUS>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_COMPLAINT_STATUS");

                entity.Property(e => e.COMPLAINT_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SLNO).HasColumnType("NUMBER");

                entity.Property(e => e.STATUS).IsUnicode(false);
            });

            modelBuilder.Entity<VW_DEVIATION_STATUS>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_DEVIATION_STATUS");

                entity.Property(e => e.DEVIATION_NO)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SLNO).HasColumnType("NUMBER");

                entity.Property(e => e.STATUS).IsUnicode(false);
            });

            modelBuilder.Entity<VW_PRODUCT_INFO>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_PRODUCT_INFO");

                entity.Property(e => e.PACK_SIZE)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.PRODUCT_CODE)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PRODUCT_NAME)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
