using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.DashBoard
{
    public class Zone
    {
        public int id { get; set; }
        public string ZoneArea { get; set; }
        public string ChurchName { get; set; }
        public string ZonePatronSaint { get; set; }
        public string ZoneCode { get; set; }
        public string ZonalLeader { get; set; }
        public string FeastDay { get; set; }
        public string ZoneLeaderContactNo { get; set; }
    }
    public class DropDownMaster
    {
        public int ID{ get; set; }
        public string ValueName { get; set; }
        public string Type { get; set; }
        public bool IsActive { get; set; }
       
    }
    public class DropDownValues
    {
        public int Id { get; set; }
        public string PageName { get; set; }
        public string Ids { get; set; }
        public bool IsActive { get; set; }
        public string ValueName { get; set; }

    }

    public class ParishClergy
    {
        public int Id { get; set; }
        public string PriestName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
        public DateTime? OrdinationDate { get; set; }
        public DateTime? DOB { get; set; }
    }
    public class Students
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public int Class { get; set; }
        public string ClassName { get; set; }
        public string School { get; set; }
        public string Talent { get; set; }
    }


    public class ParishFinance
    {
        public int Id { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public string PersonName { get; set; }
        public int Membership { get; set; }
        public string MembershipName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
        public int OfficeBearer { get; set; }
        public string OfficeBearerName { get; set; }
    }
	public class Socialization
    {
        public int Id { get; set; }
        public int Sodality { get; set; }
        public string SodalityName { get; set; }
        public string PersonName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
    }
	public class LegionOfMaryCuria
    {
        public int Id { get; set; }
        public string PersonName { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public int Presidium { get; set; }
        public string PresidiumName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
    }
	 public class AltarServer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
    }
	public class CatechismClass
    {
        public int Id { get; set; }
        public string PersonName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
        public int DIY { get; set; }
        public string DIYName { get; set; }
        public int MaritalStatus { get; set; }
        public string MaritalStatusName { get; set; }
        public string OfficeName { get; set; }
        public string WorkingName { get; set; }
    }
	 public class KolpingSociety
    {
        public int Id { get; set; }
        public int Group{ get; set; }
        public string GroupName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public int Category { get; set; }
        public string CategoryName { get; set; }
        public string PersonName { get; set; }
        public string ContactNo { get; set; }
        public string ChruchName { get; set; }
        public string OfficeName { get; set; }
        public string WorkingName { get; set; }
    }
	public class ChoirInCharges
    {
        public int Id { get; set; }
        public int Language { get; set; }
        public string LanguageName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public int DIY { get; set; }
        public string DIYName { get; set; }
        public string PersonName { get; set; }
        public int MaritalStatus { get; set; }
        public string MaritalStatusName { get; set; }
        public string ContactNo { get; set; }
        public string ChruchName { get; set; }
    }
	 public class LiturgyandLectorsIncharge
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Designation { get; set; }
        public string Zone { get; set; }
        public string PersonName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
        public string ZoneName { get; set; }
        public string DesignationName { get; set; }
        public string LanguageName { get; set; }
    }
	 public class StVincentDePaulSociety
    {
        public int Id { get; set; }
        public string PersonName { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
        public int MaritalStatus { get; set; }
        public string MaritalStatusName { get; set; }
        public int DIY { get; set; }
        public string DIYName { get; set; }
        public string Working { get; set; }
        public string NatureOfBusiness { get; set; }
    }
	public class ParishYouth
    {
        public int Id { get; set; }
        public string PersonName { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public int Designation { get; set; }
        public string DesignationName { get; set; }
        public  int Category { get; set; }
        public string CategoryName { get; set; }
        public string ContactDetails { get; set; }
        public string ChruchName { get; set; }
        public string OfficeName { get; set; }
        public string WorkingName { get; set; }

    }
	public class ParishMember
    {
        public int Id { get; set; }
        public int Zone { get; set; }
        public string ZoneName { get; set; }
        public string PersonName { get; set; }
        public int Membership { get; set; }
        public string MembershipName { get; set; }
        public string Contact { get; set; }
        public string ChruchName { get; set; }
        public int OfficeBearer { get; set; }
        public string OfficeBearerName { get; set; }
    }
	 public class LadiesOfCharity
    {
        public int Id { get; set; }
        public string PersonName { get; set; }
        public int Zone { get; set; }
        public int Category { get; set; }
        public string CategoryName { get; set; }
        public int Designation { get; set; }
        public string Contact { get; set; }
        public string OfficeName { get; set; }
        public string WorkingName { get; set; }
        public string ChruchName { get; set; }
        public string ZoneName { get; set; }
        public string DesignationName { get; set; }
    }
	public class MatrimonialBureau
    {
        public int Id { get; set; }
        public string PersonName { get; set; }
        public string Gender { get; set; }
        public string RegistrationDate { get; set; }
        public string DateOfBirth { get; set; }
        public string Status { get; set; }
        public string Address { get; set; }
        public string ChruchName { get; set; }
    }
	public class Employment
    {
        public int Id { get; set; }
        public string PersonName { get; set; }
        public string Gender { get; set; }
        public string RegistrationDate { get; set; }
        public string DateOfBirth { get; set; }
        public string Status { get; set; }
        public string Address { get; set; }
        public string ChruchName { get; set; }
    }
    public class DonationMaster
    {
        public string ChurchName { get; set; }
        public long DonationId { get; set; }
        public string DonarName { get; set; }
        public string DonarContact { get; set; }
        public string DonarEmail { get; set; }
        public string DonarAddress { get; set; }
        public string DonarCountry { get; set; }
        public string DonarPANCardNo { get; set; }
        public string DonarGSTNo { get; set; }
        public string DonationType { get; set; }
        public string PaymentMode { get; set; }
        public string Description { get; set; }
        public string ChequeNo { get; set; }
        public string BankName { get; set; }
        public string IFSCCode { get; set; }
        public string TransactionNo { get; set; }
        public DateTime? TransactionDate { get; set; }  // Nullable in case it's optional
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public decimal? PaidAmount { get; set; }
    }
    public class CalendarEvent
    {
        public int ID { get; set; }
        public string CalendarName { get; set; }
        public DateTime CalendarDate { get; set; }
        public string CalendarType { get; set; }
    }

    public class HistoryModel
    {
        public int ID { get; set; }
        public string Topic { get; set; }
        public string History { get; set; }
        public string Image { get; set; }
        public string Document { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // For edit purpose
        public string OldImage { get; set; }
        public string OldDocument { get; set; }
    }



}