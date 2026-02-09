namespace EQMS.Utility.Static
{
    public static class MailContent
    {
        #region Complaint
        public const string COMPLAINT_RAISE_BODY = @"Dear Concern,<br/><br/>
            We hope this email finds you well. We would like to inform you that a new complaint has been raised 
            in the Electronic Quality Management System (EQMS) that you are associated with. <br/><br/>
            Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
            using your credentials to access the complete details of the complaint. You will be able to review, 
            investigate, and respond to the complaint directly within the system. Your prompt attention to this 
            matter is highly appreciated.<br/><br/>
            If you have any questions or need further assistance, please feel free to reach out to the EQMS 
            support team.<br/><br/>
            Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
            Best regards,<br/>
            Electronic Quality Management <br/>";

        public static string ComplaintAssementBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that Assessment of Complaint No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                has been completed in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }

        public static string ComplaintCanceledBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that your complaint investigation( Complaint No –
                <span style=""font-weight: bold;"">" + title + @"</span>)
                has been canceled in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }

        public static string ComplaintReviewBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that Review of Complaint No – 
                <span style=""font-weight: bold;"">" + title + @"</span>
                has been completed in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>
            <p>
                Please log  in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p>"
            ;
        }

        public static string ComplaintReviewReAssessmentBody(string title, string comments)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that Review of Complaint No – " + title + @" has been completed in the Electronic Quality Management System that you are associated with. You need re-assessment the complaint again.
            </p>
            <p>
                Comments from reviewer is:
            </p>
            <p>" + comments + @"</p>
            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p>";
        }

        public static string InvestigationBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that Investigation of Complaint No - 
                <span style=""font-weight: bold;"">" + title + @"</span>
                has been completed in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>
            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p>";
        }

        public static string ReviewInvestigationBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that Review Investigation of Complaint No - 
                <span style=""font-weight: bold;"">" + title + @"</span>
            has been completed in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>
            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p>";
        }

        public static string FunctionalApprovalBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that functional approval of Complaint No - 
                <span style=""font-weight: bold;"">" + title + @"</span>
                has been completed in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>
            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p>";
        }

        public static string CapaResponsible(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a or multiple corrective action or preventive action assigned to you of Complaint No - 
                <span style=""font-weight: bold;"">" + title + @"</span>
                has been completed in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>
            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p>";
        }
        public static string CapaStatusUpdate(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a Complaint has been approved. You need to update the CA-PA Status of Complaint No - 
                <span style=""font-weight: bold;"">" + title + @"</span>
                has been completed in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>
            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the complaint. You will be able to review, investigate, and respond to the complaint directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p>";
        }

        #endregion


        #region Change Control
        public static string CC_RaiseBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a new Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) has been raised in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        } 
        public static string CC_ReviewBackBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) has been returned to you for further information in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        public static string CC_ReviewRejectBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a Change control request has been canceled (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        
        public static string CC_ReviewForwardBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a new Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) has been raised and reviewed in the Electronic Quality Management System that you are associated with.&nbsp; You need to assess the impact of this change.
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        public static string CC_ImpactAssessmentCompleteBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that all impact assessment has been completed for the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp; You need to assess the impact of this change.
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        public static string CC_ChangePlanCompleteBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a change plan has been completed for the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp; We need functional approval from you.
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }

        public static string CC_ReviseChangePlanBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that you need to revise the change plan of the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        public static string CC_QualityApprovalBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a quality approval is needed for the change plan of the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }

        public static string CC_ImplementationApprovalBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a implementation need to be approved of the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        public static string CC_ImplementationBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a quality approval is finished for the change plan of the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        public static string CC_ImplementationReviewBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that the implementation need to review for the change plan of the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }

        public static string CC_CloseBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that quality review has been done for the change plan of the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp;
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }


        public static string CC_ResponsibleBody(string title)
        {
            return @"<p>
                Dear Concern,
            </p>
            <p>
                We hope this email finds you well. We would like to inform you that a quality approval is finished for the change plan of the Change control request (CC Record No –
                <span style=""font-weight: bold;"">" + title + @"</span>
                ) in the Electronic Quality Management System that you are associated with.&nbsp; You are responsible for an action or more in that plan.
            </p>

            <p>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system using your credentials to access the complete details of the change request. You will be able to review, assess impact, plan and respond to the change request directly within the system. Your prompt attention to this matter is highly appreciated.
            </p>
            <p>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS support team.
            </p>
            <p>
                Thank you for your commitment to maintaining quality standards within our organization.
            </p>
            <p>
                Best regards,
            </p>
            <p>
                Electronic Quality Management System
            </p> ";
        }
        #endregion


        #region Deviation

        public static string RaisedDeviationDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that there has been raised a new deviation with Deviation No – <span style=""font-weight: bold;"">" + title + @"</span>  in the Electronic Quality Management System that you are associated with. Please take Immediate Action for the deviation . <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }

        public static string ImmediateActionDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Immediate Action of Deviation No – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management System that you are associated with. Please provide Initial Assessment for the deviation . <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string InitialAssessmentDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Initial Assessment for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide Investigation & CAPA for the deviation . <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string QAEvaluationDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that QA Evaluation for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide Outcome of Investigation for the deviation.
                <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the codeviationmplaint. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }

        public static string CapaImplementationDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that CAPA Implementation details for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been provided in the Electronic Quality Management 
                System that you are associated with. Please provide the Final Outcome by QA for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }

        public static string QAFinalApprovalDV(string deviationNo)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that SFinal Approval by QA has been done for a Deviation (Deviation No: " + deviationNo + @") and it has been closed
                in the Electronic Quality Management System (EQMS) that you are associated with. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }

        public static string CAPAImplementationRejection(string deviationNo)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that CAPA Implementation has been rejected for a Deviation (Deviation No: " + deviationNo + @")
                in the Electronic Quality Management System (EQMS) that you are associated with. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }

        public static string CapaInvestigation(string title)
        {
            return @"Dear Concern,<br/><br/>
                 We hope this email finds you well. We would like to inform you that you have been assigned for CAPA Investigation for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> in the Electronic Quality Management 
                System that you are associated with. Please take necessary steps for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string CapaExecution(string title)
        {
            return @"Dear Concern,<br/><br/>
                 We hope this email finds you well. We would like to inform you that CAPA Execution for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide QA Final Review for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string RootCauseAnalysisDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Root Cause Analysis for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide Impact Assessment for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string ImpactAssessmentDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Impact Assessment for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide CAPA Action Plan for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string CapaActionPlanDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that CAPA Action Plan for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide Review of Investigation & proposed CAPA by HODs for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string DV_Func_Approval(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that you have been assigned as Function Approver for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> in the Electronic Quality Management 
                System that you are associated with. Please provide Functional Approval for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string DV_Qua_Approval(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that you have been assigned as Quality Approver for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> in the Electronic Quality Management 
                System that you are associated with. Please provide Quality Approval for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string RI_HODsDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Review of Investigation & proposed CAPA by HODs for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide the Review of Investigation & proposed CAPA by Head Of Plant for the deviation.<br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string DV_CAPA_REJECTED_Func(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Functional Approval for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been rejected in the Electronic Quality Management 
                System that you are associated with. Please Reinvestigate CAPA for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }

        public static string DV_CAPA_REJECTED_QA(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Quality Approval for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been rejected in the Electronic Quality Management 
                System that you are associated with. Please Reinvestigate CAPA for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }

        public static string DV_Functional_Approval(string title)  
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Functional Approval for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide Approval By QA for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string DV_Quality_Approval(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that Quality Approval for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please take necessary steps for CAPA Execution for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        public static string QAAPPROVALDV(string title)
        {
            return @"Dear Concern,<br/><br/>
                We hope this email finds you well. We would like to inform you that QA Approval for Deviation No
                – <span style=""font-weight: bold;"">" + title + @"</span> has been completed in the Electronic Quality Management 
                System that you are associated with. Please provide CAPA Implementation details for the deviation. <br/><br/>
                Please log in (<a href='http://103.147.56.105:90'>http://103.147.56.105:90</a>) to the EQMS system  
                using your credentials to access the complete details of the deviation. You will be able to review, 
                investigate, and respond to the deviation directly within the system. Your prompt attention to this 
                matter is highly appreciated.<br/><br/>
                If you have any questions or need further assistance, please feel free to reach out to the EQMS 
                support team.<br/><br/>
                Thank you for your commitment to maintaining quality standards within our organization.<br/><br/><br/>
                Best regards,<br/>
                Electronic Quality Management <br/>";
        }
        #endregion
    }
}
