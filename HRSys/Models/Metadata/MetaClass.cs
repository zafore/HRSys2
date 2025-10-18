using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRSys.Models
{
    [MetadataType(typeof(MachineMetaData))]
    public partial class Machine
    {


    }
    public class MachineMetaData
    {



        [Display(Name = "Machin eNumber")]
        public int MachineNumber { get; set; }
        [Display(Name = "Machine Name")]
        public string MachineName { get; set; }
        [Display(Name = "عنوان الشبكة")]
        public string MachineIP { get; set; }
        [Display(Name = "رقم المنفذ")]
        public int Port { get; set; }
        [Display(Name = "موقع الجهاز")]
        public string Location { get; set; }
        [Display(Name = "حالة عمل الجهاز")]
        public bool MachineActive { get; set; }
    }

    [MetadataType(typeof(EmployesMetaData))]
    public partial class Employe
    {

        public IEnumerable<HttpPostedFileBase> files { get; set; }
    }
    public class EmployesMetaData
    {
        [Display(Name = "Arabic Name")]
        public string Arabic_Name { get; set; }
        [Display(Name = "First Name (AR)")]
        public string FNameAr { get; set; }
        [Display(Name = "Middle Name (AR)")]
        public string MNameAr { get; set; }
        [Display(Name = "Last Name (AR)")]
        public string LNameAr { get; set; }
        [Display(Name = "Emp Id")]
        public int Employe_Id { get; set; }
        [Display(Name = "First Name (EN)")]
        public string FIRSTNAME { get; set; }
        [Display(Name = "Middle Name (EN)")]
        public string MIDDLENAME { get; set; }
        [Display(Name = "Last Name (EN)")]
        public string LASTNAME { get; set; }
        [Display(Name = "Address")]
        public string ADDRESS { get; set; }
        [Display(Name = "TELEPHONE")]
        public string TELEPHONE { get; set; }
        [Display(Name = "Email Address")]
        public string EMAILADDRESS { get; set; }
        [Display(Name = "Birth Date")]
        public Nullable<System.DateTime> BIRTHDATE { get; set; }
        public Nullable<System.DateTime> CRDATE { get; set; }
        public Nullable<int> UserId { get; set; }
        [Display(Name = "Blood Type")]
        public Nullable<int> BLOODTYPEID { get; set; }
        [Display(Name = "Photo")]
        public string PHOTO { get; set; }
        [Display(Name = "ID No.")]
        public string MINISTRYCARDNO { get; set; }
        [Display(Name = "ID Type")]
        public Nullable<int> MINISTRYCARDTYPE_Id { get; set; }
        [Display(Name = "Employee No.")]
        public string EMPLOYEE_NO { get; set; }
        [Display(Name = "Company")]
        public Nullable<int> CompId { get; set; }
        [Display(Name = "Expiry Date")]
        public Nullable<System.DateTime> MINISTRYCARDNO_Expire { get; set; }
        [Display(Name = "Nationality")]
        public Nullable<int> Nationality_Id { get; set; }
        [Display(Name = "Id From")]
        public string MINISTRYCARDNO_From { get; set; }
        [Display(Name = "Full Name")]
        public string Relative_Person_One_Name { get; set; }
        [Display(Name = "Full Name")]
        public string Relative_Person_Two_Name { get; set; }
        [Display(Name = "Phone No")]
        public string Relative_Person_One_Tel { get; set; }
        [Display(Name = "Phone No")]
        public string Relative_Person_Two_Tel { get; set; }
        [Display(Name = "Relationship")]
        public string RelationOne { get; set; }
        [Display(Name = "Relationship")]
        public string RelationTwo { get; set; }
        [Display(Name = "Gender")]
        public Nullable<int> GENDER_ID { get; set; }
        [Display(Name = "Joining Date")]
        public DateTime EMPLOYMENT_DATE { get; set; }
        [Display(Name = "Card Exp. Date")]
        public DateTime Identity_Card_End_Date { get; set; }
        [Display(Name = "Expiry Date")]
        public DateTime Passport_End_Date { get; set; }
        [Display(Name = "Passport No.")]
        public string Passport_No { get; set; }
        [Display(Name = "Religion")]
        public int Religion_Id { get; set; }
        [Display(Name = "Marital Status")]
        public int Social_status_Id { get; set; }

        [Display(Name = "GOSI No.")]
        public string GOSINo { get; set; }

        [Display(Name = "Health Insurance")]
        public string HealthInsurance { get; set; }
        [Display(Name = "National Address")]
        public string NationalAddress { get; set; }
        [Display(Name = "Mobile No.")]
        public string Mobile { get; set; }
        [Display(Name = "Grade")]
        public int GradeId { get; set; }
        


    }
 
        [MetadataType(typeof(GENDERMeta))]
    public partial class GENDER
    {


    }
    public class GENDERMeta
    {
        [Display(Name = "GENDER")]
        public int GENDER_ID { get; set; }
        [Display(Name = "GENDER")]
        public string GENDER_Name_ar { get; set; }
                [Display(Name = "GENDER")]
        public string GENDER_Name { get; set; }
    }


    [MetadataType(typeof(LEAVE_TYPEMeta))]
    public partial class LEAVE_TYPE
    {


    }
    public class LEAVE_TYPEMeta
    {
        [Display(Name = "Leave Type")]
        public int LEAVE_TYPE_ID { get; set; }
        [Display(Name = "Leave Type")]
        public string LEAVE_TYPE_NAME { get; set; }
        [Display(Name = "Is Paid")]
        public Nullable<bool> LEAVE_PAID { get; set; }
        [Display(Name = "Duration Days")]
        public Nullable<int> LEAVE_DURATION_DAYS { get; set; }
        public Nullable<System.DateTime> Cr_Date { get; set; }
        public string Cr_UserId { get; set; }
    }

    [MetadataType(typeof(DEDUCTION_MASTMeta))]
    public partial class DEDUCTION_MAST
    {


    }
    public class DEDUCTION_MASTMeta
    {
        [Display(Name = "Deduction Type")]
        public int DEDUCTION_MAST_Id { get; set; }
        [Display(Name = "Deduction Type")]
        public string DEDUCTION_MAST_NAME { get; set; }
        [Display(Name = "Deduction Desc")]
        public string DEDUCTION_MAST_DESC { get; set; }
        [Display(Name = "Deduction Status")]
        public bool DEDUCTION_MAST_STATUS_ID { get; set; }
        [Display(Name = "Created User")]
        public string Cr_UserId { get; set; }
        [Display(Name = "Created Date")]
        public Nullable<System.DateTime> Cr_Date { get; set; }
    }
        [MetadataType(typeof(LEAVE_PROCESSMeta))]
    public partial class LEAVE_PROCESS
    {


    }
    public class LEAVE_PROCESSMeta
    {
        [Display(Name = "LEAVE PROCESS")]
        public int LEAVE_PROCESS_ID { get; set; }
        [Display(Name = "Emp Id")]
        public int EMPID { get; set; }
        [Display(Name = "Leave Start Date")]
        public System.DateTime START_DATE { get; set; }
        [Display(Name = "Leave End Date")]
        public Nullable<System.DateTime> END_DATE { get; set; }
        [Display(Name = "Created User")]
        public string CR_USERID { get; set; }
        [Display(Name = "Date Applied")]
        public Nullable<System.DateTime> CR_DATE { get; set; }
        [Display(Name = "Status")]
        public Nullable<bool> Is_Return { get; set; }
        [Display(Name = "Resumption Date")]
        public Nullable<System.DateTime> Return_Date { get; set; }
        [Display(Name = "Return Cr User")]
        public string Return_UserId { get; set; }
        [Display(Name = "Leave End Date")]
        public Nullable<System.DateTime> Return_Cr_Date { get; set; }
        [Display(Name = "Return Note")]
        public string Return_Note { get; set; }
        [Display(Name = "Leave Note")]
        public string LEAVE_Note { get; set; }
        [Display(Name = "No. of Days")]
        public Nullable<int> LEAVE_Dayes { get; set; }
        [Display(Name = "Worthy Days")]
        public Nullable<int> Worthy_Days { get; set; }
        [Display(Name = "Remaining Days")]
        public Nullable<int> Remaining_Days { get; set; }
        [Display(Name = "Leave Type")]
        public Nullable<int> LEAVE_TYPE_ID { get; set; }
        
    }

    
    [MetadataType(typeof(Emp_DEDUCTIONMeta))]
    public partial class Emp_DEDUCTION
    {
        [Display(Name = "DEDUCTION Type")]
        public bool DEDUCTIONType { get; set; }
        public DateTime? DEDUCTIONForMonth { get; set; }

    }
    public class Emp_DEDUCTIONMeta
    {
        [Display(Name = "Deduction Amount")]
        public int DEDUCTION_AMOUNT_ID { get; set; }
        [Display(Name = "Empolyee")]
        public int EMPID { get; set; }
        [Display(Name = "Deduction Type")]
        public int DEDUCTION_MAST_Id { get; set; }
        [Display(Name = "In Use")]
        public bool IS_USED { get; set; }
        [Display(Name = "Created Date")]
        public System.DateTime CR_DATE { get; set; }
        [Display(Name = "Created User")]
        public string CR_USERID { get; set; }
        [Display(Name = "Deduction Amount")]
        public decimal DED_AMOUNT { get; set; }

    }
    [MetadataType(typeof(JOB_DESCRIPTIONMeta))]
    public partial class JOB_DESCRIPTION
    {


    }
    public class JOB_DESCRIPTIONMeta
    {
        [Display(Name = "Job Title")]
        public int JOB_DESCRIPTION_ID { get; set; }
        [Display(Name = "Job Title")]
        public string JOB_TITLE { get; set; }
        [Display(Name = "Job Title")]
        public string JOB_DESCRIPTION1 { get; set; }
        [Display(Name = "Created Date")]
        public Nullable<System.DateTime> CR_DATE { get; set; }
        [Display(Name = "Created Date")]
        public string CR_USERID { get; set; }
        public Nullable<System.DateTime> UPDATE_DATE { get; set; }
        public Nullable<int> UPDATE_USER { get; set; }
        [Display(Name = "Is Head of")]
        public Nullable<bool> HEAD_OF_OFFICE { get; set; }
    }

    [MetadataType(typeof(EMPLOYEMENTMeta))]
    public partial class EMPLOYEMENT
    {


    }
    public class EMPLOYEMENTMeta
    {
        [Display(Name = "Employement Id")]
        public int EMPLOYEMENT_ID { get; set; }
        [Display(Name = "created date")]
        public Nullable<System.DateTime> CR_DATE { get; set; }
        [Display(Name = "Created User")]
        public string CR_USERID { get; set; }
        [Display(Name = "In Use")]
        public Nullable<bool> IS_USED { get; set; }
        [Display(Name = "Employement Status")]
        public Nullable<int> EMPLOYMENT_STATUS_ID { get; set; }
        [Display(Name = "Joining Date")]
        public Nullable<System.DateTime> EMPLOYMENT_DATE { get; set; }
        [Display(Name = "Department")]
        public Nullable<int> DEPT_ID { get; set; }
    }

    [MetadataType(typeof(LEVEL_PRIVILEGESMeta))]
    public partial class LEVEL_PRIVILEGES
    {


    }
    public class LEVEL_PRIVILEGESMeta
    {
        [Display(Name = "Privilege")]
        public int PRIVILEGE_ID { get; set; }
        [Display(Name = "Privilege")]
        public string PRIVILEGE_NAME { get; set; }
    }

    [MetadataType(typeof(Emp_Privilege_MasterMeta))]
    public partial class Emp_Privilege_Master
    {


    }
    public class Emp_Privilege_MasterMeta
    {
        [Display(Name = "Privilege")]
        public int PRIVILEGE_ID { get; set; }
        [Display(Name = "Privilege")]
        public int Emp_Privilege_Id { get; set; }
        [Display(Name = "Emplyee")]
        public int EMPID { get; set; }
        [Display(Name = "Amount")]
        public decimal Privilege_AMOUNT { get; set; }
        [Display(Name = "Date")]
        public System.DateTime Cr_Date { get; set; }
        [Display(Name = "In Use")]
        public bool Emp_Privilege_InUse { get; set; }
        [Display(Name = "User")]
        public string Cr_UserId { get; set; }

    }
    
    [MetadataType(typeof(Archives_masterMeta))]
    public partial class Archives_master
    {


    }
    public class Archives_masterMeta
    {
        [Display(Name = "Archives Name")]
        public int Archives_master_Id { get; set; }
        [Display(Name = "Archives Name")]
        public string Archives_master_Name { get; set; }
        [Display(Name = "Archives Note")]
        public string Archives_master_Note { get; set; }
        [Display(Name = "Department")]
        public int Department_Id { get; set; }
        [Display(Name = "User")]
        public string Cr_UserId { get; set; }
        [Display(Name = "Date")]
        public System.DateTime Cr_Date { get; set; }
        [Display(Name = "Is Active")]
        public Nullable<bool> Archives_master_Active { get; set; }
        [Display(Name = "update user")]
        public string Up_UserId { get; set; }
        [Display(Name = "update Date")]
        public Nullable<System.DateTime> up_Date { get; set; }
    }
    [MetadataType(typeof(Employe_Info_AttachMeta))]
    public partial class Employe_Info_Attach
    {


    }
    public class Employe_Info_AttachMeta
    {
        [Display(Name = "Attached")]
        public int Employe_Info_Attach_Id { get; set; }
        [Display(Name = "Employee")]
        public int Employe_Id { get; set; }
        [Display(Name = "File Name")]
        public string Attach_Name { get; set; }
        [Display(Name = "Attached File")]
        public string Attach_Path { get; set; }
        [Display(Name = "Notes")]
        public string Note { get; set; }
        [Display(Name = "User")]
        public int Cr_EmpId { get; set; }
        [Display(Name = "Date Added")]
        public System.DateTime Cr_Date { get; set; }
        public Nullable<int> Up_EmpId { get; set; }
        public Nullable<System.DateTime> Up_Date { get; set; }
        [Display(Name = "Attachment Type")]
        public Nullable<int> AttachTypeId { get; set; }
    }

        [MetadataType(typeof(Application_Requirement_DetailsMeta))]
    public partial class Application_Requirement_Details
    {


    }
    public class Application_Requirement_DetailsMeta
    {
        [Display(Name = "List Data")]
        public int Application_Req_Details_Id { get; set; }
        [Display(Name = "List Data")]
        public int Application_Requirement_Id { get; set; }
        [Display(Name = "List Data")]
        public string App_Req_D_Value { get; set; }
        [Display(Name = "Is Active")]
        public bool Application_Req_Details_In_Use { get; set; }
        public System.DateTime Cr_Date { get; set; }
        public int Cr_Emp_Id { get; set; }
        public Nullable<System.DateTime> Up_Date { get; set; }
        public Nullable<int> Up_Emp_Id { get; set; }
    }
    
   [MetadataType(typeof(Application_RequirementMeta))]
    public partial class Application_Requirement
    {


    }
    public class Application_RequirementMeta
    {
        [Display(Name = "App Requirement")]
        public int Application_Requirement_Id { get; set; }
        [Display(Name = "App")]
        public Nullable<int> Application_Id { get; set; }
        [Display(Name = "Archive Id")]
        public Nullable<int> Archives_master_Id { get; set; }
        [Display(Name = "Requirement Name")]
        public string Column_Name_Value { get; set; }
        [Display(Name = "Tool")]
        public int Tools_Id { get; set; }
        [Display(Name = "Is Required")]
        public bool Is_Required { get; set; }
        [Display(Name = "Share Table")]
        public Nullable<int> Shared_Table_Id { get; set; }
        [Display(Name = "In Use")]
        public bool Application_Requirement_In_Use { get; set; }
        [Display(Name = "Date")]
        public System.DateTime Cr_Date { get; set; }
        public int Cr_Emp_Id { get; set; }
        public Nullable<System.DateTime> Up_Date { get; set; }
        public Nullable<int> Up_Emp_Id { get; set; }
        [Display(Name = "Is Active")]
        public Nullable<bool> In_Start { get; set; }
        [Display(Name = "Level")]
        public Nullable<int> Application_Level_Id { get; set; }
    }
 

        [MetadataType(typeof(NationalityMeta))]
    public partial class Nationality
    {


    }
    public class NationalityMeta
    {
        //[Display(Name = "Nationality")]
        //public string Nationality_Name { get; set; }
    }
    [MetadataType(typeof(BanksMeta))]
    public partial class BANK
    {


    }
    public class BanksMeta
    {
        [Display(Name = "Bank")]
        public int BANK_ID { get; set; }
        [Display(Name = "Bank Name")]
        public string BANK_NAME { get; set; }
     
    }

    [MetadataType(typeof(EMP_BANK_ACCOUNTMeta))]
    public partial class EMP_BANK_ACCOUNT
    {


    }
    public class EMP_BANK_ACCOUNTMeta
    {
        [Display(Name = "Bank Account")]
        public int EMP_BANK_ACCOUNT_ID { get; set; }
        [Display(Name = "Employe")]
        public Nullable<int> EMPID { get; set; }
        [Display(Name = "Bank Name")]
        public Nullable<int> BANK_ID { get; set; }
        [Display(Name = "Is Valid")]
        public Nullable<bool> IS_VALID { get; set; }
        [Display(Name = "Date")]
        public Nullable<System.DateTime> CR_DATE { get; set; }
        public string CR_USERID { get; set; }
        public Nullable<System.DateTime> UP_DATE { get; set; }
        public string UP_USERID { get; set; }
        [Display(Name = "Account No.")]
        public string EMP_ACCOUNT_NO { get; set; }
        [Display(Name = "IBAN")]
        public string Emp_IBAN { get; set; }
        
    }
    [MetadataType(typeof(Family_MembersData))]
    public partial class Family_Members
    {


    }
    public class Family_MembersData
    {
        [Display(Name = "Family Member")]
        public int Family_member_Id { get; set; }
        [Display(Name = "Full Name")]
        public string FullName { get; set; }
        public int EMPID { get; set; }
        [Display(Name = "ID No.")]
        public string IdCardNo { get; set; }
        [Display(Name = "Birth Date")]
        public string Birth_Date { get; set; }
        [Display(Name = "Gender")]
        public string GenderId { get; set; }
   
        [Display(Name = "ID Expiry Date")]
        public int ID_Expiry_Date { get; set; }


        [Display(Name = "Relationship")]
        public int Relative_TypeId { get; set; }
        [Display(Name = "Id/Iqama Attach")]
        public string MemberAttach { get; set; }

        [Display(Name = "Passport No.")]
        public string PassportNo { get; set; }
        [Display(Name = "Passport Attach")]
        public string PassportAttach { get; set; }

    }
    [MetadataType(typeof(Pr_Search_EmpData))]
    public partial class Pr_Search_Emp_Result
    {


    }
    public class Pr_Search_EmpData
    {
    
        
        [Display(Name = "Emp Id")]
        public int EMPID { get; set; }
        [Display(Name = "First Name")]
        public string FIRSTNAME { get; set; }
        [Display(Name = "Middle Name")]
        public string MIDDLENAME { get; set; }
        [Display(Name = "Last Name")]
        public string LASTNAME { get; set; }
        //[Display(Name = "Address")]
        //public string ADDRESS { get; set; }
        [Display(Name = "TELEPHONE")]
        public string TELEPHONE { get; set; }
        [Display(Name = "Email Address")]
        public string EMAILADDRESS { get; set; }
        [Display(Name = "Birth Date")]
        public Nullable<System.DateTime> BIRTHDATE { get; set; }
        public Nullable<System.DateTime> CRDATE { get; set; }
        public Nullable<int> UserId { get; set; }
        [Display(Name = "Blood Type")]
        public Nullable<int> BLOODTYPEID { get; set; }
        [Display(Name = "Photo")]
        public string PHOTO { get; set; }
        [Display(Name = "ID/Iqama")]
        public string MINISTRYCARDNO { get; set; }
        [Display(Name = "ID Type")]
        public Nullable<int> MINISTRYCARDTYPE_Id { get; set; }
        [Display(Name = "Employee No.")]
        public string EMPLOYEE_NO { get; set; }
        [Display(Name = "Company")]
        public Nullable<int> CompId { get; set; }
        [Display(Name = "ID Expired Date")]
        public Nullable<System.DateTime> MINISTRYCARDNO_Expire { get; set; }
        [Display(Name = "Nationality")]
        public Nullable<int> Nationality_Id { get; set; }
        [Display(Name = "ID From")]
        public string MINISTRYCARDNO_From { get; set; }
        [Display(Name = "Relative Person one")]
        public string Relative_Person_One_Name { get; set; }
        [Display(Name = "Relative Person two ")]
        public string Relative_Person_Two_Name { get; set; }
        [Display(Name = "Relative Person one Mobile ")]
        public string Relative_Person_One_Tel { get; set; }
        [Display(Name = "Relative Person two Mobile  ")]
        public string Relative_Person_Two_Tel { get; set; }
        [Display(Name = "Gender")]
        public Nullable<int> GENDER_ID { get; set; }
        [Display(Name = "EMPLOYEMENT ID")]
        public Nullable<int> EMPLOYEMENT_ID { get; set; }
        [Display(Name = "Aco")]
        public Nullable<int> ACNO { get; set; }
        [Display(Name = "Status")]
        public Nullable<bool> IS_USED { get; set; }
        [Display(Name = "EMPLOYMENT STATUS")]
        public Nullable<int> EMPLOYMENT_STATUS_ID { get; set; }
        [Display(Name = "JOB DESCRIPTION ID")]
        public Nullable<int> JOB_DESCRIPTION_ID { get; set; }
        [Display(Name = "Joining Date")]
        public Nullable<System.DateTime> EMPLOYMENT_DATE { get; set; }
        [Display(Name = "DEPT_ID")]
        public Nullable<int> DEPT_ID { get; set; }
        [Display(Name = "Business Unit")]
        public Nullable<int> DIVISIONID { get; set; }
        [Display(Name = "Department")]
        public string DEPT_NAME { get; set; }
        [Display(Name = "Blood")]
        public string BLOODTYPE { get; set; }
        [Display(Name = "Gender")]
        public string GENDER_Name_ar { get; set; }
        [Display(Name = "Gender")]
        public string GENDER_Name { get; set; }
        [Display(Name = "Status")]
        public string EMPSTATUSNAME { get; set; }
        [Display(Name = "Nationality")]
        public string Nationality_Name { get; set; }
        [Display(Name = "ID Type")]
        public string MINISTRYCARDTYPE_Name { get; set; }
        [Display(Name = "Job Title")]
        public string JOB_TITLE { get; set; }
        [Display(Name = "Job Title")]
        public string JOB_DESCRIPTION { get; set; }
        [Display(Name = "Head of Office")]
        public Nullable<bool> HEAD_OF_OFFICE { get; set; }
        [Display(Name = "Age")]
        public Nullable<decimal> age { get; set; }




    }
    
         [MetadataType(typeof(CovenantMasterMetaData))]
    public partial class CovenantMaster
    {


    }
    public class CovenantMasterMetaData
    {
        [Display(Name = "Asset")]
        public int CovenantMasterId { get; set; }
        [Display(Name = "Asset Type")]
        public int CovenantTypeId { get; set; }
        [Display(Name = "Asset Description")]
        public string CovenantName { get; set; }
        [Display(Name = "Date Given to Employee")]
        public System.DateTime ReceivedDate { get; set; }
        [Display(Name = "Date Returned to Company")]
        public Nullable<System.DateTime> ReturnDate { get; set; }
        [Display(Name = "Return")]
        public Nullable<bool> IsReturn { get; set; }
        [Display(Name = "Item Value")]
        public Nullable<decimal> Cashvalue { get; set; }
        [Display(Name = "Item Count")]
        public Nullable<int> ItemCount { get; set; }
        [Display(Name = "Employee")]
        public Nullable<int> CovenantToEmp { get; set; }
        [Display(Name = "Date")]
        public Nullable<System.DateTime> CrDate { get; set; }
        [Display(Name = "User")]
        public Nullable<int> CrEmpId { get; set; }
        [Display(Name = "Note")]
        public string CovenantNote { get; set; }
        [Display(Name = "Return Note")]
        public string ReturnNote { get; set; }
        [Display(Name = "Serial No.")]
        public string ItemSerialNo { get; set; }
        [Display(Name = "Currency")]
        public Nullable<int> CURRENCY_ID { get; set; }
        [Display(Name = "Request No.")]
        public Nullable<int> RequestId { get; set; }

        [Display(Name = "Asset Code")]
        public string CovenantMasterCode { get; set; }
    }
    [MetadataType(typeof(ReligionMetaData))]
    public partial class Religion
    {


    }
    public class ReligionMetaData
    {
        //[Display(Name = "Religion")]
        //public int Religion_Id { get; set; }
        //[Display(Name = "Religion")]
        //public string Religion_Name { get; set; }
    }

    [MetadataType(typeof(Social_statusMetaData))]
    public partial class Social_status
    {


    }
    public class Social_statusMetaData
    {
        [Display(Name = "Marital Status")]
        public int Social_status_Id { get; set; }
        [Display(Name = "Marital Status")]
        public string Social_status_Name { get; set; }
    }



    [MetadataType(typeof(FnEmpInfoEmpIdData))]
    public partial class FnEmpInfoEmpId_Result
    {
        public List<Emp_Privilege_Master> EmpPrivilegeMaster { get; set; }

    }
    public partial class FnEmpInfoEmpIdData
    {
        public Nullable<int> Employe_Id { get; set; }
        public string FIRSTNAME { get; set; }
        public string MIDDLENAME { get; set; }
        public string LASTNAME { get; set; }
        public string TELEPHONE { get; set; }
        public string EMAILADDRESS { get; set; }
        public Nullable<System.DateTime> BIRTHDATE { get; set; }
        public Nullable<System.DateTime> CRDATE { get; set; }
        public string UserId { get; set; }
        public Nullable<int> BLOODTYPEID { get; set; }
        public string PHOTO { get; set; }
        public string MINISTRYCARDNO { get; set; }
        public Nullable<int> MINISTRYCARDTYPE_Id { get; set; }
        public string EMPLOYEE_NO { get; set; }
        public Nullable<int> CompId { get; set; }
        public Nullable<System.DateTime> MINISTRYCARDNO_Expire { get; set; }
        public string MINISTRYCARDNO_From { get; set; }
        public Nullable<int> Nationality_Id { get; set; }
        public string Relative_Person_One_Name { get; set; }
        public string Relative_Person_Two_Name { get; set; }
        public string Relative_Person_One_Tel { get; set; }
        public string Relative_Person_Two_Tel { get; set; }
        public Nullable<int> GENDER_ID { get; set; }
        public Nullable<int> EMPLOYEMENT_ID { get; set; }
        public string ACNO { get; set; }
        public Nullable<bool> IS_USED { get; set; }
        public Nullable<int> EMPLOYMENT_STATUS_ID { get; set; }
        public Nullable<int> JOB_DESCRIPTION_ID { get; set; }
        public Nullable<System.DateTime> EMPLOYMENT_DATE { get; set; }
        public Nullable<int> Department_Id { get; set; }
        public Nullable<int> DIVISIONID { get; set; }
        public string DEPT_NAME { get; set; }
        public string BLOODTYPE { get; set; }
        public string GENDER_Name_ar { get; set; }
        public string GENDER_Name { get; set; }
        public string EMPSTATUSNAME { get; set; }
        public string Nationality_Name { get; set; }
        public string MINISTRYCARDTYPE_Name { get; set; }
        public string JOB_TITLE { get; set; }
        public string JOB_DESCRIPTION { get; set; }
        public Nullable<bool> HEAD_OF_OFFICE { get; set; }
        public Nullable<int> age { get; set; }
        public string Mobile { get; set; }
    }
    [MetadataType(typeof(COMPANYPROFILEMetaData))]
    public partial class COMPANYPROFILE
    {


    }
    public class COMPANYPROFILEMetaData
    {
        [Display(Name = "Company")]
        public int COMPID { get; set; }
        [Display(Name = "Company")]
        public string COMPNAME { get; set; }
        [Display(Name = "Company code")]
        public string COMPCITCODE { get; set; }
        [Display(Name = "Company Email")]
        public string COMPEMAIL { get; set; }
        public string COMPFAX { get; set; }
        public string COMPTEL1 { get; set; }
        public string COMPTEL2 { get; set; }
        public string COMPFACEBOOK { get; set; }
        public string COMPTWITTER { get; set; }
        public string COMPCONTACT { get; set; }
        [Display(Name = "Company Status")]
        public Nullable<bool> COMPISACTIVE { get; set; }
        public Nullable<System.DateTime> COMPCRE_DATE { get; set; }
        public string COMPADDRESS { get; set; }
        public Nullable<int> USERID { get; set; }
    }
    [MetadataType(typeof(ShiftMetaData))]
    public partial class Shift
    {


    }
    public class ShiftMetaData
    {
        [Display(Name = "الدوام")]
        public string Shift_Name { get; set; }
        [Display(Name = "خروج في اليوم التالي")]
        public Nullable<bool> NextDayLogout { get; set; }
        [Display(Name = "بيان")]
        public string Shift_Note { get; set; }
        [Display(Name = "حالة الدوام")]
        public bool Shift_InUse { get; set; }
        [Display(Name = "تاريخ الادخال")]
        public System.DateTime Shift_Cr_Date { get; set; }




    }

    [MetadataType(typeof(Pr_New_Shift_DetailsMetaData))]
    public partial class Pr_New_Shift_Details_Result
    {


    }
    public class Pr_New_Shift_DetailsMetaData
    {

        [Display(Name = "اليوم ")]
        public string DayNameAr { get; set; }
        [Display(Name = " عدد الساعات")]
        public Nullable<int> Shift_hours { get; set; }
        [Display(Name = " رقم الفترة")]
        public Nullable<int> Shift_Parts { get; set; }
        [Display(Name = "بداية زمن السماح")]
        public Nullable<System.TimeSpan> Start_Allow_Time { get; set; }
        [Display(Name = "ناية زمن السماح")]
        public Nullable<System.TimeSpan> End_Allow_Time { get; set; }
        [Display(Name = "بداية زمن الرسمي")]
        public Nullable<System.TimeSpan> Start_Shift_Time { get; set; }
        [Display(Name = "نهاية زمن الرسمي")]
        public Nullable<System.TimeSpan> End_Shift_Time { get; set; }
        [Display(Name = "اليوم عطلة")]
        public Nullable<bool> Day_Off { get; set; }

    }



    [MetadataType(typeof(Pr_Report_TotalMetaData))]
    public partial class Pr_Report_Total_Result
    {


    }
    public class Pr_Report_TotalMetaData
    {

        [Display(Name = "No.")]
        public int id { get; set; }
        [Display(Name = "الاسم")]
        public string Employe_Name { get; set; }
        [Display(Name = "رقم")]
        public Nullable<long> Employe_Number { get; set; }
        [Display(Name = "جوال")]
        public string mobile { get; set; }
        [Display(Name = "بريد")]
        public string Email { get; set; }
        [Display(Name = "مجموع الفعلي")]
        public Nullable<decimal> Percent_Active { get; set; }
        [Display(Name = " الرسمي")]
        public Nullable<decimal> Percent_OnShift { get; set; }
        [Display(Name = "مجموع الدقائق")]
        public Nullable<int> SumMinute { get; set; }
        [Display(Name = " الرسمي دقائق")]
        public Nullable<int> onshift { get; set; }
        [Display(Name = "صافي الزمن")]
        public Nullable<decimal> Totalonshift { get; set; }
        [Display(Name = "عدد الايام")]
        public Nullable<int> CountDays { get; set; }
        [Display(Name = "غياب ايام")]
        public Nullable<int> CountAbsence { get; set; }
        [Display(Name = "تاخير صباحي")]
        public Nullable<int> Morning_Delay { get; set; }
        [Display(Name = "الدوام المفترض")]
        public Nullable<int> ShiftHours { get; set; }
        [Display(Name = "صافي الساعات")]
        public Nullable<decimal> Percent_Total { get; set; }

    }
    [MetadataType(typeof(SearchTotalReportMetaData))]
    public partial class SearchTotalReport
    {
        [Display(Name = "الاسم")]
        public string EmpName { get; set; }
        [Display(Name = "رقم")]
        public int? EmpNumber { get; set; }
        [Display(Name = "الادارة")]
        public int Department_Id { get; set; }
        [Display(Name = "من تاريخ")]
        public DateTime? Fdate { get; set; }
        [Display(Name = "الي تاريخ")]
        public DateTime? Tdate { get; set; }
    }
    public class SearchTotalReportMetaData
    {

    }
    [MetadataType(typeof(TotalSheetMetaData))]
    public partial class TotalSheet
    {

    }
    public class TotalSheetMetaData
    {
        [Display(Name = "تاريخ")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> AttendDate { get; set; }
        [Display(Name = "دخول")]
        public Nullable<System.TimeSpan> LoginTime { get; set; }
        [Display(Name = "خروج")]
        public Nullable<System.TimeSpan> Logout { get; set; }
        [Display(Name = "يوم")]
        public string DayNameAr { get; set; }
        [Display(Name = "الفعلي")]
        public Nullable<decimal> Percent_Active { get; set; }
        [Display(Name = "الرسمي")]
        public Nullable<decimal> Percent_OnShift { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<int> Totalonshift { get; set; }
        [Display(Name = "غياب")]
        public Nullable<bool> IsAbsence { get; set; }
        [Display(Name = "ساعات الدوام")]
        public Nullable<int> ShiftHours { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<decimal> Percent_TotalOnShift { get; set; }
        [Display(Name = "صافي الساعات")]
        public Nullable<decimal> Percent_Total { get; set; }
    }

    [MetadataType(typeof(Pr_Report_DetailsMetaData))]
    public partial class Pr_Report_Details_Result
    {

    }
    public class Pr_Report_DetailsMetaData
    {
        [Display(Name = "تاريخ")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> AttendDate { get; set; }
        [Display(Name = " هجري")]
        public Nullable<System.DateTime> AttendDateH { get; set; }
        [Display(Name = "دخول")]
        public Nullable<System.TimeSpan> LoginTime { get; set; }
        [Display(Name = "خروج")]
        public Nullable<System.TimeSpan> Logout { get; set; }
        [Display(Name = "يوم")]
        public string DayNameAr { get; set; }
        [Display(Name = "الفعلي")]
        public Nullable<decimal> Percent_Active { get; set; }
        [Display(Name = "الرسمي")]
        public Nullable<decimal> Percent_OnShift { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<int> Totalonshift { get; set; }
        [Display(Name = "غياب")]
        public Nullable<bool> IsAbsence { get; set; }
        [Display(Name = "ساعات الدوام")]
        public Nullable<int> ShiftHours { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<decimal> Percent_TotalOnShift { get; set; }
        [Display(Name = "صافي الساعات")]
        public Nullable<decimal> Percent_Total { get; set; }
    }



    [MetadataType(typeof(AreaMetaData))]
    public partial class Area
    {

    }
    public class AreaMetaData
    {
        [Display(Name = "المنطقة")]
        public int Area_Id { get; set; }
        [Display(Name = "المنطقة")]
        public string Area_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Area_InUse { get; set; }
    }



    



    [MetadataType(typeof(BranchMetaData))]
    public partial class Branch
    {

    }
    public class BranchMetaData
    {
        [Display(Name = "الفرع")]
        public int Branch_Id { get; set; }
        [Display(Name = "الفرع")]
        public string Branch_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Branch_InUse { get; set; }

    }

    [MetadataType(typeof(GovernorateMetaData))]
    public partial class Governorate
    {

    }
    public class GovernorateMetaData
    {


        [Display(Name = "المحافظة")]
        public int Governorate_Id { get; set; }
        [Display(Name = "المحافظة")]
        public string Governorate_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Governorate_Use { get; set; }


    }

    [MetadataType(typeof(Emp_TypeMetaData))]
    public partial class Emp_Type
    {

    }
    public class Emp_TypeMetaData
    {

        [Display(Name = "مسمى وظيفي")]
        public int Emp_Type_Id { get; set; }
        [Display(Name = "مسمى وظيفي")]
        public string EmpTypeName { get; set; }

    }
    [MetadataType(typeof(MilitaryRankMetaData))]
    public partial class MilitaryRank
    {

    }

    public class MilitaryRankMetaData
    {
        [Display(Name = "رتبة عسكرية")]
        public int MilitaryRank_Id { get; set; }
        [Display(Name = "رتبة عسكرية")]
        public string Military_Rank_Name { get; set; }
    }


    [MetadataType(typeof(SectionMetaData))]
    public partial class Section
    {

    }

    public class SectionMetaData
    {
     
        [Display(Name = "Section")]
        public int Section_Id { get; set; }
        [Display(Name = "Section")]
        public string Section_Name_Eng { get; set; }
        [Display(Name = "Section Status")]
        public bool Section_In_Use { get; set; }
    }


    [MetadataType(typeof(GroupMetaData))]
    public partial class Group
    { 

    }

    public class GroupMetaData
{
    [Display(Name = "اسم المجموعة")]
    public int Group_ID { get; set; }
    [Display(Name = "اسم المجموعة")]
    public string Group_Name { get; set; }
    [Display(Name = "الحالة")]
    public bool Group_In_Use { get; set; }
    [Display(Name = "تاريخ ")]
    public Nullable<System.DateTime> Cr_Date { get; set; }
    [Display(Name = "اسم المجموعة")]
    public Nullable<bool> Is_Default_Group { get; set; }
    [Display(Name = "ملحظات")]
    public string Group_Note { get; set; }


    
    }

    [MetadataType(typeof(RequestMetaData))]
    public partial class Request
    {

    }

    public class RequestMetaData
    {
  
        //[Display(Name = "رقم الطلب")]
        //public int Request_Id { get; set; }
     
        //[Display(Name = "الموظف")]
        //public int EmployeID { get; set; }
        //[Display(Name = "تاريخ الطلب")]
        //public System.DateTime Request_Date { get; set; }
        //[Display(Name = "من الساعة")]
        //public Nullable<System.TimeSpan> From_Time { get; set; }
        //[Display(Name = "الي الساعة")]
        //public Nullable<System.TimeSpan> To_Time { get; set; }
        //[Display(Name = "التوضيح")]
        //public string Request_Note { get; set; }
        //[Display(Name = "ملف مرفق")]
        //public int Attachment_Id { get; set; }
        //[Display(Name = "طلب جديد")]
        //public bool Is_Request_New { get; set; }
        //[Display(Name = "من يوم")]
        //public Nullable<System.DateTime> From_Date { get; set; }
        //[Display(Name = "الي يوم")]
        //public Nullable<System.DateTime> To_Date { get; set; }
        //[Display(Name = "منهي")]
        //public Nullable<bool> Is_Request_End { get; set; }
        //[Display(Name = "تاريخ انهاء")]
        //public Nullable<System.DateTime> Request_Process_End_Date { get; set; }
     



    }
    [MetadataType(typeof(Request_TypeMetaData))]
    public partial class Request_Type
    {

    }

    public class Request_TypeMetaData
    {

        [Display(Name = "نوع الطلب")]
        public int Request_Type_Id { get; set; }
        [Display(Name = "نوع الطلب")]
        public string Request_Type_Name { get; set; }
    }

    [MetadataType(typeof(EmpDataMetaData))]
    public partial class EmpData
    {
       
            [Display(Name = "رقم الموظف")]
            public int EmployeID { get; set; }
            [Display(Name = "اسم الموظف")]
            public string Employe_Name { get; set; }
            public long Employe_Number { get; set; }
            public string NT_User { get; set; }
            public string Email { get; set; }
            public string mobile { get; set; }
            public Nullable<bool> Employe_Active { get; set; }
            public string Employe_Photo { get; set; }
            public Nullable<int> Def_MachineID { get; set; }
            public string EmpTypeName { get; set; }
            public string MilitaryRank_Name { get; set; }
            public string Department_Name { get; set; }


        

    }

    public class EmpDataMetaData
    {

        [Display(Name = "نوع الطلب")]
        public int Request_Type_Id { get; set; }
        [Display(Name = "نوع الطلب")]
        public string Request_Type_Name { get; set; }
    }

    [MetadataType(typeof(Fn_Get_EmployesMetaData))]
    public partial class Fn_Get_Employes_Result
    {

    }
    public class Fn_Get_EmployesMetaData
    {
        [Display(Name = "رقم الموظف")]
        public int EmployeID { get; set; }
        [Display(Name = "اسم الموظف")]
        public string Employe_Name { get; set; }
    }


    [MetadataType(typeof(Fn_Get_leaveMetaData))]
    public partial class Fn_Get_leave_Requests_Result
    {

    }
    public class Fn_Get_leaveMetaData
    {
        [Display(Name = "رقم الموظف")]
        public int EmployeID { get; set; }
        [Display(Name = "اسم الموظف")]
        public string Employe_Name { get; set; }
        [Display(Name = "رقم الطلب")]
        public int Request_Id { get; set; }


        [Display(Name = "تاريخ الطلب")]
        public System.DateTime Request_Date { get; set; }
        [Display(Name = "من الساعة")]
        public Nullable<System.TimeSpan> From_Time { get; set; }
        [Display(Name = "الي الساعة")]
        public Nullable<System.TimeSpan> To_Time { get; set; }
        [Display(Name = "التوضيح")]
        public string Request_Note { get; set; }
        [Display(Name = "ملف مرفق")]
        public int Attachment_Id { get; set; }
        [Display(Name = "طلب جديد")]
        public bool Is_Request_New { get; set; }
        [Display(Name = "من يوم")]
        public Nullable<System.DateTime> From_Date { get; set; }
        [Display(Name = "الي يوم")]
        public Nullable<System.DateTime> To_Date { get; set; }
        [Display(Name = "منهي")]
        public Nullable<bool> Is_Request_End { get; set; }
        [Display(Name = "تاريخ انهاء")]
        public Nullable<System.DateTime> Request_Process_End_Date { get; set; }

        public int id { get; set; }
  
        public Nullable<int> Request_Type_Id { get; set; }

        public string NT_User { get; set; }
        public string Email { get; set; }
        public string mobile { get; set; }
        public Nullable<int> MilitaryRank_Id { get; set; }
        public Nullable<int> Branch_Id { get; set; }
        public Nullable<int> Department_Id { get; set; }
        public Nullable<int> Section_Id { get; set; }
        public Nullable<int> Emp_Type_ID { get; set; }
        [Display(Name = "مسمي وظيفي")]
        public string EmpTypeName { get; set; }
        [Display(Name = "رتبة عسكرية")]
        public string Military_Rank_Name { get; set; }
        [Display(Name = "الادارة")]
        public string Department_Name { get; set; }
        [Display(Name = "شعبة")]
        public string Section_Name { get; set; }
    }


    
    [MetadataType(typeof(EMP_RESIGNATIONMetaData))]
    public partial class EMP_RESIGNATION
    {


    }
    public class EMP_RESIGNATIONMetaData
    {
        [Display(Name = "RESIGNATIONID")]
        public int EMP_RESIGNATION_ID { get; set; }
        [Display(Name = "Employee Name")]
        public Nullable<int> EMPLOYEMENT_ID { get; set; }
        [Display(Name = "Resignation Date")]
        public Nullable<System.DateTime> Resignation_Date { get; set; }
        [Display(Name = "Reason")]
        public string Reason { get; set; }
        [Display(Name = "Date")]
        public string Cr_date { get; set; }
        [Display(Name = "User")]
        public Nullable<int> Cr_UserId { get; set; }
        [Display(Name = "Request No.")]
        public Nullable<int> Request_Id { get; set; }
        [Display(Name = "Attachment")]
        public Nullable<int> AttachmentId { get; set; }


    }
    [MetadataType(typeof(SubstitutionalMetaData))]
    public partial class SubstitutionalEmp
    {


    }
    public class SubstitutionalMetaData
    {
        [Display(Name = "From Employee")]
        public int EmpID { get; set; }
        [Display(Name = "To Employee")]
        public int ToEmpId { get; set; }
        [Display(Name = "From Date")]
        public System.DateTime FromDate { get; set; }
        [Display(Name = "To Date")]
        public System.DateTime ToDate { get; set; }

    }
    //public class MachineMetaData
    //{
    ///arabic
    ///
    //[MetadataType(typeof(MachineMetaData))]
    //public partial class Machine
    //{


    //}
    //public class MachineMetaData
    //{



    //    [Display(Name = "رقم الجهاز")]
    //    public int MachineNumber { get; set; }
    //    [Display(Name = "اسم الجهاز")]
    //    public string MachineName { get; set; }
    //    [Display(Name = "عنوان الشبكة")]
    //    public string MachineIP { get; set; }
    //    [Display(Name = "رقم المنفذ")]
    //    public int Port { get; set; }
    //    [Display(Name = "موقع الجهاز")]
    //    public string Location { get; set; }
    //    [Display(Name = "حالة عمل الجهاز")]
    //    public bool MachineActive { get; set; }
    //}

    //[MetadataType(typeof(EmployesMetaData))]
    //public partial class Employe
    //{


    //}
    //public class EmployesMetaData
    //{

    //    [Display(Name = "رقم وظيفي")]
    //    public int EMPID { get; set; }
    //    [Display(Name = "الأسم الاول")]
    //    public string FIRSTNAME { get; set; }
    //    [Display(Name = "الأسم الأوسط")]
    //    public string MIDDLENAME { get; set; }
    //    [Display(Name = "الأسم الأخير")]
    //    public string LASTNAME { get; set; }
    //    [Display(Name = "العنوان")]
    //    public string ADDRESS { get; set; }
    //    [Display(Name = "الجوال")]
    //    public string TELEPHONE { get; set; }
    //    [Display(Name = "البريد الألكتروني")]
    //    public string EMAILADDRESS { get; set; }
    //    [Display(Name = "تاريخ الميلاد")]
    //    public Nullable<System.DateTime> BIRTHDATE { get; set; }
    //    public Nullable<System.DateTime> CRDATE { get; set; }
    //    public Nullable<int> UserId { get; set; }
    //    [Display(Name = "فصيلة الدم")]
    //    public Nullable<int> BLOODTYPEID { get; set; }
    //    [Display(Name = "صورة")]
    //    public string PHOTO { get; set; }
    //    [Display(Name = "بطاقة الاحوال/اقامة")]
    //    public string MINISTRYCARDNO { get; set; }
    //    [Display(Name = "نوع الاثبات")]
    //    public Nullable<int> MINISTRYCARDTYPE_Id { get; set; }
    //    [Display(Name = "الرقم الوظيفي")]
    //    public string Employe_NO { get; set; }
    //    [Display(Name = "الشركة")]
    //    public Nullable<int> CompId { get; set; }
    //    [Display(Name = "تاريخ انتهاء الاثبات")]
    //    public Nullable<System.DateTime> MINISTRYCARDNO_Expire { get; set; }
    //    [Display(Name = "الجنسية")]
    //    public Nullable<int> Nationality_Id { get; set; }
    //    [Display(Name = "مكان الاصدار ")]
    //    public string MINISTRYCARDNO_From { get; set; }
    //    [Display(Name = "شخص مقرب اول ")]
    //    public string Relative_Person_One_Name { get; set; }
    //    [Display(Name = "شخص مقرب ثاني ")]
    //    public string Relative_Person_Two_Name { get; set; }
    //    [Display(Name = "شخص مقرب اول جوال ")]
    //    public string Relative_Person_One_Tel { get; set; }
    //    [Display(Name = "شخص مقرب ثاني جوال ")]
    //    public string Relative_Person_Two_Tel { get; set; }
    //    [Display(Name = "الجنس")]
    //    public Nullable<int> GENDER_ID { get; set; }



    //}

    //[MetadataType(typeof(ShiftMetaData))]
    //public partial class Shift
    //{


    //}
    //public class ShiftMetaData
    //{
    //    [Display(Name = "الدوام")]
    //    public string Shift_Name { get; set; }
    //    [Display(Name = "خروج في اليوم التالي")]
    //    public Nullable<bool> NextDayLogout { get; set; }
    //    [Display(Name = "بيان")]
    //    public string Shift_Note { get; set; }
    //    [Display(Name = "حالة الدوام")]
    //    public bool Shift_InUse { get; set; }
    //    [Display(Name = "تاريخ الادخال")]
    //    public System.DateTime Shift_Cr_Date { get; set; }




    //}

    //[MetadataType(typeof(Pr_New_Shift_DetailsMetaData))]
    //public partial class Pr_New_Shift_Details_Result
    //{


    //}
    //public class Pr_New_Shift_DetailsMetaData
    //{

    //    [Display(Name = "اليوم ")]
    //    public string DayNameAr { get; set; }
    //    [Display(Name = " عدد الساعات")]
    //    public Nullable<int> Shift_hours { get; set; }
    //    [Display(Name = " رقم الفترة")]
    //    public Nullable<int> Shift_Parts { get; set; }
    //    [Display(Name = "بداية زمن السماح")]
    //    public Nullable<System.TimeSpan> Start_Allow_Time { get; set; }
    //    [Display(Name = "ناية زمن السماح")]
    //    public Nullable<System.TimeSpan> End_Allow_Time { get; set; }
    //    [Display(Name = "بداية زمن الرسمي")]
    //    public Nullable<System.TimeSpan> Start_Shift_Time { get; set; }
    //    [Display(Name = "نهاية زمن الرسمي")]
    //    public Nullable<System.TimeSpan> End_Shift_Time { get; set; }
    //    [Display(Name = "اليوم عطلة")]
    //    public Nullable<bool> Day_Off { get; set; }

    //}



    //[MetadataType(typeof(Pr_Report_TotalMetaData))]
    //public partial class Pr_Report_Total_Result
    //{


    //}
    //public class Pr_Report_TotalMetaData
    //{

    //    [Display(Name = "No.")]
    //    public int id { get; set; }
    //    [Display(Name = "الاسم")]
    //    public string Employe_Name { get; set; }
    //    [Display(Name = "رقم")]
    //    public Nullable<long> Employe_Number { get; set; }
    //    [Display(Name = "جوال")]
    //    public string mobile { get; set; }
    //    [Display(Name = "بريد")]
    //    public string Email { get; set; }
    //    [Display(Name = "مجموع الفعلي")]
    //    public Nullable<decimal> Percent_Active { get; set; }
    //    [Display(Name = " الرسمي")]
    //    public Nullable<decimal> Percent_OnShift { get; set; }
    //    [Display(Name = "مجموع الدقائق")]
    //    public Nullable<int> SumMinute { get; set; }
    //    [Display(Name = " الرسمي دقائق")]
    //    public Nullable<int> onshift { get; set; }
    //    [Display(Name = "صافي الزمن")]
    //    public Nullable<decimal> Totalonshift { get; set; }
    //    [Display(Name = "عدد الايام")]
    //    public Nullable<int> CountDays { get; set; }
    //    [Display(Name = "غياب ايام")]
    //    public Nullable<int> CountAbsence { get; set; }
    //    [Display(Name = "تاخير صباحي")]
    //    public Nullable<int> Morning_Delay { get; set; }
    //    [Display(Name = "الدوام المفترض")]
    //    public Nullable<int> ShiftHours { get; set; }
    //    [Display(Name = "صافي الساعات")]
    //    public Nullable<decimal> Percent_Total { get; set; }

    //}
    //[MetadataType(typeof(SearchTotalReportMetaData))]
    //public partial class SearchTotalReport
    //{
    //    [Display(Name = "الاسم")]
    //    public string EmpName { get; set; }
    //    [Display(Name = "رقم")]
    //    public int? EmpNumber { get; set; }
    //    [Display(Name = "الادارة")]
    //    public int Department_Id { get; set; }
    //    [Display(Name = "من تاريخ")]
    //    public DateTime? Fdate { get; set; }
    //    [Display(Name = "الي تاريخ")]
    //    public DateTime? Tdate { get; set; }
    //}
    //public class SearchTotalReportMetaData
    //{

    //}
    //[MetadataType(typeof(TotalSheetMetaData))]
    //public partial class TotalSheet
    //{

    //}
    //public class TotalSheetMetaData
    //{
    //    [Display(Name = "تاريخ")]
    //    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
    //    public Nullable<System.DateTime> AttendDate { get; set; }
    //    [Display(Name = "دخول")]
    //    public Nullable<System.TimeSpan> LoginTime { get; set; }
    //    [Display(Name = "خروج")]
    //    public Nullable<System.TimeSpan> Logout { get; set; }
    //    [Display(Name = "يوم")]
    //    public string DayNameAr { get; set; }
    //    [Display(Name = "الفعلي")]
    //    public Nullable<decimal> Percent_Active { get; set; }
    //    [Display(Name = "الرسمي")]
    //    public Nullable<decimal> Percent_OnShift { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<int> Totalonshift { get; set; }
    //    [Display(Name = "غياب")]
    //    public Nullable<bool> IsAbsence { get; set; }
    //    [Display(Name = "ساعات الدوام")]
    //    public Nullable<int> ShiftHours { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<decimal> Percent_TotalOnShift { get; set; }
    //    [Display(Name = "صافي الساعات")]
    //    public Nullable<decimal> Percent_Total { get; set; }
    //}

    //[MetadataType(typeof(Pr_Report_DetailsMetaData))]
    //public partial class Pr_Report_Details_Result
    //{

    //}
    //public class Pr_Report_DetailsMetaData
    //{
    //    [Display(Name = "تاريخ")]
    //    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
    //    public Nullable<System.DateTime> AttendDate { get; set; }
    //    [Display(Name = " هجري")]
    //    public Nullable<System.DateTime> AttendDateH { get; set; }
    //    [Display(Name = "دخول")]
    //    public Nullable<System.TimeSpan> LoginTime { get; set; }
    //    [Display(Name = "خروج")]
    //    public Nullable<System.TimeSpan> Logout { get; set; }
    //    [Display(Name = "يوم")]
    //    public string DayNameAr { get; set; }
    //    [Display(Name = "الفعلي")]
    //    public Nullable<decimal> Percent_Active { get; set; }
    //    [Display(Name = "الرسمي")]
    //    public Nullable<decimal> Percent_OnShift { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<int> Totalonshift { get; set; }
    //    [Display(Name = "غياب")]
    //    public Nullable<bool> IsAbsence { get; set; }
    //    [Display(Name = "ساعات الدوام")]
    //    public Nullable<int> ShiftHours { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<decimal> Percent_TotalOnShift { get; set; }
    //    [Display(Name = "صافي الساعات")]
    //    public Nullable<decimal> Percent_Total { get; set; }
    //}



    //[MetadataType(typeof(AreaMetaData))]
    //public partial class Area
    //{

    //}
    //public class AreaMetaData
    //{
    //    [Display(Name = "المنطقة")]
    //    public int Area_Id { get; set; }
    //    [Display(Name = "المنطقة")]
    //    public string Area_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Area_InUse { get; set; }
    //}



    //[MetadataType(typeof(DepartmentMetaData))]
    //public partial class Department
    //{

    //}
    //public class DepartmentMetaData
    //{
    //    [Display(Name = "الادارة")]
    //    public int Branch_Id { get; set; }
    //    [Display(Name = "الادارة")]
    //    public string Department_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Department_InUse { get; set; }

    //}



    //[MetadataType(typeof(BranchMetaData))]
    //public partial class Branch
    //{

    //}
    //public class BranchMetaData
    //{
    //    [Display(Name = "الفرع")]
    //    public int Branch_Id { get; set; }
    //    [Display(Name = "الفرع")]
    //    public string Branch_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Branch_InUse { get; set; }

    //}

    //[MetadataType(typeof(GovernorateMetaData))]
    //public partial class Governorate
    //{

    //}
    //public class GovernorateMetaData
    //{


    //    [Display(Name = "المحافظة")]
    //    public int Governorate_Id { get; set; }
    //    [Display(Name = "المحافظة")]
    //    public string Governorate_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Governorate_Use { get; set; }


    //}

    //[MetadataType(typeof(Emp_TypeMetaData))]
    //public partial class Emp_Type
    //{

    //}
    //public class Emp_TypeMetaData
    //{

    //    [Display(Name = "مسمى وظيفي")]
    //    public int Emp_Type_Id { get; set; }
    //    [Display(Name = "مسمى وظيفي")]
    //    public string EmpTypeName { get; set; }

    //}
    //[MetadataType(typeof(MilitaryRankMetaData))]
    //public partial class MilitaryRank
    //{

    //}

    //public class MilitaryRankMetaData
    //{
    //    [Display(Name = "رتبة عسكرية")]
    //    public int MilitaryRank_Id { get; set; }
    //    [Display(Name = "رتبة عسكرية")]
    //    public string Military_Rank_Name { get; set; }
    //}


    //[MetadataType(typeof(SectionMetaData))]
    //public partial class Section
    //{

    //}

    //public class SectionMetaData
    //{

    //    [Display(Name = "الشعبة")]
    //    public int Section_Id { get; set; }
    //    [Display(Name = "الشعبة")]
    //    public string Section_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Section_InUse { get; set; }
    //}


    //[MetadataType(typeof(GroupMetaData))]
    //public partial class Group
    //{

    //}

    //public class GroupMetaData
    //{
    //    [Display(Name = "اسم المجموعة")]
    //    public int Group_ID { get; set; }
    //    [Display(Name = "اسم المجموعة")]
    //    public string Group_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Group_In_Use { get; set; }
    //    [Display(Name = "تاريخ ")]
    //    public Nullable<System.DateTime> Cr_Date { get; set; }
    //    [Display(Name = "اسم المجموعة")]
    //    public Nullable<bool> Is_Default_Group { get; set; }
    //    [Display(Name = "ملحظات")]
    //    public string Group_Note { get; set; }



    //}

    //[MetadataType(typeof(RequestMetaData))]
    //public partial class Request
    //{

    //}

    //public class RequestMetaData
    //{

    //    [Display(Name = "رقم الطلب")]
    //    public int Request_Id { get; set; }

    //    [Display(Name = "الموظف")]
    //    public int EmployeID { get; set; }
    //    [Display(Name = "تاريخ الطلب")]
    //    public System.DateTime Request_Date { get; set; }
    //    [Display(Name = "من الساعة")]
    //    public Nullable<System.TimeSpan> From_Time { get; set; }
    //    [Display(Name = "الي الساعة")]
    //    public Nullable<System.TimeSpan> To_Time { get; set; }
    //    [Display(Name = "التوضيح")]
    //    public string Request_Note { get; set; }
    //    [Display(Name = "ملف مرفق")]
    //    public int Attachment_Id { get; set; }
    //    [Display(Name = "طلب جديد")]
    //    public bool Is_Request_New { get; set; }
    //    [Display(Name = "من يوم")]
    //    public Nullable<System.DateTime> From_Date { get; set; }
    //    [Display(Name = "الي يوم")]
    //    public Nullable<System.DateTime> To_Date { get; set; }
    //    [Display(Name = "منهي")]
    //    public Nullable<bool> Is_Request_End { get; set; }
    //    [Display(Name = "تاريخ انهاء")]
    //    public Nullable<System.DateTime> Request_Process_End_Date { get; set; }




    //}
    //[MetadataType(typeof(Request_TypeMetaData))]
    //public partial class Request_Type
    //{

    //}

    //public class Request_TypeMetaData
    //{

    //    [Display(Name = "نوع الطلب")]
    //    public int Request_Type_Id { get; set; }
    //    [Display(Name = "نوع الطلب")]
    //    public string Request_Type_Name { get; set; }
    //}

    //[MetadataType(typeof(EmpDataMetaData))]
    //public partial class EmpData
    //{

    //    [Display(Name = "رقم الموظف")]
    //    public int EmployeID { get; set; }
    //    [Display(Name = "اسم الموظف")]
    //    public string Employe_Name { get; set; }
    //    public long Employe_Number { get; set; }
    //    public string NT_User { get; set; }
    //    public string Email { get; set; }
    //    public string mobile { get; set; }
    //    public Nullable<bool> Employe_Active { get; set; }
    //    public string Employe_Photo { get; set; }
    //    public Nullable<int> Def_MachineID { get; set; }
    //    public string EmpTypeName { get; set; }
    //    public string MilitaryRank_Name { get; set; }
    //    public string Department_Name { get; set; }




    //}

    //public class EmpDataMetaData
    //{

    //    [Display(Name = "نوع الطلب")]
    //    public int Request_Type_Id { get; set; }
    //    [Display(Name = "نوع الطلب")]
    //    public string Request_Type_Name { get; set; }
    //}

    //[MetadataType(typeof(Fn_Get_EmployesMetaData))]
    //public partial class Fn_Get_Employes_Result
    //{

    //}
    //public class Fn_Get_EmployesMetaData
    //{
    //    [Display(Name = "رقم الموظف")]
    //    public int EmployeID { get; set; }
    //    [Display(Name = "اسم الموظف")]
    //    public string Employe_Name { get; set; }
    //}


    //[MetadataType(typeof(Fn_Get_leaveMetaData))]
    //public partial class Fn_Get_leave_Requests_Result
    //{

    //}
    //public class Fn_Get_leaveMetaData
    //{
    //    [Display(Name = "رقم الموظف")]
    //    public int EmployeID { get; set; }
    //    [Display(Name = "اسم الموظف")]
    //    public string Employe_Name { get; set; }
    //    [Display(Name = "رقم الطلب")]
    //    public int Request_Id { get; set; }


    //    [Display(Name = "تاريخ الطلب")]
    //    public System.DateTime Request_Date { get; set; }
    //    [Display(Name = "من الساعة")]
    //    public Nullable<System.TimeSpan> From_Time { get; set; }
    //    [Display(Name = "الي الساعة")]
    //    public Nullable<System.TimeSpan> To_Time { get; set; }
    //    [Display(Name = "التوضيح")]
    //    public string Request_Note { get; set; }
    //    [Display(Name = "ملف مرفق")]
    //    public int Attachment_Id { get; set; }
    //    [Display(Name = "طلب جديد")]
    //    public bool Is_Request_New { get; set; }
    //    [Display(Name = "من يوم")]
    //    public Nullable<System.DateTime> From_Date { get; set; }
    //    [Display(Name = "الي يوم")]
    //    public Nullable<System.DateTime> To_Date { get; set; }
    //    [Display(Name = "منهي")]
    //    public Nullable<bool> Is_Request_End { get; set; }
    //    [Display(Name = "تاريخ انهاء")]
    //    public Nullable<System.DateTime> Request_Process_End_Date { get; set; }

    //    public int id { get; set; }

    //    public Nullable<int> Request_Type_Id { get; set; }

    //    public string NT_User { get; set; }
    //    public string Email { get; set; }
    //    public string mobile { get; set; }
    //    public Nullable<int> MilitaryRank_Id { get; set; }
    //    public Nullable<int> Branch_Id { get; set; }
    //    public Nullable<int> Department_Id { get; set; }
    //    public Nullable<int> Section_Id { get; set; }
    //    public Nullable<int> Emp_Type_ID { get; set; }
    //    [Display(Name = "مسمي وظيفي")]
    //    public string EmpTypeName { get; set; }
    //    [Display(Name = "رتبة عسكرية")]
    //    public string Military_Rank_Name { get; set; }
    //    [Display(Name = "الادارة")]
    //    public string Department_Name { get; set; }
    //    [Display(Name = "شعبة")]
    //    public string Section_Name { get; set; }
    //}


}








