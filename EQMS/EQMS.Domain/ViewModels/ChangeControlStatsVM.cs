using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.ViewModels
{
    public class ChangeControlStatsVM
    {
        public int RaiseSubmit { get; set; }
        public int RaiseDraft { get; set; }
        public int ReviewPending { get; set; }
        public int ReviewDraft { get; set; }
        public int ReviewSubmit { get; set; }
        public int ImpactAssessmentSubmit { get; set; }
        public int ImpactAssessmentDraft { get; set; }
        public int ImpactAssessmentPending { get; set; }
        public int ChangePlanPending { get; set; }
        public int ChangePlanDraft { get; set; }
        public int ChangePlanSubmit { get; set; }
        public int CCPlanFuncApprovalSubmit { get; set; }
        public int CCPlanFuncApprovalDraft { get; set; }
        public int CCPlanFuncApprovalPending { get; set; }
        public int CCPlanQaApprovalPending { get; set; }
        public int CCPlanQaApprovalDraft { get; set; }
        public int CCPlanQaApprovalSubmit { get; set; }
        public int ImplementationSubmit { get; set; }
        public int ImplementationDraft { get; set; }
        public int ImplementationPending { get; set; }
        public int ImplementationApprovalPending { get; set; }
        public int ImplementationApprovalDraft { get; set; }
        public int ImplementationApprovalSubmit { get; set; }
    }
}
