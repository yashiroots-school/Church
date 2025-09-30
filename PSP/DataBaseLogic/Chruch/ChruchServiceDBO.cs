using PSP.Models.Chruch.Baptism;
using PSP.Models.Chruch.Burial;
using PSP.Models.Chruch.Family;
using PSP.Models.Chruch.Marriage;
using PSP.Models.Chruch.VillageChapel;
using PSP.Models.Chruch.Village;
using PSP.Models.Chruch.Vocation;
using PSP.Models.Chruch.Congregation;
using PSP.Models.Chruch.Confirmation;
using System;
using PSP.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using PSP.Models.Chruch.HolyCommunion;
using PSP.Models.Chruch.Community;
using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Parish;
using PSP.Models.Chruch.Betrothal;
using PSP.Models.Chruch.Subscription;
using System.Collections;
using System.IO;
using System.Xml.Serialization;
using Microsoft.Ajax.Utilities;
using Microsoft.SqlServer.Server;
using System.Drawing.Printing;
using System.Security.Policy;
using PSP.Models.Chruch.DashBoard;

namespace PSP.DataBaseLogic.Chruch
{
    public class ChruchServiceDBO
    {
        #region Report
        public static DataTable GetChurchDetails(string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[0];
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetChurchuDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable FamilyDropDown(string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[0];
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("FamilyDropdown", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetBaptismReport(string chruchName, string FromDateStr,string ToDateStr,string PaymentModeId, string MemberId)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@FromDateStr", SqlDbType.NVarChar) { Value = (object)FromDateStr?? DBNull.Value },
                    new SqlParameter("@ToDateStr", SqlDbType.NVarChar) { Value = (object)ToDateStr?? DBNull.Value },
                    new SqlParameter("@PaymentModeId", SqlDbType.NVarChar) { Value = (object)PaymentModeId ?? DBNull.Value},
                   // new SqlParameter("@FromDateStr", SqlDbType.NVarChar) { Value = (object)MemberId?? DBNull.Value }
                 };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBatismCertificateReports", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetSubscriptionReport(string chruchName, string FromDateStr, string ToDateStr, string PaymentModeId,string Year,string FamilyId)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@FromDateStr", SqlDbType.NVarChar) { Value = (object)FromDateStr?? DBNull.Value },
                    new SqlParameter("@ToDateStr", SqlDbType.NVarChar) { Value = (object)ToDateStr?? DBNull.Value },
                    new SqlParameter("@PaymentModeId", SqlDbType.NVarChar) { Value = (object)PaymentModeId ?? DBNull.Value},
                   new SqlParameter("@Year", SqlDbType.NVarChar) { Value = (object)Year?? DBNull.Value },
                   new SqlParameter("@FamilyRegId", SqlDbType.NVarChar) { Value = (object)FamilyId?? DBNull.Value }
                 };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetFamilySubscriptionReports", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetStaticsReport(string chruchName, string FromDateStr, string ToDateStr)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@FromDateStr", SqlDbType.NVarChar) { Value = (object)FromDateStr?? DBNull.Value },
                    new SqlParameter("@ToDateStr", SqlDbType.NVarChar) { Value = (object)ToDateStr?? DBNull.Value },
                 };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetStasticsCounts", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetMassBookingReport(string chruchName, string FromDateStr, string ToDateStr, string PaymentModeId, string Year)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@FromDateStr", SqlDbType.NVarChar) { Value = (object)FromDateStr?? DBNull.Value },
                    new SqlParameter("@ToDateStr", SqlDbType.NVarChar) { Value = (object)ToDateStr?? DBNull.Value },
                    new SqlParameter("@PaymentModeId", SqlDbType.NVarChar) { Value = (object)PaymentModeId ?? DBNull.Value},
                   new SqlParameter("@Year", SqlDbType.NVarChar) { Value = (object)Year?? DBNull.Value }
                 };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetMassBookingReports", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetMarriageReport(string chruchName, string FromDateStr, string ToDateStr, string PaymentModeId, string Year)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@FromDateStr", SqlDbType.NVarChar) { Value = (object)FromDateStr?? DBNull.Value },
                    new SqlParameter("@ToDateStr", SqlDbType.NVarChar) { Value = (object)ToDateStr?? DBNull.Value },
                    new SqlParameter("@PaymentModeId", SqlDbType.NVarChar) { Value = (object)PaymentModeId ?? DBNull.Value},
                   new SqlParameter("@Year", SqlDbType.NVarChar) { Value = (object)Year?? DBNull.Value }
                 };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetMarriageReports", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        #endregion

        #region Login 
        public static DataTable ValidateUser(string username, string password,string chruchName)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(username));
                param[1] = new SqlParameter("@Password", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(password));
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                //var result = obService.Return_DataTable("ValidateUser", param);
                return obService.Return_DataTable("ValidateUser", param);
                //return result;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        internal static int InsertPermissionDetails(LoginCredential familyViewModel, string role)
        {
            throw new NotImplementedException();
        }

        internal static int UpdateVocationDetails(AddParishViewModel familyViewModel, string churchName)
        {
            throw new NotImplementedException();
        }

        internal static int InsertVocationDetails(AddParishViewModel familyViewModel, string chruchName)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region
        public static DataTable GetBillingYear(string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[0];
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBillingYears", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); 
            }
        }
        public static DataTable GetBillHeading(string chruchName,string Title)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@Title", SqlDbType.NVarChar) { Value = Title }
                 };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBillHeadings", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetBillTotalByBillHeading(string chruchName, string BillHeadingIds, string Year)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@BillId", SqlDbType.NVarChar) { Value = BillHeadingIds },
                    new SqlParameter("@year", SqlDbType.VarChar) { Value = Year },
                 };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBillTotalByBillHeading", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetMastersDropDown(string churchName, string Type)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@Type", SqlDbType.NVarChar) { Value = Type },  // No need for conversion
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetMastersDropDown", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        #endregion


        #region Baptism

        public static DataTable GetBaptismAllDeatils(string chruchName, string baptismNumber, string name, DateTime? dateOfBaptism, int pageNumber, int pageSize)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = chruchName },
                   
                    new SqlParameter("@BaptismNumber", SqlDbType.NVarChar) { Value = (object)baptismNumber ?? DBNull.Value },
                    new SqlParameter("@Name", SqlDbType.NVarChar) { Value = (object)name ?? DBNull.Value },
                    new SqlParameter("@DateOfBaptism", SqlDbType.Date) { Value = (object)dateOfBaptism ?? DBNull.Value }
                };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetAllBaptismRecords", parameters);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }





        public static DataTable GetFamilyNumbersByChurchName(string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                  new SqlParameter("@ChurchName", chruchName)
                };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetFamilyNumbersByChurchName", param);
            }
            catch (Exception ex)
            {
                
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        //public static int InsertBaptismDetails(XElement baptismDetails, string chruchName)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[1];
        //        param[0] = new SqlParameter("@BaptismDetailsXML", SqlDbType.Xml);
        //        param[0].Direction = ParameterDirection.Input;
        //        param[0].Value = Convert.ToString(baptismDetails);
        //        ServiceDBO obService = new ServiceDBO(chruchName, 0);
        //        return obService.InsetUpdateDeleteRecord("InsertBaptismDetails", param);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return 0;
        //    }
        //}
        public static int InsertBaptismDetails(XElement baptismDetails, string chruchName)
        {
            try
            {
                // Convert XElement to string for XML parameter
                string baptismDetailsXml = baptismDetails.ToString(SaveOptions.DisableFormatting);

                // Define the parameters for the stored procedure
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@BaptismDetailsXML", SqlDbType.Xml);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = baptismDetailsXml;

                param[1] = new SqlParameter("@ChruchName", SqlDbType.NVarChar, 100);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = chruchName;

                // Create an instance of ServiceDBO and call the method to execute the stored procedure
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.InsetUpdateDeleteRecord("InsertBaptismDetails", param);
            }
            catch (Exception ex)
            {
                // Log the exception
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        //public static int UpdateBaptismDetails(AddBaptismViewModel baptismDetails, int Id, string chruchNo)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[22];
        //        param[0] = new SqlParameter("@Id", SqlDbType.Int);
        //        param[0].Direction = ParameterDirection.Input;
        //        param[0].Value = Convert.ToString(Id);

        //        param[1] = new SqlParameter("@Age", SqlDbType.NVarChar);
        //        param[1].Direction = ParameterDirection.Input;
        //        param[1].Value = Convert.ToString(ReturnVal(baptismDetails.Age));

        //        param[2] = new SqlParameter("@ChurchName", SqlDbType.NVarChar);
        //        param[2].Direction = ParameterDirection.Input;
        //        param[2].Value = Convert.ToString(ReturnVal(baptismDetails.ChruchName));

        //        param[3] = new SqlParameter("@DOB", SqlDbType.Date);
        //        param[3].Direction = ParameterDirection.Input;
        //        param[3].Value = Convert.ToString(baptismDetails.DOB);

        //        param[4] = new SqlParameter("@DOBaptism", SqlDbType.Date);
        //        param[4].Direction = ParameterDirection.Input;
        //        param[4].Value = Convert.ToString(baptismDetails.DOBaptism);

        //        param[5] = new SqlParameter("@No", SqlDbType.NVarChar);
        //        param[5].Direction = ParameterDirection.Input;
        //        param[5].Value = Convert.ToString(ReturnVal(baptismDetails.No));

        //        param[6] = new SqlParameter("@PlaceOfBirth", SqlDbType.NVarChar);
        //        param[6].Direction = ParameterDirection.Input;
        //        param[6].Value = Convert.ToString(ReturnVal(baptismDetails.PlaceOfBirth));

        //        param[7] = new SqlParameter("@Name", SqlDbType.NVarChar);
        //        param[7].Direction = ParameterDirection.Input;
        //        param[7].Value = Convert.ToString(ReturnVal(baptismDetails.Name));

        //        param[8] = new SqlParameter("@MotherTongue", SqlDbType.NVarChar);
        //        param[8].Direction = ParameterDirection.Input;
        //        param[8].Value = Convert.ToString(ReturnVal(baptismDetails.MotherTongue));

        //        param[9] = new SqlParameter("@Sex", SqlDbType.NVarChar);
        //        param[9].Direction = ParameterDirection.Input;
        //        param[9].Value = Convert.ToString(ReturnVal(baptismDetails.Sex));

        //        param[10] = new SqlParameter("@FatherName", SqlDbType.NVarChar);
        //        param[10].Direction = ParameterDirection.Input;
        //        param[10].Value = Convert.ToString(ReturnVal(baptismDetails.FatherName));

        //        param[11] = new SqlParameter("@Sakrament", SqlDbType.NVarChar);
        //        param[11].Direction = ParameterDirection.Input;
        //        param[11].Value = Convert.ToString(ReturnVal(baptismDetails.Sakrament));

        //        param[12] = new SqlParameter("@MotherName", SqlDbType.NVarChar);
        //        param[12].Direction = ParameterDirection.Input;
        //        param[12].Value = Convert.ToString(ReturnVal(baptismDetails.MotherName));

        //        param[13] = new SqlParameter("@MotherSurName", SqlDbType.NVarChar);
        //        param[13].Direction = ParameterDirection.Input;
        //        param[13].Value = Convert.ToString(ReturnVal(baptismDetails.MotherSurName));

        //        param[14] = new SqlParameter("@Nationality", SqlDbType.NVarChar);
        //        param[14].Direction = ParameterDirection.Input;
        //        param[14].Value = Convert.ToString(ReturnVal(baptismDetails.Nationality));

        //        param[15] = new SqlParameter("@Domicile", SqlDbType.NVarChar);
        //        param[15].Direction = ParameterDirection.Input;
        //        param[15].Value = Convert.ToString(ReturnVal(baptismDetails.Domicile));

        //        param[16] = new SqlParameter("@Occupation", SqlDbType.NVarChar);
        //        param[16].Direction = ParameterDirection.Input;
        //        param[16].Value = Convert.ToString(ReturnVal(baptismDetails.Occupation));

        //        param[17] = new SqlParameter("@GodFather", SqlDbType.NVarChar);
        //        param[17].Direction = ParameterDirection.Input;
        //        param[17].Value = Convert.ToString(ReturnVal(baptismDetails.GodFather));

        //        param[18] = new SqlParameter("@GodMother", SqlDbType.NVarChar);
        //        param[18].Direction = ParameterDirection.Input;
        //        param[18].Value = Convert.ToString(ReturnVal(baptismDetails.GodMother));

        //        param[19] = new SqlParameter("@PlaceofBaptism", SqlDbType.NVarChar);
        //        param[19].Direction = ParameterDirection.Input;
        //        param[19].Value = Convert.ToString(ReturnVal(baptismDetails.PlaceofBaptism));

        //        param[20] = new SqlParameter("@Minister", SqlDbType.NVarChar);
        //        param[20].Direction = ParameterDirection.Input;
        //        param[20].Value = Convert.ToString(ReturnVal(baptismDetails.Minister));

        //        param[21] = new SqlParameter("@Remark", SqlDbType.NVarChar);
        //        param[21].Direction = ParameterDirection.Input;
        //        param[21].Value = Convert.ToString(ReturnVal(baptismDetails.Remark));

        //        param[22] = new SqlParameter("@BaptimalName", SqlDbType.NVarChar);
        //        param[22].Direction = ParameterDirection.Input;
        //        param[22].Value = Convert.ToString(ReturnVal(baptismDetails.BaptimalName));

        //        param[23] = new SqlParameter("@GodMotherParish", SqlDbType.NVarChar);
        //        param[23].Direction = ParameterDirection.Input;
        //        param[23].Value = Convert.ToString(ReturnVal(baptismDetails.GodMotherParish));

        //        param[24] = new SqlParameter("@GodFatherParish", SqlDbType.NVarChar);
        //        param[24].Direction = ParameterDirection.Input;
        //        param[24].Value = Convert.ToString(ReturnVal(baptismDetails.GodFatherParish));

        //        param[25] = new SqlParameter("@NameOfParishPrisest", SqlDbType.NVarChar);
        //        param[25].Direction = ParameterDirection.Input;
        //        param[25].Value = Convert.ToString(ReturnVal(baptismDetails.NameOfParishPrisest));

        //        param[26] = new SqlParameter("@SignOfPrisest", SqlDbType.NVarChar);
        //        param[26].Direction = ParameterDirection.Input;
        //        param[26].Value = Convert.ToString(ReturnVal(baptismDetails.SignOfPrisest));



        //        //param[1].Value = Convert.ToString(StudentDetails);
        //        ServiceDBO obService = new ServiceDBO(chruchNo, 0);
        //        return obService.InsetUpdateDeleteRecord("UpdateBaptismByID", param);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return 0;
        //    }
        //}


        public static int UpdateBaptismDetails(Models.Chruch.Baptism.BaptismRecord baptismDetails, string churchNo)
        {
            try
            {
                
                SqlParameter[] param = new SqlParameter[43];

                

              
                param[0] = new SqlParameter("@RegBaptismNo", SqlDbType.NVarChar, 50)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.RegBaptismNo ?? DBNull.Value
                };


                param[1] = new SqlParameter("@PlaceofBaptism", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.PlaceofBaptism ?? DBNull.Value
                };

                // Parameter for DateofBaptism
                param[2] = new SqlParameter("@DateofBaptism", SqlDbType.Date)
                {
                    Direction = ParameterDirection.Input,
                    Value = (baptismDetails.DateofBaptism.HasValue) ? (object)baptismDetails.DateofBaptism.Value : DBNull.Value
                };

                // Parameter for BaptismCountry
                param[3] = new SqlParameter("@BaptismCountry", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.BaptismCountry ?? DBNull.Value
                };

                // Parameter for Minister
                param[4] = new SqlParameter("@Minister", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.Minister ?? DBNull.Value
                };

                // Parameter for FirstName
                param[5] = new SqlParameter("@FirstName", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.FirstName ?? DBNull.Value
                };

                // Parameter for LastName
                param[6] = new SqlParameter("@LastName", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.LastName ?? DBNull.Value
                };

                // Parameter for DOB
                param[7] = new SqlParameter("@DOB", SqlDbType.Date)
                {
                    Direction = ParameterDirection.Input,
                    Value = (baptismDetails.DOB.HasValue) ? (object)baptismDetails.DOB.Value : DBNull.Value
                };

                // Parameter for Age
                param[8] = new SqlParameter("@Age", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Input,
                    Value = (baptismDetails.Age.HasValue) ? (object)baptismDetails.Age.Value : DBNull.Value
                };

                // Parameter for PlaceOfBirth
                param[9] = new SqlParameter("@PlaceOfBirth", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.PlaceOfBirth ?? DBNull.Value
                };

                // Parameter for Gender
                param[10] = new SqlParameter("@Gender", SqlDbType.NVarChar, 10)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.Gender ?? DBNull.Value
                };

                // Parameter for FatherName
                param[11] = new SqlParameter("@FatherName", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.FatherName ?? DBNull.Value
                };

                // Parameter for MotherName
                param[12] = new SqlParameter("@MotherName", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.MotherName ?? DBNull.Value
                };

                // Parameter for FReligion
                param[13] = new SqlParameter("@FReligion", SqlDbType.NVarChar, 50)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.FReligion ?? DBNull.Value
                };

                // Parameter for MReligion
                param[14] = new SqlParameter("@MReligion", SqlDbType.NVarChar, 50)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.MReligion ?? DBNull.Value
                };

                // Parameter for FDomicile
                param[15] = new SqlParameter("@FDomicile", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.FDomicile ?? DBNull.Value
                };

                // Parameter for MDomicile
                param[16] = new SqlParameter("@MDomicile", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.MDomicile ?? DBNull.Value
                };

                // Parameter for FOccupation
                param[17] = new SqlParameter("@FOccupation", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.FOccupation ?? DBNull.Value
                };

                // Parameter for MOccupation
                param[18] = new SqlParameter("@MOccupation", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.MOccupation ?? DBNull.Value
                };

                // Parameter for GodParent1
                param[19] = new SqlParameter("@GodParent1", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.GodParent1 ?? DBNull.Value
                };

                // Parameter for GodParent2
                param[20] = new SqlParameter("@GodParent2", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.GodParent2 ?? DBNull.Value
                };

                // Parameter for GodParentplace1
                param[21] = new SqlParameter("@GodParentplace1", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.GodParentplace1 ?? DBNull.Value
                };

                // Parameter for GodParentplace2
                param[22] = new SqlParameter("@GodParentplace2", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.GodParentplace2 ?? DBNull.Value
                };

                // Parameter for Notes
                param[23] = new SqlParameter("@Notes", SqlDbType.NVarChar, 1000)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.Notes ?? DBNull.Value
                };

                // Parameter for ConfirmationDate
                param[24] = new SqlParameter("@ConfirmationDate", SqlDbType.Date)
                {
                    Direction = ParameterDirection.Input,
                    Value = (baptismDetails.ConfirmationDate.HasValue) ? (object)baptismDetails.ConfirmationDate.Value : DBNull.Value
                };

                // Parameter for ConfirmationRegister
                param[25] = new SqlParameter("@ConfirmationRegister", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.ConfirmationRegister ?? DBNull.Value
                };

                // Parameter for ConfirmationPlace
                param[26] = new SqlParameter("@ConfirmationPlace", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.ConfirmationPlace ?? DBNull.Value
                };

                // Parameter for FhcDate
                param[27] = new SqlParameter("@FhcDate", SqlDbType.Date)
                {
                    Direction = ParameterDirection.Input,
                    Value = (baptismDetails.FhcDate.HasValue) ? (object)baptismDetails.FhcDate.Value : DBNull.Value
                };

                // Parameter for FhcRegister
                param[28] = new SqlParameter("@FhcRegister", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.FhcRegister ?? DBNull.Value
                };

                // Parameter for FhcPlace
                param[29] = new SqlParameter("@FhcPlace", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.FhcPlace ?? DBNull.Value
                };

                // Parameter for MarriageDate
                param[30] = new SqlParameter("@MarriageDate", SqlDbType.Date)
                {
                    Direction = ParameterDirection.Input,
                    Value = (baptismDetails.MarriageDate.HasValue) ? (object)baptismDetails.MarriageDate.Value : DBNull.Value
                };

                // Parameter for MarriedInParish
                param[31] = new SqlParameter("@MarriedInParish", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Input,
                    Value = baptismDetails.MarriedInParish
                };

                // Parameter for MarriedRegister
                param[32] = new SqlParameter("@MarriedRegister", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.MarriedRegister ?? DBNull.Value
                };

                // Parameter for MarriagePlace
                param[33] = new SqlParameter("@MarriagePlace", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.MarriagePlace ?? DBNull.Value
                };

                // Parameter for Spouse
                param[34] = new SqlParameter("@Spouse", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.Spouse ?? DBNull.Value
                };

                // Parameter for DeathDate
                param[35] = new SqlParameter("@DeathDate", SqlDbType.Date)
                {
                    Direction = ParameterDirection.Input,
                    Value = (baptismDetails.DeathDate.HasValue) ? (object)baptismDetails.DeathDate.Value : DBNull.Value
                };

                // Parameter for DeathRegister
                param[36] = new SqlParameter("@DeathRegister", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.DeathRegister ?? DBNull.Value
                };

                // Parameter for DeathPlace
                param[37] = new SqlParameter("@DeathPlace", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.DeathPlace ?? DBNull.Value
                };

                // Parameter for SocialOccupation
                param[38] = new SqlParameter("@SocialOccupation", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.SocialOccupation ?? DBNull.Value
                };

                // Parameter for Community
                param[39] = new SqlParameter("@Community", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.Community ?? DBNull.Value
                };

                // Parameter for Remark1
                param[40] = new SqlParameter("@Remark1", SqlDbType.NVarChar, 1000)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.Remark1 ?? DBNull.Value
                };

                // Parameter for Remark2
                param[41] = new SqlParameter("@Remark2", SqlDbType.NVarChar, 1000)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.Remark2 ?? DBNull.Value
                };

                // Parameter for ChurchName
                param[42] = new SqlParameter("@ChurchName", SqlDbType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Input,
                    Value = (object)baptismDetails.chruchName ?? DBNull.Value
                };

                // Use ServiceDBO to execute the stored procedure
                ServiceDBO obService = new ServiceDBO(churchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateBaptismRecordByRegBaptismNo", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetViewPreCertificates(string id, string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.VarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBaptismCertificateDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetViewCertificates(string id, string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.VarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetCertificateDetails2", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        public static DataTable GetBaptismRecordList(string chruchName, string RegBaptismNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@RegBaptismNo", SqlDbType.VarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(RegBaptismNo);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBaptismRecordByRegBaptismNo", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetBaptismDetailsByNo(string chruchName, string No)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@No", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(No));
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBaptismDetailsByNo", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetBaptismDetailsByName(string chruchName, string RegBaptismNo)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@RegBaptismNo", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + RegBaptismNo + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBaptismDetailsByIDNew", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetBaptismDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBaptismDetailsByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable DeleteGetDataTableBaptism(string churchName, string regBaptismNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegBaptismNo", SqlDbType.NVarChar)
            {
                Direction = ParameterDirection.Input,
                Value = regBaptismNo
            }
                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("DeleteBaptismByRegBaptismNo", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Consider returning null if no data is expected
            }
        }

        #endregion

        #region Subscription

        public static int InsertFeeDetails(ConfigureBillAmount feeModel, string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                   new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = feeModel.ChurchName ?? (object)DBNull.Value },
                   new SqlParameter("@FeeHeading", SqlDbType.NVarChar) { Value = feeModel.BillHeading ?? (object)DBNull.Value },
                   new SqlParameter("@IsActive", SqlDbType.Bit) { Value = feeModel.IsActive },
                   new SqlParameter("@Amount", SqlDbType.Decimal) { Value = feeModel.Amount },
                   new SqlParameter("@Year", SqlDbType.NVarChar) { Value = feeModel.Year ?? (object)DBNull.Value }
                };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.InsetUpdateDeleteRecord("InsertFeeDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetHeadingfromFeeHeading(string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[0];
                ServiceDBO obService = new ServiceDBO(chruchName, 0);

                return obService.Return_DataTable("GetTopFeeHeadings", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();

            }
        }

        public static DataTable GetFeeDetailsByFamilyNumber(string familyNumber, string chruchName)
        {
            try
            {
                
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@FamilyNumber", SqlDbType.NVarChar);
                param[0].Value = "%" + familyNumber + "%";
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetFeeDetailsByFamilyNumber", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetFeeHeadingDetails(string feeHeadingId, string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@FeeHeadingId", SqlDbType.NVarChar);
                param[0].Value = feeHeadingId;

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetFeeHeadingDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable FeeHeadingExists(string year, string feeHeading)
        {
            try
            {
                var chruchName = 1;
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Year", SqlDbType.NVarChar) { Value = year };
                param[1] = new SqlParameter("@FeeHeading", SqlDbType.NVarChar) { Value = feeHeading };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("CheckFeeHeadingExists", param);
            }
            catch (Exception ex)
            {

                ErrorLogException.LogError(ex);
                throw;
            }
        }

        public static int SaveDetailsBilling(DetailsBilling detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@FamilyNumber", SqlDbType.NVarChar) { Value = detailsBilling.FamilyNumber ?? (object)DBNull.Value },
            new SqlParameter("@TotalAmount", SqlDbType.Decimal) { Value = detailsBilling.TotalAmount },
            new SqlParameter("@ReceivedAmount", SqlDbType.Decimal) { Value = detailsBilling.ReceivedAmount },
            new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = detailsBilling.DueAmount },
            new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.Year ?? (object)DBNull.Value }
                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertDetailsBilling", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int SaveupdateSubscriptionBill(BillDetailsViweModel detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillDetailId", SqlDbType.Int) { Value = detailsBilling.BillDetailId},
                    new SqlParameter("@BillId", SqlDbType.Int) { Value = detailsBilling.BillId},
                    new SqlParameter("@memberId", SqlDbType.Int) { Value = detailsBilling.FamilyId},
                    new SqlParameter("@Heading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@SubHeading", SqlDbType.NVarChar) { Value = string.Join(",", detailsBilling.SelectedBillHeadings)},
                    new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.Year ?? (object)DBNull.Value },
                    new SqlParameter("@BillAmount", SqlDbType.Decimal) { Value = detailsBilling.ToPayAmount},
                    new SqlParameter("@Total", SqlDbType.Decimal) { Value = detailsBilling.TotalAmount },
                    new SqlParameter("@Discount", SqlDbType.Decimal) { Value = detailsBilling.Discount},
                    new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = detailsBilling.PaidAmount },
                    new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = detailsBilling.DueAmount},
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value = detailsBilling.PaymentMode},
                    new SqlParameter("@PaidDate", SqlDbType.Date) { Value = detailsBilling.PaidDate},
                    new SqlParameter("@BillGeneratedBy", SqlDbType.NVarChar) { Value = detailsBilling.BillGeneratedBy },
                    new SqlParameter("@CreatedDate", SqlDbType.Date) { Value = DateTime.Now },
                    new SqlParameter("@createdBy", SqlDbType.NVarChar) { Value = detailsBilling.CreatedBy },


                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertSubscriptionBill", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int SaveupdateBaptismBill(BillDetailsViweModel detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillDetailId", SqlDbType.Int) { Value = detailsBilling.BillDetailId},
                    new SqlParameter("@BillId", SqlDbType.Int) { Value = detailsBilling.BillId},
                    new SqlParameter("@memberId", SqlDbType.NVarChar) { Value = detailsBilling.StringIdForOtherTypeBil},
                    new SqlParameter("@Heading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@SubHeading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.Year ?? (object)DBNull.Value },
                    new SqlParameter("@BillAmount", SqlDbType.Decimal) { Value = detailsBilling.ToPayAmount},
                    new SqlParameter("@Total", SqlDbType.Decimal) { Value = detailsBilling.TotalAmount },
                    new SqlParameter("@Discount", SqlDbType.Decimal) { Value = detailsBilling.Discount},
                    new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = detailsBilling.PaidAmount },
                    new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = detailsBilling.DueAmount},
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value = detailsBilling.PaymentMode},
                    new SqlParameter("@PaidDate", SqlDbType.Date) { Value = detailsBilling.PaidDate},
                    new SqlParameter("@BillGeneratedBy", SqlDbType.NVarChar) { Value = detailsBilling.BillGeneratedBy },
                    new SqlParameter("@CreatedDate", SqlDbType.Date) { Value = DateTime.Now },
                    new SqlParameter("@createdBy", SqlDbType.NVarChar) { Value = detailsBilling.CreatedBy },


                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertBaptismBill", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int SaveupdateMarriageBill(BillDetailsViweModel detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillDetailId", SqlDbType.Int) { Value = detailsBilling.BillDetailId},
                    new SqlParameter("@MarriageId", SqlDbType.Int) { Value = detailsBilling.FamilyId,},
                    new SqlParameter("@BillId", SqlDbType.Int) { Value = detailsBilling.BillId},
                    new SqlParameter("@MemberId", SqlDbType.NVarChar) { Value = detailsBilling.StringIdForOtherTypeBil},
                    new SqlParameter("@Heading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@SubHeading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.Year ?? (object)DBNull.Value },
                    new SqlParameter("@BillAmount", SqlDbType.Decimal) { Value = detailsBilling.ToPayAmount},
                    new SqlParameter("@Total", SqlDbType.Decimal) { Value = detailsBilling.TotalAmount },
                    new SqlParameter("@Discount", SqlDbType.Decimal) { Value = detailsBilling.Discount},
                    new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = detailsBilling.PaidAmount },
                    new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = detailsBilling.DueAmount},
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value = detailsBilling.PaymentMode},
                    new SqlParameter("@PaidDate", SqlDbType.Date) { Value = detailsBilling.PaidDate},
                    new SqlParameter("@BillGeneratedBy", SqlDbType.NVarChar) { Value = detailsBilling.BillGeneratedBy },
                    new SqlParameter("@CreatedDate", SqlDbType.Date) { Value = DateTime.Now },
                    new SqlParameter("@createdBy", SqlDbType.NVarChar) { Value = detailsBilling.CreatedBy },


                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertMarriageBill", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int SaveupdateBurialBill(BillDetailsViweModel detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillDetailId", SqlDbType.Int) { Value = detailsBilling.BillDetailId},
                    new SqlParameter("@No", SqlDbType.Int) { Value = detailsBilling.FamilyId,},
                    new SqlParameter("@BillId", SqlDbType.Int) { Value = detailsBilling.BillId},
                    new SqlParameter("@MemberId", SqlDbType.NVarChar) { Value = detailsBilling.StringIdForOtherTypeBil},
                    new SqlParameter("@Heading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@SubHeading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.Year ?? (object)DBNull.Value },
                    new SqlParameter("@BillAmount", SqlDbType.Decimal) { Value = detailsBilling.ToPayAmount},
                    new SqlParameter("@Total", SqlDbType.Decimal) { Value = detailsBilling.TotalAmount },
                    new SqlParameter("@Discount", SqlDbType.Decimal) { Value = detailsBilling.Discount},
                    new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = detailsBilling.PaidAmount },
                    new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = detailsBilling.DueAmount},
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value = detailsBilling.PaymentMode},
                    new SqlParameter("@PaidDate", SqlDbType.Date) { Value = detailsBilling.PaidDate},
                    new SqlParameter("@BillGeneratedBy", SqlDbType.NVarChar) { Value = detailsBilling.BillGeneratedBy },
                    new SqlParameter("@CreatedDate", SqlDbType.Date) { Value = DateTime.Now },
                    new SqlParameter("@createdBy", SqlDbType.NVarChar) { Value = detailsBilling.CreatedBy },


                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertBurialBill", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int SaveupdateHolyCommunionBill(BillDetailsViweModel detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillDetailId", SqlDbType.Int) { Value = detailsBilling.BillDetailId},
                    new SqlParameter("@Id", SqlDbType.Int) { Value = detailsBilling.FamilyId,},
                    new SqlParameter("@BillId", SqlDbType.Int) { Value = detailsBilling.BillId},
                    new SqlParameter("@MemberId", SqlDbType.NVarChar) { Value = detailsBilling.StringIdForOtherTypeBil},
                    new SqlParameter("@Heading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@SubHeading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.Year ?? (object)DBNull.Value },
                    new SqlParameter("@BillAmount", SqlDbType.Decimal) { Value = detailsBilling.ToPayAmount},
                    new SqlParameter("@Total", SqlDbType.Decimal) { Value = detailsBilling.TotalAmount },
                    new SqlParameter("@Discount", SqlDbType.Decimal) { Value = detailsBilling.Discount},
                    new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = detailsBilling.PaidAmount },
                    new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = detailsBilling.DueAmount},
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value = detailsBilling.PaymentMode},
                    new SqlParameter("@PaidDate", SqlDbType.Date) { Value = detailsBilling.PaidDate},
                    new SqlParameter("@BillGeneratedBy", SqlDbType.NVarChar) { Value = detailsBilling.BillGeneratedBy },
                    new SqlParameter("@CreatedDate", SqlDbType.Date) { Value = DateTime.Now },
                    new SqlParameter("@createdBy", SqlDbType.NVarChar) { Value = detailsBilling.CreatedBy },


                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertHolyCommunionBill", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int SaveupdateConfirmationBill(BillDetailsViweModel detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillDetailId", SqlDbType.Int) { Value = detailsBilling.BillDetailId},
                    new SqlParameter("@Id", SqlDbType.Int) { Value = detailsBilling.FamilyId,},
                    new SqlParameter("@BillId", SqlDbType.Int) { Value = detailsBilling.BillId},
                    new SqlParameter("@MemberId", SqlDbType.NVarChar) { Value = detailsBilling.StringIdForOtherTypeBil},
                    new SqlParameter("@Heading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@SubHeading", SqlDbType.NVarChar) { Value = detailsBilling.BillHeading},
                    new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.Year ?? (object)DBNull.Value },
                    new SqlParameter("@BillAmount", SqlDbType.Decimal) { Value = detailsBilling.ToPayAmount},
                    new SqlParameter("@Total", SqlDbType.Decimal) { Value = detailsBilling.TotalAmount },
                    new SqlParameter("@Discount", SqlDbType.Decimal) { Value = detailsBilling.Discount},
                    new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = detailsBilling.PaidAmount },
                    new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = detailsBilling.DueAmount},
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value = detailsBilling.PaymentMode},
                    new SqlParameter("@PaidDate", SqlDbType.Date) { Value = detailsBilling.PaidDate},
                    new SqlParameter("@BillGeneratedBy", SqlDbType.NVarChar) { Value = detailsBilling.BillGeneratedBy },
                    new SqlParameter("@CreatedDate", SqlDbType.Date) { Value = DateTime.Now },
                    new SqlParameter("@createdBy", SqlDbType.NVarChar) { Value = detailsBilling.CreatedBy },


                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertConfirmationBill", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int SaveupdateMassBookingBill(MassBookingView detailsBilling, string churchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillDetailId", SqlDbType.Int) { Value = detailsBilling.billDetailsViweModel.BillDetailId},
                    new SqlParameter("@BillId", SqlDbType.Int) { Value = detailsBilling.billDetailsViweModel.BillId},
                    new SqlParameter("@memberId", SqlDbType.Int) { Value = detailsBilling.billDetailsViweModel.FamilyId},
                    new SqlParameter("@Heading", SqlDbType.NVarChar) { Value = detailsBilling.massBooking.MassBookingOffer},
                    new SqlParameter("@SubHeading", SqlDbType.NVarChar) { Value = detailsBilling.massBooking.MassBookingOffer},
                    new SqlParameter("@Year", SqlDbType.NVarChar) { Value = detailsBilling.massBooking.Year ?? (object)DBNull.Value },
                    new SqlParameter("@BillAmount", SqlDbType.Decimal) { Value = detailsBilling.billDetailsViweModel.ToPayAmount},
                    new SqlParameter("@Total", SqlDbType.Decimal) { Value = detailsBilling.billDetailsViweModel.TotalAmount },
                    new SqlParameter("@Discount", SqlDbType.Decimal) { Value = 0},
                    new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = detailsBilling.billDetailsViweModel.PaidAmount },
                    new SqlParameter("@DueAmount", SqlDbType.Decimal) { Value = 0},
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value = detailsBilling.massBooking.PaymentMode},
                    //new SqlParameter("@PaidDate", SqlDbType.Date) { Value = detailsBilling.billDetailsViweModel.PaidDate},
                    new SqlParameter("@BillGeneratedBy", SqlDbType.NVarChar) { Value = detailsBilling.billDetailsViweModel.BillGeneratedBy },
                    //new SqlParameter("@CreatedDate", SqlDbType.Date) { Value = DateTime.Now },
                    new SqlParameter("@createdBy", SqlDbType.NVarChar) { Value = detailsBilling.billDetailsViweModel.CreatedBy },
                    new SqlParameter("@MassBookingName", SqlDbType.NVarChar) { Value = detailsBilling.massBooking.MassBookingName },
                    new SqlParameter("@MassBookingDate", SqlDbType.NVarChar) { Value = detailsBilling.massBooking.MassBookingDate.ToString("dd/MM/yyyy") },
                    new SqlParameter("@MassBookingTime", SqlDbType.Int) { Value = detailsBilling.massBooking.MassBookingTime },
                    new SqlParameter("@Remark", SqlDbType.NVarChar) { Value = detailsBilling.massBooking.Intension },
                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);

                return obService.InsetUpdateDeleteRecord("InsertMassBookingBill", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable PrintBillReportView(string familyNumber, string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@FamilyNumber", SqlDbType.NVarChar);
                param[0].Value = familyNumber;

                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBillReportView", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); 
            }
        }



        #endregion

        #region Burial
        public static int InsertBurialDetails(AddBurialViewModel burialModel, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[31];

                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.ChruchName)) };
                param[1] = new SqlParameter("@Name", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Name)) };
                param[2] = new SqlParameter("@Sex", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Sex)) };
                param[3] = new SqlParameter("@Age", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Age)) };
                param[4] = new SqlParameter("@FatherName", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.FatherName)) };
                param[5] = new SqlParameter("@MotherName", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.MotherName)) };
                param[6] = new SqlParameter("@PartnerName", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.PartnerName)) };
                param[7] = new SqlParameter("@Residence", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Residence)) };
                param[8] = new SqlParameter("@Community", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Community)) };
                param[9] = new SqlParameter("@DateOfDeath", SqlDbType.Date) { Value = burialModel.DateOfDeath != DateTime.MinValue ? (object)burialModel.DateOfDeath : DBNull.Value };
                param[10] = new SqlParameter("@DateOfBurial", SqlDbType.Date) { Value = burialModel.DateOfBurial != DateTime.MinValue ? (object)burialModel.DateOfBurial : DBNull.Value };
                param[11] = new SqlParameter("@Cemetery", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Cemetery)) };
                param[12] = new SqlParameter("@Minister", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Minister)) };
                param[13] = new SqlParameter("@Remarks", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Remarks)) };
                param[14] = new SqlParameter("@ParishPrist", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.ParishPrist)) };
                param[15] = new SqlParameter("@DateOfDeathStr", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.DateOfDeathStr)) };
                param[16] = new SqlParameter("@DateOfBurialStr", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.DateOfBurialStr)) };
                param[17] = new SqlParameter("@PlaceOfBirth", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.PlaceOfBirth)) };
                param[18] = new SqlParameter("@PlaceOfBurial", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.PlaceOfBurial)) };
                param[19] = new SqlParameter("@No", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.No)) };
                param[20] = new SqlParameter("@Profession", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Profession)) };
                param[21] = new SqlParameter("@FamilyNoInParishReg", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.FamilyNoInParishReg)) };
                param[22] = new SqlParameter("@ParishDioOfOrigin", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.ParishDioOfOrigin)) };
                param[23] = new SqlParameter("@Confession", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.Confession)) };
                param[24] = new SqlParameter("@HolyCommunion", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.HolyCommunion)) };
                param[25] = new SqlParameter("@AnointingOfSick", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.AnointingOfSick)) };
                param[26] = new SqlParameter("@CauseOfDeath", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.CauseOfDeath)) };
                param[27] = new SqlParameter("@PlaceBurial", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.PlaceBurial)) };
                param[28] = new SqlParameter("@MotherTongue", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.MotherTongue)) };
                param[28] = new SqlParameter("@MotherTongue", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(burialModel.MotherTongue)) };
                param[29] = new SqlParameter("@DOB", SqlDbType.Date) { Value = burialModel.DOB != DateTime.MinValue ? (object)burialModel.DOB : DBNull.Value };


                // Assuming there's an output parameter for the burial record ID
                param[30] = new SqlParameter("@id", SqlDbType.Int) { Direction = ParameterDirection.Output };

                // Calling the service to insert the record
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertBurialDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        public static DataTable GetBurialDetailsByNo(string chruchName, string No)
        {

            try
            {

                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@No", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(No);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBurialDetailsByNo", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }


        public static DataTable GetBurialDetailsByName(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBurialDetailsByName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }
        public static DataTable GetAllBurialDetails(string chruchName, string Name,string placeofBirth,string DateofBurial,string DateofDeath,string placeofBurial )
        {

            try
            {
                SqlParameter[] param = new SqlParameter[]
                 {
                   new SqlParameter("@Name", SqlDbType.NVarChar) { Value =@Name ?? (object)DBNull.Value },
                   new SqlParameter("@PlaceOfBirth", SqlDbType.NVarChar) { Value = placeofBirth ?? (object)DBNull.Value },
                   new SqlParameter("@DateofDeath", SqlDbType.NVarChar) { Value = (DateofDeath) },
                   new SqlParameter("@PlaceOfBurial", SqlDbType.NVarChar) { Value = placeofBurial },
                   new SqlParameter("@DateOfBurial", SqlDbType.NVarChar) { Value = DateofBurial ?? (object)DBNull.Value }
                 };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetAllBurialDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetBurialDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBurialDetailsByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetHOFDetailsByID(string chruchName, string id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetHOFDetailsByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        public static DataTable GetFamilyDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetFamilyDetailsByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static int UpdateBurialDetails(AddBurialViewModel burialDetails, int Id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[26];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(Id);

                param[1] = new SqlParameter("@Age", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(burialDetails.Age));

                param[2] = new SqlParameter("@ChurchName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(burialDetails.ChruchName));

                param[3] = new SqlParameter("@Cemetery", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(burialDetails.Cemetery));

                param[4] = new SqlParameter("@Community", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(burialDetails.Community));

                param[5] = new SqlParameter("@DateOfBurial", SqlDbType.Date);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(burialDetails.DateOfBurial);

                param[6] = new SqlParameter("@DateOfDeath", SqlDbType.Date);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(burialDetails.DateOfDeath);

                param[7] = new SqlParameter("@FatherName", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(burialDetails.FatherName));

                param[8] = new SqlParameter("@Minister", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(burialDetails.Minister));

                param[9] = new SqlParameter("@MotherName", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(burialDetails.MotherName));

                param[10] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(burialDetails.Name));

                param[11] = new SqlParameter("@No", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(burialDetails.No));

                param[12] = new SqlParameter("@ParishPrist", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                param[12].Value = Convert.ToString(ReturnVal(burialDetails.ParishPrist));

                param[13] = new SqlParameter("@PartnerName", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(burialDetails.PartnerName));

                param[14] = new SqlParameter("@Remarks", SqlDbType.NVarChar);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString(ReturnVal(burialDetails.Remarks));

                param[15] = new SqlParameter("@Residence", SqlDbType.NVarChar);
                param[15].Direction = ParameterDirection.Input;
                param[15].Value = Convert.ToString(ReturnVal(burialDetails.Residence));

                param[16] = new SqlParameter("@Sex", SqlDbType.NVarChar);
                param[16].Direction = ParameterDirection.Input;
                param[16].Value = Convert.ToString(ReturnVal(burialDetails.Sex));

                param[17] = new SqlParameter("@PlaceOfBirth", SqlDbType.NVarChar);
                param[17].Direction = ParameterDirection.Input;
                param[17].Value = Convert.ToString(ReturnVal(burialDetails.PlaceOfBirth));

                param[18] = new SqlParameter("@PlaceOfBurial", SqlDbType.NVarChar);
                param[18].Direction = ParameterDirection.Input;
                param[18].Value = Convert.ToString(ReturnVal(burialDetails.PlaceOfBurial));

                param[19] = new SqlParameter("@Profession", SqlDbType.NVarChar);
                param[19].Direction = ParameterDirection.Input;
                param[19].Value = Convert.ToString(ReturnVal(burialDetails.Profession));

                param[20] = new SqlParameter("@FamilyNoInParishReg", SqlDbType.NVarChar);
                param[20].Direction = ParameterDirection.Input;
                param[20].Value = Convert.ToString(ReturnVal(burialDetails.FamilyNoInParishReg));



                param[21] = new SqlParameter("@ParishDioOfOrigin", SqlDbType.NVarChar);
                param[21].Direction = ParameterDirection.Input;
                param[21].Value = Convert.ToString(ReturnVal(burialDetails.ParishDioOfOrigin));

                param[22] = new SqlParameter("@Confession", SqlDbType.NVarChar);
                param[22].Direction = ParameterDirection.Input;
                param[22].Value = Convert.ToString(ReturnVal(burialDetails.Confession));

                param[23] = new SqlParameter("@HolyCommunion", SqlDbType.NVarChar);
                param[23].Direction = ParameterDirection.Input;
                param[23].Value = Convert.ToString(ReturnVal(burialDetails.HolyCommunion));

                param[24] = new SqlParameter("@AnointingOfSick", SqlDbType.NVarChar);
                param[24].Direction = ParameterDirection.Input;
                param[24].Value = Convert.ToString(ReturnVal(burialDetails.AnointingOfSick));

                param[25] = new SqlParameter("@CauseOfDeath", SqlDbType.NVarChar);
                param[25].Direction = ParameterDirection.Input;
                param[25].Value = Convert.ToString(ReturnVal(burialDetails.CauseOfDeath));

                //param[1].Value = Convert.ToString(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateBurialById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable DeleteGetDataTableBurial(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("DeleteBurialByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        #endregion

        #region Family

        public static DataTable GetFamilyAllDeatils(string churchName, string nameOfTheFamilyHead, string registrationNumber, string phoneNo, int pageNumber, int pageSize,string ZoneCode, string ZoneName)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@NameOfTheFamilyHead", SqlDbType.NVarChar) { Value = (object)nameOfTheFamilyHead ?? DBNull.Value },
                    new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar) { Value = (object)registrationNumber ?? DBNull.Value },
                    new SqlParameter("@PhoneNo", SqlDbType.NVarChar) { Value = (object)phoneNo ?? DBNull.Value },
                    new SqlParameter("@ZoneCode", SqlDbType.NVarChar) { Value =(object)ZoneCode ??DBNull.Value },
                    new SqlParameter("@ZoneName", SqlDbType.NVarChar) { Value = (object)ZoneName??DBNull.Value}
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetAllFamilyRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }


        public static int InsertHeadOfFamilyDetails(AddFamilyHeadViewModel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[25];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[1] = new SqlParameter("@Surname", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.Surname));

                param[2] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));

                param[3] = new SqlParameter("@Ethnicity", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.Ethnicity));

                param[4] = new SqlParameter("@OfficePhoneNo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.OfficePhoneNo));

                param[5] = new SqlParameter("@PersonalPhoneNo", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.PersonalPhoneNo));

                param[6] = new SqlParameter("@DoorNo", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(familyHeadDetails.DoorNo));

                param[7] = new SqlParameter("@StreetNo", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(familyHeadDetails.StreetNo));

                param[8] = new SqlParameter("@State", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(familyHeadDetails.State));

                param[9] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(familyHeadDetails.Zone));

                param[10] = new SqlParameter("@OfficeEmail", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(familyHeadDetails.OfficeEmail));

                param[11] = new SqlParameter("@PersonalEmail", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(familyHeadDetails.PersonalEmail));

                param[12] = new SqlParameter("@DocAttached", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                param[12].Value = Convert.ToString(ReturnVal(familyHeadDetails.DocAttached));

                param[13] = new SqlParameter("@AddtionalInfo", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(familyHeadDetails.AddtionalInfo));

                param[14] = new SqlParameter("@ExtraordinaryPersons", SqlDbType.NVarChar);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString(ReturnVal(familyHeadDetails.ExtraordinaryPersons));

                param[15] = new SqlParameter("@Residence", SqlDbType.NVarChar);
                param[15].Direction = ParameterDirection.Input;
                param[15].Value = Convert.ToString(ReturnVal(familyHeadDetails.Residence));

                param[16] = new SqlParameter("@FormerParishBook", SqlDbType.NVarChar);
                param[16].Direction = ParameterDirection.Input;
                param[16].Value = Convert.ToString(ReturnVal(familyHeadDetails.FormerParishBook));

                param[17] = new SqlParameter("@YearofjoiningOLSHParish", SqlDbType.Date);
                param[17].Direction = ParameterDirection.Input;
                if (familyHeadDetails.YearofjoiningOLSHParish == DateTime.MinValue)
                {
                    param[17].Value = Convert.ToString(familyHeadDetails.YearofjoiningOLSHParish);
                }
                else
                {
                    param[17].Value = Convert.ToString(familyHeadDetails.YearofjoiningOLSHParish);
                }

                param[18] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[18].Direction = ParameterDirection.Input;
                param[18].Value = Convert.ToString(ReturnVal(familyHeadDetails.Status));

                param[19] = new SqlParameter("@OtherDetails", SqlDbType.NVarChar);
                param[19].Direction = ParameterDirection.Input;
                param[19].Value = Convert.ToString(ReturnVal(familyHeadDetails.OtherDetails));

                param[20] = new SqlParameter("@ZoneName", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(familyHeadDetails.ZoneName)) };
                param[21] = new SqlParameter("@ZoneCode", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(familyHeadDetails.ZoneCode)) };
                param[22] = new SqlParameter("@ZonePatron", SqlDbType.NVarChar) { Value = Convert.ToString(ReturnVal(familyHeadDetails.ZonePatron)) };
                param[23] = new SqlParameter("@id", SqlDbType.Int) { Direction = ParameterDirection.Output };
                param[24] = new SqlParameter("@FamilyNumber", SqlDbType.NVarChar) { Value = familyHeadDetails.FamilyNumber };


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertHeadOfFamilyDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        public static int InsertHeadFamilyDetails(HeadFamilyModel familyModel, string chruchName)
        {
            try
            {
                // Initialize a list to hold SqlParameter objects
                List<SqlParameter> parameters = new List<SqlParameter>();

                // Create and add SqlParameter objects to the list
                parameters.Add(new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar) { Value = (object)familyModel.RegistrationNumber ?? DBNull.Value });
                parameters.Add(new SqlParameter("@HeadName", SqlDbType.NVarChar) { Value = (object)familyModel.HeadName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PhoneNumber", SqlDbType.NVarChar) { Value = (object)familyModel.PhoneNumber ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PersonalEmail", SqlDbType.NVarChar) { Value = (object)familyModel.PersonalEmail ?? DBNull.Value });

                // Handle DateOfRegistration with explicit if-else
                SqlParameter dateOfRegistrationParam = new SqlParameter("@DateOfRegistration", SqlDbType.DateTime);
                SqlParameter dateOfLeavingParam = new SqlParameter("@DateOFLeaving", SqlDbType.DateTime);
                if (familyModel.DateOfRegistration != DateTime.MinValue)
                {
                    dateOfRegistrationParam.Value = familyModel.DateOfRegistration;
                }
                else
                {
                    dateOfRegistrationParam.Value = DBNull.Value;
                }
                if (familyModel.DateOfLeaving != DateTime.MinValue)
                {
                    dateOfLeavingParam.Value = familyModel.DateOfLeaving;
                }
                else
                {
                    dateOfLeavingParam.Value = DBNull.Value;
                }
                parameters.Add(dateOfRegistrationParam);
                parameters.Add(dateOfLeavingParam);
                // Add the rest of the parameters
                parameters.Add(new SqlParameter("@HeadNativeParish", SqlDbType.NVarChar) { Value = (object)familyModel.HeadNativeParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PreviousParish", SqlDbType.NVarChar) { Value = (object)familyModel.PreviousParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Ethnicity", SqlDbType.NVarChar) { Value = (object)familyModel.Ethnicity ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Residence", SqlDbType.NVarChar) { Value = (object)familyModel.Residence ?? DBNull.Value });
                parameters.Add(new SqlParameter("@LanguageCommunity", SqlDbType.NVarChar) { Value = (object)familyModel.LanguageCommunity ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)familyModel.Zone ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.NVarChar) { Value = (object)familyModel.ZoneCode ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ZonePatron", SqlDbType.NVarChar) { Value = (object)familyModel.ZonePatron ?? DBNull.Value });
                parameters.Add(new SqlParameter("@DoorNo", SqlDbType.NVarChar) { Value = (object)familyModel.DoorNo ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Street", SqlDbType.NVarChar) { Value = (object)familyModel.Street ?? DBNull.Value });
                parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar) { Value = (object)familyModel.State ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PinCode", SqlDbType.NVarChar) { Value = (object)familyModel.PinCode ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ZoneBcc", SqlDbType.NVarChar) { Value = (object)familyModel.ZoneBcc ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentDoorNo", SqlDbType.NVarChar) { Value = (object)familyModel.PermanentDoorNo ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentStreet", SqlDbType.NVarChar) { Value = (object)familyModel.PermanentStreet ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentState", SqlDbType.NVarChar) { Value = (object)familyModel.PermanentState ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentPin", SqlDbType.NVarChar) { Value = (object)familyModel.PermanentPin ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentZoneBcc", SqlDbType.NVarChar) { Value = (object)familyModel.PermanentZoneBcc ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Notes", SqlDbType.NVarChar) { Value = (object)familyModel.Notes ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = (object)familyModel.ChurchName ?? DBNull.Value });

                // Add table-valued parameter for family members
                var tvpFamilyMembers = new SqlParameter
                {
                    ParameterName = "@FamilyMembers",
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "dbo.FamilyMemberType",
                    Value = CreateFamilyMemberDataTable(familyModel.FamilyMembers)
                };
                parameters.Add(tvpFamilyMembers);

                // Convert List to SqlParameter[]
                SqlParameter[] paramArray = parameters.ToArray();

                // Execute the stored procedure using the data access layer
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.InsetUpdateDeleteRecord("InsertHeadFamilyDetail", paramArray);
            }
            catch (Exception ex)
            {
                // Log the exception
                ErrorLogException.LogError(ex);
                return 0; // Return 0 to indicate failure
            }
        }

        private static object CreateFamilyMemberDataTable(List<Models.Chruch.Family.FamilyMember> familyMembers,SqlTriggerAttribute sqlTriggerAttribute)
        {
            throw new NotImplementedException();
        }

        private static DataTable CreateFamilyMemberDataTable(List<Models.Chruch.Family.FamilyMember> familyMembers)
        {
            var table = new DataTable();
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Gender", typeof(string));
            table.Columns.Add("Relationship", typeof(string));
            table.Columns.Add("IsFamilyHead", typeof(bool));

            if (familyMembers != null)
            {
                foreach (var member in familyMembers)
                {
                    if (!string.IsNullOrWhiteSpace(member.Name)) // Check if Name is not null or whitespace
                    {
                        table.Rows.Add(
                            member.Name ?? (object)DBNull.Value,
                            member.Gender ?? (object)DBNull.Value,
                            member.Relationship ?? (object)DBNull.Value,
                            member.IsFamilyHead
                        );
                    }
                }
            }

            return table;
        }

        public static int InsertFamilyDetails(AddFamilyViewModel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[34];
                param[0] = new SqlParameter("@HOFID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToInt32((familyHeadDetails.CertificatesNo));

                param[1] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[2] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));

                param[3] = new SqlParameter("@DateofBirth", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBirth == DateTime.MinValue)
                {
                    param[3].Value = "";
                }
                else
                {
                    param[3].Value = Convert.ToString(familyHeadDetails.DateofBirth);
                }


                param[4] = new SqlParameter("@Country", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Country));

                param[5] = new SqlParameter("@Place", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.Place));

                param[6] = new SqlParameter("@DateofBaptism", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBaptism == DateTime.MinValue)
                {
                    param[6].Value = "";
                }
                else
                {
                    param[6].Value = Convert.ToString(familyHeadDetails.DateofBaptism);
                }

                param[7] = new SqlParameter("@PBChruchName", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(familyHeadDetails.PBChruchName));

                param[8] = new SqlParameter("@PBChruchPlace", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(familyHeadDetails.PBChruchPlace));

                param[9] = new SqlParameter("@Sex", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(familyHeadDetails.Sex));

                param[10] = new SqlParameter("@GodFather", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodFather));

                param[11] = new SqlParameter("@GodMother", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodMother));


                param[12] = new SqlParameter("@DateofConfirmation", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofConfirmation == DateTime.MinValue)
                {
                    param[12].Value = "";
                }
                else
                {
                    param[12].Value = Convert.ToString(familyHeadDetails.DateofConfirmation);
                }

                param[13] = new SqlParameter("@PCChruchName", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCChruchName));

                param[14] = new SqlParameter("@PCChruchPlace", SqlDbType.NVarChar);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCChruchPlace));

                param[15] = new SqlParameter("@PCChruchPristName", SqlDbType.NVarChar);
                param[15].Direction = ParameterDirection.Input;
                param[15].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCChruchPristName));

                param[16] = new SqlParameter("@Dateoffirstcommunion", SqlDbType.NVarChar);
                param[16].Direction = ParameterDirection.Input;
                if (familyHeadDetails.Dateoffirstcommunion == DateTime.MinValue)
                {
                    param[16].Value = "";
                }
                else
                {
                    param[16].Value = Convert.ToString(familyHeadDetails.Dateoffirstcommunion);
                }

                param[17] = new SqlParameter("@PCOChruchName", SqlDbType.NVarChar);
                param[17].Direction = ParameterDirection.Input;
                param[17].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCOChruchName));

                param[18] = new SqlParameter("@PCOChruchPlace", SqlDbType.NVarChar);
                param[18].Direction = ParameterDirection.Input;
                param[18].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCOChruchPlace));

                param[19] = new SqlParameter("@Nameoftheschools", SqlDbType.NVarChar);
                param[19].Direction = ParameterDirection.Input;
                param[19].Value = Convert.ToString(ReturnVal(familyHeadDetails.Nameoftheschools));

                param[20] = new SqlParameter("@Placeoftheschools", SqlDbType.NVarChar);
                param[20].Direction = ParameterDirection.Input;
                param[20].Value = Convert.ToString(ReturnVal(familyHeadDetails.Placeoftheschools));

                param[21] = new SqlParameter("@Qualification", SqlDbType.NVarChar);
                param[21].Direction = ParameterDirection.Input;
                param[21].Value = Convert.ToString(ReturnVal(familyHeadDetails.Qualification));


                param[22] = new SqlParameter("@Occupation", SqlDbType.NVarChar);
                param[22].Direction = ParameterDirection.Input;
                param[22].Value = Convert.ToString(ReturnVal(familyHeadDetails.Occupation));

                param[23] = new SqlParameter("@DateofMarriage", SqlDbType.NVarChar);
                param[23].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofMarriage == DateTime.MinValue)
                {
                    param[23].Value = "";
                }
                else
                {
                    param[23].Value = Convert.ToString(familyHeadDetails.DateofMarriage);
                }


                param[24] = new SqlParameter("@PMChruchName", SqlDbType.NVarChar);
                param[24].Direction = ParameterDirection.Input;
                param[24].Value = Convert.ToString(ReturnVal(familyHeadDetails.PMChruchName));

                param[25] = new SqlParameter("@PMChruchPlace", SqlDbType.NVarChar);
                param[25].Direction = ParameterDirection.Input;
                param[25].Value = Convert.ToString(ReturnVal(familyHeadDetails.PMChruchPlace));

                param[26] = new SqlParameter("@MassPreferance", SqlDbType.NVarChar);
                param[26].Direction = ParameterDirection.Input;
                param[26].Value = Convert.ToString(ReturnVal(familyHeadDetails.MassPreferance));

                param[27] = new SqlParameter("@ChurchActivities", SqlDbType.NVarChar);
                param[27].Direction = ParameterDirection.Input;
                param[27].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChurchActivities));

                param[28] = new SqlParameter("@DateofAnointment", SqlDbType.NVarChar);
                param[28].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofAnointment == DateTime.MinValue)
                {
                    param[28].Value = "";
                }
                else
                {
                    param[28].Value = Convert.ToString(familyHeadDetails.DateofAnointment);
                }

                param[29] = new SqlParameter("@PlaceofAnointment", SqlDbType.NVarChar);
                param[29].Direction = ParameterDirection.Input;
                param[29].Value = Convert.ToString(ReturnVal(familyHeadDetails.PlaceofAnointment));

                param[30] = new SqlParameter("@DateofDeath", SqlDbType.NVarChar);
                param[30].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBirth == DateTime.MinValue)
                {
                    param[30].Value = "";
                }
                else
                {
                    param[30].Value = Convert.ToString(familyHeadDetails.DateofBirth);
                }

                param[31] = new SqlParameter("@Cemetary", SqlDbType.NVarChar);
                param[31].Direction = ParameterDirection.Input;
                param[31].Value = Convert.ToString(ReturnVal(familyHeadDetails.Cemetary));


                param[32] = new SqlParameter("@OtherDetails", SqlDbType.NVarChar);
                param[32].Direction = ParameterDirection.Input;
                param[32].Value = Convert.ToString(ReturnVal(familyHeadDetails.OtherDetails));
                param[33] = new SqlParameter("@FamilyMember", SqlDbType.NVarChar);
                param[33].Direction = ParameterDirection.Input;
                param[33].Value = Convert.ToString(ReturnVal(familyHeadDetails.FamilyMemberType));


                //param[1].Value = Convert.ToString(ReturnVal(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertFamilyDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdateHeadOfFamilyDetails(HeadFamilyModel familyHeadDetails, string chruchNo)
        {
            try
            {
                
                List<SqlParameter> parameters = new List<SqlParameter>();
                

                // Create and add SqlParameter objects to the list
                parameters.Add(new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.RegistrationNumber ?? DBNull.Value });
                parameters.Add(new SqlParameter("@HeadName", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.HeadName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PhoneNumber", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PhoneNumber ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PersonalEmail", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PersonalEmail ?? DBNull.Value });

                // Handle DateOfRegistration with explicit if-else
                SqlParameter dateOfRegistrationParam = new SqlParameter("@DateOfRegistration", SqlDbType.DateTime);
                SqlParameter dateOfLeavingParam = new SqlParameter("@DateOFLeaving", SqlDbType.DateTime);
                if (familyHeadDetails.DateOfRegistration != DateTime.MinValue)
                {
                    dateOfRegistrationParam.Value = familyHeadDetails.DateOfRegistration;
                }
                else
                {
                    dateOfRegistrationParam.Value = DBNull.Value;
                }
                if (familyHeadDetails.DateOfLeaving != DateTime.MinValue|| familyHeadDetails.DateOfLeaving != null)
                {
                    dateOfLeavingParam.Value = familyHeadDetails.DateOfLeaving;
                }
                else
                {
                    dateOfLeavingParam.Value = DBNull.Value;
                }
                parameters.Add(dateOfRegistrationParam);
                parameters.Add(dateOfLeavingParam);

                // Add the rest of the parameters
                parameters.Add(new SqlParameter("@HeadNativeParish", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.HeadNativeParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PreviousParish", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PreviousParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Ethnicity", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.Ethnicity ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Residence", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.Residence ?? DBNull.Value });
                parameters.Add(new SqlParameter("@LanguageCommunity", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.LanguageCommunity ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.Zone ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.ZoneCode ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ZonePatron", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.ZonePatron ?? DBNull.Value });
                parameters.Add(new SqlParameter("@DoorNo", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.DoorNo ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Street", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.Street ?? DBNull.Value });
                parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.State ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PinCode", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PinCode ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ZoneBcc", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.ZoneBcc ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentDoorNo", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PermanentDoorNo ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentStreet", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PermanentStreet ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentState", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PermanentState ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentPin", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PermanentPin ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PermanentZoneBcc", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.PermanentZoneBcc ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Notes", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.Notes ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = (object)familyHeadDetails.ChurchName ?? DBNull.Value });


                var tvpFamilyMembers = new SqlParameter
                {
                    ParameterName = "@FamilyMembers",
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "dbo.FamilyMemberType",
                    Value = CreateFamilyMemberDataTable(familyHeadDetails.FamilyMembers)
                };
                parameters.Add(tvpFamilyMembers);

                SqlParameter[] paramArray = parameters.ToArray();

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateHeadFamily", paramArray);
            }
            catch (Exception ex)
            {
               
                ErrorLogException.LogError(ex);
                return 0; // Return 0 to indicate failure
            }
        }

        public static int UpdateFamilyDetails(AddFamilyViewModel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[34];
                param[0] = new SqlParameter("@HOFID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToInt32((familyHeadDetails.CertificatesNo));

                param[1] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[2] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));

                param[3] = new SqlParameter("@DateofBirth", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBirth == DateTime.MinValue)
                {
                    param[3].Value = "";
                }
                else
                {
                    param[3].Value = Convert.ToString(familyHeadDetails.DateofBirth);
                }


                param[4] = new SqlParameter("@Country", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Country));

                param[5] = new SqlParameter("@Place", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.Place));

                param[6] = new SqlParameter("@DateofBaptism", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBaptism == DateTime.MinValue)
                {
                    param[6].Value = "";
                }
                else
                {
                    param[6].Value = Convert.ToString(familyHeadDetails.DateofBaptism);
                }

                param[7] = new SqlParameter("@PBChruchName", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(familyHeadDetails.PBChruchName));

                param[8] = new SqlParameter("@PBChruchPlace", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(familyHeadDetails.PBChruchPlace));

                param[9] = new SqlParameter("@Sex", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(familyHeadDetails.Sex));

                param[10] = new SqlParameter("@GodFather", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodFather));

                param[11] = new SqlParameter("@GodMother", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodMother));


                param[12] = new SqlParameter("@DateofConfirmation", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofConfirmation == DateTime.MinValue)
                {
                    param[12].Value = "";
                }
                else
                {
                    param[12].Value = Convert.ToString(familyHeadDetails.DateofConfirmation);
                }

                param[13] = new SqlParameter("@PCChruchName", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCChruchName));

                param[14] = new SqlParameter("@PCChruchPlace", SqlDbType.NVarChar);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCChruchPlace));

                param[15] = new SqlParameter("@PCChruchPristName", SqlDbType.NVarChar);
                param[15].Direction = ParameterDirection.Input;
                param[15].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCChruchPristName));

                param[16] = new SqlParameter("@Dateoffirstcommunion", SqlDbType.NVarChar);
                param[16].Direction = ParameterDirection.Input;
                if (familyHeadDetails.Dateoffirstcommunion == DateTime.MinValue)
                {
                    param[16].Value = "";
                }
                else
                {
                    param[16].Value = Convert.ToString(familyHeadDetails.Dateoffirstcommunion);
                }

                param[17] = new SqlParameter("@PCOChruchName", SqlDbType.NVarChar);
                param[17].Direction = ParameterDirection.Input;
                param[17].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCOChruchName));

                param[18] = new SqlParameter("@PCOChruchPlace", SqlDbType.NVarChar);
                param[18].Direction = ParameterDirection.Input;
                param[18].Value = Convert.ToString(ReturnVal(familyHeadDetails.PCOChruchPlace));

                param[19] = new SqlParameter("@Nameoftheschools", SqlDbType.NVarChar);
                param[19].Direction = ParameterDirection.Input;
                param[19].Value = Convert.ToString(ReturnVal(familyHeadDetails.Nameoftheschools));

                param[20] = new SqlParameter("@Placeoftheschools", SqlDbType.NVarChar);
                param[20].Direction = ParameterDirection.Input;
                param[20].Value = Convert.ToString(ReturnVal(familyHeadDetails.Placeoftheschools));

                param[21] = new SqlParameter("@Qualification", SqlDbType.NVarChar);
                param[21].Direction = ParameterDirection.Input;
                param[21].Value = Convert.ToString(ReturnVal(familyHeadDetails.Qualification));


                param[22] = new SqlParameter("@Occupation", SqlDbType.NVarChar);
                param[22].Direction = ParameterDirection.Input;
                param[22].Value = Convert.ToString(ReturnVal(familyHeadDetails.Occupation));

                param[23] = new SqlParameter("@DateofMarriage", SqlDbType.NVarChar);
                param[23].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofMarriage == DateTime.MinValue)
                {
                    param[23].Value = "";
                }
                else
                {
                    param[23].Value = Convert.ToString(familyHeadDetails.DateofMarriage);
                }


                param[24] = new SqlParameter("@PMChruchName", SqlDbType.NVarChar);
                param[24].Direction = ParameterDirection.Input;
                param[24].Value = Convert.ToString(ReturnVal(familyHeadDetails.PMChruchName));

                param[25] = new SqlParameter("@PMChruchPlace", SqlDbType.NVarChar);
                param[25].Direction = ParameterDirection.Input;
                param[25].Value = Convert.ToString(ReturnVal(familyHeadDetails.PMChruchPlace));

                param[26] = new SqlParameter("@MassPreferance", SqlDbType.NVarChar);
                param[26].Direction = ParameterDirection.Input;
                param[26].Value = Convert.ToString(ReturnVal(familyHeadDetails.MassPreferance));

                param[27] = new SqlParameter("@ChurchActivities", SqlDbType.NVarChar);
                param[27].Direction = ParameterDirection.Input;
                param[27].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChurchActivities));

                param[28] = new SqlParameter("@DateofAnointment", SqlDbType.NVarChar);
                param[28].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofAnointment == DateTime.MinValue)
                {
                    param[28].Value = "";
                }
                else
                {
                    param[28].Value = Convert.ToString(familyHeadDetails.DateofAnointment);
                }

                param[29] = new SqlParameter("@PlaceofAnointment", SqlDbType.NVarChar);
                param[29].Direction = ParameterDirection.Input;
                param[29].Value = Convert.ToString(ReturnVal(familyHeadDetails.PlaceofAnointment));

                param[30] = new SqlParameter("@DateofDeath", SqlDbType.NVarChar);
                param[30].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBirth == DateTime.MinValue)
                {
                    param[30].Value = "";
                }
                else
                {
                    param[30].Value = Convert.ToString(familyHeadDetails.DateofBirth);
                }

                param[31] = new SqlParameter("@Cemetary", SqlDbType.NVarChar);
                param[31].Direction = ParameterDirection.Input;
                param[31].Value = Convert.ToString(ReturnVal(familyHeadDetails.Cemetary));


                param[32] = new SqlParameter("@OtherDetails", SqlDbType.NVarChar);
                param[32].Direction = ParameterDirection.Input;
                param[32].Value = Convert.ToString(ReturnVal(familyHeadDetails.OtherDetails));
                param[33] = new SqlParameter("@FamilyMember", SqlDbType.NVarChar);
                param[33].Direction = ParameterDirection.Input;
                param[33].Value = Convert.ToString(ReturnVal(familyHeadDetails.FamilyMemberType));


                //param[1].Value = Convert.ToString(ReturnVal(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateFamilyDetailsById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetFamilyDetailsByEthnicity(string chruchName, string ethnicity)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Ethnicity", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(ethnicity));
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetHeadOfFamilyByEthnicity", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetFamilyDetailsByName(string chruchName, string name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetHOFDetailsByName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        #endregion
        #region Roles
        public static DataTable Roles(string chruchNo)
        {
            try
            {
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.ReturnDataTable("Select * from Roles Where IsActive = 1");
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        #endregion
        #region LoginCredential
        public static int InsertCredentialDetails(LoginCredential credentialViewModel, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(credentialViewModel.UserName));

                param[1] = new SqlParameter("@Password", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(credentialViewModel.Password));

                param[2] = new SqlParameter("@NameOfTheMember", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(credentialViewModel.NameOfTheMember));

                param[3] = new SqlParameter("@Role", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(credentialViewModel.RoleId));


                param[4] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(credentialViewModel.StatusId));

               



                //param[1].Value = Convert.ToString(ReturnVal(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertCredentialDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        public static int UpdateCredentialDetails(LoginCredential CredentialDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(CredentialDetails.UserName));

                param[1] = new SqlParameter("@Password", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(CredentialDetails.Password));

                param[2] = new SqlParameter("@NameOfTheMember", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(CredentialDetails.NameOfTheMember));

                param[3] = new SqlParameter("@Role", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(CredentialDetails.RoleId));


                param[4] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(CredentialDetails.StatusId));


                param[5] = new SqlParameter("@ID", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = CredentialDetails.ID;



                //param[1].Value = Convert.ToString(ReturnVal(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateCredentialDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetCredentialDetailsById( int ID)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);

                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ID);
                ServiceDBO obService = new ServiceDBO(ID, 0);
                return obService.Return_DataTable("GetCredentialDetailsByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetCredentialDetailsd(int ID, string UserName, string Password, string NameOfTheMember, string Role,int PageNo, int Size)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@id", SqlDbType.Int) { Value = (object)ID ?? DBNull.Value},
                    new SqlParameter("@UserName", SqlDbType.NVarChar) { Value = (object)UserName ?? DBNull.Value},  // No need for conversion
                    new SqlParameter("@Password", SqlDbType.NVarChar) { Value = (object)Password ?? DBNull.Value},      // No need for conversion
                    new SqlParameter("@NameOfTheMember", SqlDbType.NVarChar) { Value = (object)NameOfTheMember ?? DBNull.Value },
                    new SqlParameter("@Role", SqlDbType.NVarChar) { Value = (object)Role ?? DBNull.Value },
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = (object)PageNo ?? DBNull.Value },
                    new SqlParameter("@PageSize", SqlDbType.Int) { Value =(object)Size ??DBNull.Value }
                };
                ServiceDBO obService = new ServiceDBO(ID, 0);
                return obService.Return_DataTable("GetLoginCredential", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetCredentialDetailsByMember( string NameOfTheMember)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NameOfTheMember", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + NameOfTheMember + "%");
                ServiceDBO obService = new ServiceDBO(NameOfTheMember, 0);
                return obService.Return_DataTable("GetCredentialDetailsByMember", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetCredentialDetailsByStatus(string Status )
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Status + "%");
                ServiceDBO obService = new ServiceDBO(Status, 0);
                return obService.Return_DataTable("GetCredentialDetailsByStatus", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        #endregion

        #region RolePermission

        public static int InsertPermissionDetails(RolePermissionModel PermissionViewModel, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@Role", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(PermissionViewModel.Role));

                param[1] = new SqlParameter("@NameOfTheUser", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(PermissionViewModel.NameOfTheUser));

                param[2] = new SqlParameter("@AvailableModules", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(PermissionViewModel.AvailableModules));

                //param[1].Value = Convert.ToString(ReturnVal(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertPermission", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdatePermissionDetails(RolePermissionModel PermissionDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Role", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(PermissionDetails.Role));

                param[1] = new SqlParameter("@NameOfTheUser", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(PermissionDetails.NameOfTheUser));

                param[2] = new SqlParameter("@AvailableModules", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(PermissionDetails.AvailableModules));



                param[3] = new SqlParameter("@ID", SqlDbType.Int);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = PermissionDetails.ID;





                //param[1].Value = Convert.ToString(ReturnVal(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("UpdatePermission", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
         public static DataTable GetPermissionDetailsById(string Role, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(Role, 0);
                return obService.Return_DataTable("GetPermissionByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        #endregion

        #region Parish
        public static int InsertParishDetails(AddParishViewModel parishViewModel, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@ChurchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(parishViewModel.ChurchName));

                param[1] = new SqlParameter("@Address", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(parishViewModel.Address));

                param[2] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(parishViewModel.Contact));

                param[3] = new SqlParameter("@EmailId", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(parishViewModel.EmailId));


                param[4] = new SqlParameter("@Logo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(parishViewModel.Logo));

                param[5] = new SqlParameter("@CopyRight", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(parishViewModel.CopyRight));




                param[6] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(parishViewModel.Status));


               

                //param[1].Value = Convert.ToString(ReturnVal(ReturnVal(StudentDetails);
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);

                // return obService.InsetUpdateDeleteRecordOutput("InsertParishDetails", param);
                return obService.InsetUpdateDeleteRecord("InsertParishDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int UpdateParishDetails(AddParishViewModel parishViewModel, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@ChurchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(parishViewModel.ChurchName));

                param[1] = new SqlParameter("@Address", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(parishViewModel.Address));

                param[2] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(parishViewModel.Contact));

                param[3] = new SqlParameter("@EmailId", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(parishViewModel.EmailId));

                param[4] = new SqlParameter("@Logo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(parishViewModel.Logo));

                param[5] = new SqlParameter("@CopyRight", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(parishViewModel.CopyRight));

                param[6] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(parishViewModel.Status));

                param[7] = new SqlParameter("@ID", SqlDbType.Int);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = parishViewModel.ID;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateParishDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetParishDetailsById( int Id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(Id);
                ServiceDBO obService = new ServiceDBO(Id,0);
                return obService.Return_DataTable("GetParishDetailsByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetParishDetailsByContact( string Contact)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Contact + "%");
                ServiceDBO obService = new ServiceDBO(Contact,0);
                return obService.Return_DataTable("GetParishDetailsByContact", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetParishDetailsByEmailId( string Email)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@EmailId", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Email + "%");
               
                ServiceDBO obService = new ServiceDBO(Email,0);
                return obService.Return_DataTable("GetParishDetailsByEmailId", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }



        public static DataTable DeleteParishDetailsById( int Id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(Id);
                ServiceDBO obService = new ServiceDBO(Id,0);
                return obService.Return_DataTable("DeleteParishById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }


        #endregion
        #region DashBoardPages
        public static int InsertParishClargy (ParishClergy parishClergy, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];

                param[0] = new SqlParameter("@Id", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(parishClergy.Id));

                param[1] = new SqlParameter("@PriestName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(parishClergy.PriestName));

                param[2] = new SqlParameter("@OrdinationDate", SqlDbType.DateTime);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = (parishClergy.OrdinationDate == null || parishClergy.OrdinationDate == DateTime.MinValue)? DBNull.Value: (object)parishClergy.OrdinationDate;//Convert.ToString(ReturnVal(parishClergy.OrdinationDate));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(parishClergy.Contact));

                param[4] = new SqlParameter("@DOB", SqlDbType.DateTime);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = (parishClergy.DOB == null || parishClergy.DOB == DateTime.MinValue) ? DBNull.Value : (object)parishClergy.DOB; //Convert.ToString(ReturnVal(parishClergy.DOB));




                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertParishClargy", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int InserParishMember(ParishMember parishMember, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(parishMember.Zone));

                param[1] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(parishMember.PersonName));

                param[2] = new SqlParameter("@Membership", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(parishMember.Membership));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(parishMember.Contact));

                param[4] = new SqlParameter("@Id", SqlDbType.Int);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(parishMember.Id));

                param[5] = new SqlParameter("@OfficeBearer", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(parishMember.OfficeBearer));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertParishMembers", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int InsertUpdateZone(Models.Chruch.DashBoard.Zone zone, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
           

                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(zone.id));

                param[1] = new SqlParameter("@ZoneArea", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(zone.ZoneArea));

                param[2] = new SqlParameter("@ZonePatronSaint", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(zone.ZonePatronSaint));

                param[3] = new SqlParameter("@ZoneCode", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(zone.ZoneCode));

                param[4] = new SqlParameter("@ZonalLeader", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(zone.ZonalLeader));

                param[5] = new SqlParameter("@FeastDay", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(zone.FeastDay));

                param[6] = new SqlParameter("@ZoneLeaderContactNo", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(zone.ZoneLeaderContactNo));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertUpdateZone", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteZone(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteZone", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteParishClargy(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteParishClargy", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int DeleteParishFinance(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteParishFinace", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteSocialization(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteSocialization", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteAlterServer(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteAlterServer", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteCatechismClass(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteCatechismClass", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteCatechismStudents(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteCatechismStudents", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteParishYouth(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteParishYouth", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteChoirInCharges(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteChoirInCharges", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteLiturgyandLectorsInCharges(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteLiturgyandLectorsInCharges", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteLadiesOfCharity(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteLadiesOfCharity", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int DeleteKolpingSociety(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteKolpingSociety", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int DeleteStVincentDePaulSociety(int id, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];


                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(id));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("DeleteStVincentDePaulSociety", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        public static DataTable GetFamilyAndZonalDetails(string churchName, string nameOfTheFamilyHead, string registrationNumber, string phoneNo, int pageNumber, int pageSize, string ZoneCode, string ZoneName,string ZonalLeader,string ContactNo,string FeastDate)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@NameOfTheFamilyHead", SqlDbType.NVarChar) { Value = (object)nameOfTheFamilyHead ?? DBNull.Value },
                    new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar) { Value = (object)registrationNumber ?? DBNull.Value },
                    new SqlParameter("@PhoneNo", SqlDbType.NVarChar) { Value = (object)phoneNo ?? DBNull.Value },
                    new SqlParameter("@ZoneCode", SqlDbType.NVarChar) { Value =(object)ZoneCode ??DBNull.Value },
                    new SqlParameter("@ZoneName", SqlDbType.NVarChar) { Value = (object)ZoneName??DBNull.Value},
                    new SqlParameter("@ZonalLeader", SqlDbType.NVarChar) { Value =(object)ZonalLeader ??DBNull.Value },
                    new SqlParameter("@ContactNo", SqlDbType.NVarChar) { Value = (object)ContactNo??DBNull.Value},
                    new SqlParameter("@FeastDate", SqlDbType.NVarChar) { Value = (object)FeastDate??DBNull.Value}

                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetFamilyAndZonalDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }

        public static DataTable GetZoneDetails(string churchName, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@ZoneId", SqlDbType.NVarChar) { Value =(object)Id ??DBNull.Value },
                   
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetZoneDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }

        public static DataTable GetDropDown(string churchName, string PageName = null, string ValueName=null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@PageName", SqlDbType.NVarChar) { Value =(object)PageName ??DBNull.Value },
                     new SqlParameter("@ValueName", SqlDbType.NVarChar) { Value =(object)ValueName ??DBNull.Value }

                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetDropDownMasterMembers", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }


        public static DataTable GetGetParishMemberRecords(string churchName, string Zone, string PersonName, string Membership, string contact,string OfficeBearer, string Id=null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@Id", SqlDbType.NVarChar) { Value =(object)Id ??DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Membership", SqlDbType.NVarChar) { Value = (object)Membership ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                     new SqlParameter("@OfficeBearer", SqlDbType.NVarChar) { Value =(object)OfficeBearer ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetParishMemberRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static DataTable GetGetParishClargyRecords(string churchName, string PriestName, string OrdinationDate, string DOB, string contact, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@Id", SqlDbType.NVarChar) { Value =(object)Id ??DBNull.Value },
                    //new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PriestName", SqlDbType.NVarChar) { Value = (object)PriestName ?? DBNull.Value },
                    new SqlParameter("@OrdinationDate", SqlDbType.NVarChar) { Value = (object)OrdinationDate ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                     new SqlParameter("@DOB", SqlDbType.NVarChar) { Value =(object)DOB ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetClargyRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserParishFinance(ParishFinance parishFinance, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(parishFinance.Zone));

                param[1] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(parishFinance.PersonName));

                param[2] = new SqlParameter("@Membership", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(parishFinance.Membership));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(parishFinance.Contact));

                param[4] = new SqlParameter("@Id", SqlDbType.Int);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(parishFinance.Id));

                param[5] = new SqlParameter("@OfficeBearer", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(parishFinance.OfficeBearer));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertParishFinance", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetParishFinanceRecords(string churchName, string Zone, string PersonName, string Membership, string contact, string OfficeBearer, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Membership", SqlDbType.NVarChar) { Value = (object)Membership ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                    new SqlParameter("@OfficeBearer", SqlDbType.NVarChar) { Value =(object)OfficeBearer ??DBNull.Value },
                    new SqlParameter("@Id", SqlDbType.Int) { Value =(object)Id ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetParishFinanceRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserSocialization(Socialization socialization, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@Sodality", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(socialization.Sodality));

                param[1] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(socialization.PersonName));

                param[2] = new SqlParameter("@Designation", SqlDbType.Int);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(socialization.Designation));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(socialization.Contact));

                param[4] = new SqlParameter("@Id", SqlDbType.Int);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(socialization.Id));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertSocialization", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetSocializationRecords(string churchName, string Sodality, string PersonName, string Designation, string contact,string Id)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@Id", SqlDbType.NVarChar) { Value =(object)Id ??DBNull.Value },
                    new SqlParameter("@Sodality", SqlDbType.NVarChar) { Value = (object)Sodality ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetSocializationRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserLegionOfMaryCuria(LegionOfMaryCuria legionOfMaryCuria, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(legionOfMaryCuria.PersonName));

                param[1] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(legionOfMaryCuria.Zone));

                param[2] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(legionOfMaryCuria.Designation));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(legionOfMaryCuria.Contact));

                param[4] = new SqlParameter("@Presidium", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(legionOfMaryCuria.Presidium));

                param[5] = new SqlParameter("@Id", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(legionOfMaryCuria.Id));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertLegionOfMaryCuria", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetLegionOfMaryCuriaRecords(string churchName, string Zone, string PersonName,string Presidium, string Designation, string contact, string Id=null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = (object)Id??DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@Presidium", SqlDbType.NVarChar) { Value = (object)Presidium ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetLegionOfMaryCuriaRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserAltarServer(AltarServer altarServer, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];

                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(altarServer.Name));

                param[1] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(altarServer.Zone));

                param[2] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(altarServer.Designation));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(altarServer.Contact));

                param[4] = new SqlParameter("@Id", SqlDbType.Int);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(altarServer.Id));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertAltarServer", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetALtarServerRecords(string churchName, string Zone, string Name, string Designation, string contact,string Id=null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   new SqlParameter("@Id", SqlDbType.NVarChar) { Value = (object)Id ?? DBNull.Value},
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@Name", SqlDbType.NVarChar) { Value = (object)Name ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetAltarServerRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }

        public static int InserCatechismClass(CatechismClass catechismClass, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[9];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(catechismClass.PersonName));

                param[1] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(catechismClass.Designation));

                param[2] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(catechismClass.Zone));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(catechismClass.Contact));

                param[4] = new SqlParameter("@Id", SqlDbType.Int);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(catechismClass.Id));

                param[5] = new SqlParameter("@MaritalStatus", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(catechismClass.MaritalStatus));

                param[6] = new SqlParameter("@DIY", SqlDbType.Int);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(catechismClass.DIY));

                param[7] = new SqlParameter("@Working", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(catechismClass.WorkingName));

                param[8] = new SqlParameter("@OfficeName", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(catechismClass.OfficeName));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertCatechismClass", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int InserCatechismStudent(Students students, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@StudentName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(students.StudentName));

                param[1] = new SqlParameter("@Class", SqlDbType.Int);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(students.Class));

                param[2] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(students.Zone));

                param[3] = new SqlParameter("@ContactNo", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(students.Contact));

                param[4] = new SqlParameter("@Id", SqlDbType.Int);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(students.Id));

                param[5] = new SqlParameter("@School", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(students.School));

                param[6] = new SqlParameter("@Talent", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(students.Talent));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertCatechismStudents", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetCatechismClassRecords(string churchName, string Zone, string PersonName, string Designation, string contact, string MaritalStatus, string DIY, string Working, string Office, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = (object)Id ?? DBNull.Value  },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                    new SqlParameter("@MaritalStatus", SqlDbType.NVarChar) { Value =(object)MaritalStatus ??DBNull.Value },
                    new SqlParameter("@DIY", SqlDbType.NVarChar) { Value =(object)DIY ??DBNull.Value },
                    new SqlParameter("@Working", SqlDbType.NVarChar) { Value =(object)Working ??DBNull.Value },
                    new SqlParameter("@Office", SqlDbType.NVarChar) { Value =(object)Office ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetCatechismClassRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static DataTable GetCatechismStudentsRecords(string churchName, string Zone, string StudentName, string School, string contact, string Class, string Talent, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = (object)Id ?? DBNull.Value  },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@StudentName", SqlDbType.NVarChar) { Value = (object)StudentName ?? DBNull.Value },
                    new SqlParameter("@School", SqlDbType.NVarChar) { Value = (object)School ?? DBNull.Value },
                    new SqlParameter("@contact", SqlDbType.NVarChar) { Value =(object)contact ??DBNull.Value },
                    new SqlParameter("@Class", SqlDbType.NVarChar) { Value =(object)Class ??DBNull.Value },
                    new SqlParameter("@Talent", SqlDbType.NVarChar) { Value =(object)Talent ??DBNull.Value }
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetCatechismStudentsRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }

        public static int InserParishYouth(ParishYouth parishYouth, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(parishYouth.PersonName));

                param[1] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(parishYouth.Zone));

                param[2] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(parishYouth.Designation));

                param[3] = new SqlParameter("@ContactDetails", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(parishYouth.ContactDetails));

                param[4] = new SqlParameter("@Id", SqlDbType.Int);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(parishYouth.Id));

                param[5] = new SqlParameter("@Category", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(parishYouth.Category));

                param[6] = new SqlParameter("@Office", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(parishYouth.OfficeName));

                param[7] = new SqlParameter("@Working", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(parishYouth.WorkingName));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertParishYouth", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetParishYouthRecords(string churchName, string Zone, string PersonName, string Designation, string ContactDetails,string Category,string Office, string Id=null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = (object)Id ?? DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@ContactDetails", SqlDbType.NVarChar) { Value =(object)ContactDetails ??DBNull.Value },
                    new SqlParameter("@Category", SqlDbType.NVarChar) { Value =(object)Category ??DBNull.Value },
                    new SqlParameter("@Office", SqlDbType.NVarChar) { Value =(object)Office ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetParishYouthRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }

        //StVincentDePaulSociety
        public static int InserStVincentDePaulSociety(StVincentDePaulSociety stVincentDePaulSociety, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.PersonName));

                param[1] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.Zone));

                param[2] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.Designation));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.Contact));

                param[4] = new SqlParameter("@MaritalStatus", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.MaritalStatus));

                param[5] = new SqlParameter("@Working", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.Working));

                param[6] = new SqlParameter("@NatureOfBusiness", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.NatureOfBusiness));

                param[7] = new SqlParameter("@DIY ", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(stVincentDePaulSociety.DIY));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertStVincentDePaulSociety", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetStVincentDePaulSocietyRecords(string churchName, string Zone, string PersonName, string Designation, string Contact, string MaritalStatus, string DIY, string Working, string NatureOfBusiness, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.NVarChar) { Value = (object)Id ?? DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@Contact", SqlDbType.NVarChar) { Value =(object)Contact ??DBNull.Value },
                    new SqlParameter("@MaritalStatus", SqlDbType.NVarChar) { Value =(object)MaritalStatus ??DBNull.Value },
                    new SqlParameter("@DIY", SqlDbType.NVarChar) { Value =(object)DIY ??DBNull.Value },
                    new SqlParameter("@Working", SqlDbType.NVarChar) { Value =(object)Working ??DBNull.Value },
                    new SqlParameter("@NatureOfBusiness", SqlDbType.NVarChar) { Value =(object)NatureOfBusiness ??DBNull.Value },
            };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetStVincentDePaulSocietyRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserLiturgyandLectorsIncharge(LiturgyandLectorsIncharge liturgyandLectorsIncharge, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));
                param[0] = new SqlParameter("@Language", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(liturgyandLectorsIncharge.Language));

                param[1] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(liturgyandLectorsIncharge.Designation));

                param[2] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(liturgyandLectorsIncharge.Zone));

                param[3] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(liturgyandLectorsIncharge.PersonName));
               
                param[4] = new SqlParameter("@ContactNo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(liturgyandLectorsIncharge.Contact));

                param[5] = new SqlParameter("@id", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(liturgyandLectorsIncharge.Id));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertLiturgyandLectorsIncharge", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetLiturgyandLectorsInchargeRecords(string churchName,string Language, string Zone, string PersonName, string Designation, string ContactNo, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.NVarChar) { Value = (object)Id ?? DBNull.Value },
                    new SqlParameter("@Language", SqlDbType.NVarChar) { Value = (object)Language ?? DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@ContactNo", SqlDbType.NVarChar) { Value =(object)ContactNo ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetLiturgyandLectorsInchargeRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserChoirIncharges(ChoirInCharges choirInCharges, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@Language", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(choirInCharges.Language));

                param[1] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(choirInCharges.Designation));

                param[2] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(choirInCharges.Zone));

                param[3] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(choirInCharges.PersonName));

                param[4] = new SqlParameter("@ContactNo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(choirInCharges.ContactNo));

                param[5] = new SqlParameter("@Id", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(choirInCharges.Id));

                param[6] = new SqlParameter("@MaritalStatus", SqlDbType.Int);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(choirInCharges.MaritalStatus));

                param[7] = new SqlParameter("@DIY", SqlDbType.Int);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(choirInCharges.DIY));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertChoirInCharges", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetChoirInchargesRecords(string churchName, string Language, string Zone, string PersonName, string Designation, string ContactNo,string MaritalStatus,string DIY, string Id=null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   new SqlParameter("@Id", SqlDbType.NVarChar) { Value = (object)Id ?? DBNull.Value },
                   new SqlParameter("@Language", SqlDbType.NVarChar) { Value = (object)Language ?? DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@ContactNo", SqlDbType.NVarChar) { Value =(object)ContactNo ??DBNull.Value },
                    new SqlParameter("@MaritalStatus", SqlDbType.NVarChar) { Value =(object)MaritalStatus ??DBNull.Value },
                    new SqlParameter("@DIY", SqlDbType.NVarChar) { Value =(object)DIY ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetChoirInchargesRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserLadiesOfCharity(LadiesOfCharity ladiesOfCharity, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[8];

                param[0] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(ladiesOfCharity.PersonName));

                param[1] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(ladiesOfCharity.Zone));

                param[2] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(ladiesOfCharity.Designation));

                param[3] = new SqlParameter("@Contact", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(ladiesOfCharity.Contact));

                param[4] = new SqlParameter("@Id", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(ladiesOfCharity.Id));

                param[5] = new SqlParameter("@Category", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(ladiesOfCharity.Category));

                param[6] = new SqlParameter("@Working", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(ladiesOfCharity.WorkingName));

                param[7] = new SqlParameter("@Office", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(ladiesOfCharity.OfficeName));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertladiesOfCharity", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetLadiesOfCharityRecords(string churchName, string Zone, string PersonName, string Designation, string Contact,string Category,string Working,string Office, string Id=null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@ID", SqlDbType.NVarChar) { Value = (object)Id ?? DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@Contact", SqlDbType.NVarChar) { Value =(object)Contact ??DBNull.Value },
                    new SqlParameter("@Category", SqlDbType.NVarChar) { Value =(object)Category ??DBNull.Value },
                    new SqlParameter("@Working", SqlDbType.NVarChar) { Value =(object)Working ??DBNull.Value },
                    new SqlParameter("@Office", SqlDbType.NVarChar) { Value =(object)Office ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetLadiesOfCharityRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserKolpingSociety(KolpingSociety kolpingSociety, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[9];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@GroupName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(kolpingSociety.Group));

                param[1] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(kolpingSociety.Designation));

                param[2] = new SqlParameter("@Zone", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(kolpingSociety.Zone));

                param[3] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(kolpingSociety.PersonName));

                param[4] = new SqlParameter("@ContactNo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(kolpingSociety.ContactNo));

                param[5] = new SqlParameter("@Id", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(kolpingSociety.Id));

                param[6] = new SqlParameter("@Category", SqlDbType.Int);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(kolpingSociety.Category));
                param[7] = new SqlParameter("@Working", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(kolpingSociety.WorkingName));
                param[8] = new SqlParameter("@Office", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(kolpingSociety.OfficeName));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertKolpingSociety", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetKolpingSocietyRecords(string churchName, string GroupName, string Designation, string Zone, string PersonName, string ContactNo, string Category, string Working, string Office, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@ID", SqlDbType.Int) { Value = (object)Id ?? DBNull.Value },
                    new SqlParameter("@GroupName", SqlDbType.NVarChar) { Value = (object)GroupName ?? DBNull.Value },
                    new SqlParameter("@Designation", SqlDbType.NVarChar) { Value = (object)Designation ?? DBNull.Value },
                    new SqlParameter("@Zone", SqlDbType.NVarChar) { Value = (object)Zone ?? DBNull.Value },
                    new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@ContactNo", SqlDbType.NVarChar) { Value =(object)ContactNo ??DBNull.Value },
                    new SqlParameter("@Category", SqlDbType.NVarChar) { Value =(object)Category ??DBNull.Value },
                    new SqlParameter("@Working", SqlDbType.NVarChar) { Value =(object)Working ??DBNull.Value },
                    new SqlParameter("@Office", SqlDbType.NVarChar) { Value =(object)Office ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetKolpingSocietyRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserEmployment(Employment employment, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(employment.PersonName));

                param[1] = new SqlParameter("@Gender", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(employment.Gender));

                param[2] = new SqlParameter("@RegistrationDate", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(employment.RegistrationDate));

                param[3] = new SqlParameter("@DateOfBirth", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(employment.DateOfBirth));

                param[4] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(employment.Status));

                param[5] = new SqlParameter("@Address", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(employment.Address));

                //param[5] = new SqlParameter("@PersonalPhoneNo", SqlDbType.NVarChar);
                //param[5].Direction = ParameterDirection.Input;
                //param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.PersonalPhoneNo));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertEmployment", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetEmploymentRecords(string churchName, string PersonName,string Gender, string RegistrationDate, string DateOfBirth, string Status, string Address)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                   new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Gender", SqlDbType.NVarChar) { Value = (object)Gender ?? DBNull.Value },
                    new SqlParameter("@RegistrationDate", SqlDbType.NVarChar) { Value = (object)RegistrationDate ?? DBNull.Value },
                    new SqlParameter("@DateOfBirth", SqlDbType.NVarChar) { Value = (object)DateOfBirth ?? DBNull.Value },
                    new SqlParameter("@Status", SqlDbType.NVarChar) { Value =(object)Status ??DBNull.Value },
                    new SqlParameter("@Address", SqlDbType.NVarChar) { Value =(object)Address ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetEmploymentRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InserMatrimonialBureau(MatrimonialBureau matrimonialBureau, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                //param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[0] = new SqlParameter("@PersonName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(matrimonialBureau.PersonName));

                param[1] = new SqlParameter("@Gender", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(matrimonialBureau.Gender));

                param[2] = new SqlParameter("@RegistrationDate", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(matrimonialBureau.RegistrationDate));

                param[3] = new SqlParameter("@DateOfBirth", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(matrimonialBureau.DateOfBirth));

                param[4] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(matrimonialBureau.Status));

                param[5] = new SqlParameter("@Address", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(matrimonialBureau.Address));

                //param[5] = new SqlParameter("@PersonalPhoneNo", SqlDbType.NVarChar);
                //param[5].Direction = ParameterDirection.Input;
                //param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.PersonalPhoneNo));


                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("InsertMatrimonialBureau", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable GetMatrimonialBureauRecords(string churchName, string PersonName, string Gender, string RegistrationDate, string DateOfBirth, string Status, string Address)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                   new SqlParameter("@PersonName", SqlDbType.NVarChar) { Value = (object)PersonName ?? DBNull.Value },
                    new SqlParameter("@Gender", SqlDbType.NVarChar) { Value = (object)Gender ?? DBNull.Value },
                    new SqlParameter("@RegistrationDate", SqlDbType.NVarChar) { Value = (object)RegistrationDate ?? DBNull.Value },
                    new SqlParameter("@DateOfBirth", SqlDbType.NVarChar) { Value = (object)DateOfBirth ?? DBNull.Value },
                    new SqlParameter("@Status", SqlDbType.NVarChar) { Value =(object)Status ??DBNull.Value },
                    new SqlParameter("@Address", SqlDbType.NVarChar) { Value =(object)Address ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetMatrimonialBureauRecords", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        #endregion

        #region Holy Communion
        public static DataTable CreateFHCReportTableType(List<Models.Chruch.HolyCommunion.FHCReport> reports)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IssueDate", typeof(DateTime));
            dt.Columns.Add("Remark", typeof(string));

            foreach (var report in reports)
            {
                DataRow row = dt.NewRow();
                row["IssueDate"] = report.IssueDate;
                row["Remark"] = report.Remark;
                dt.Rows.Add(row);
            }

            return dt;
        }



        public static int InsertHolyCommunionDetails(Models.Chruch.HolyCommunion.FHC holyCommunionDetails, string churchNo)
        {
            try
            {
               
                if (holyCommunionDetails == null)
                {
                    throw new ArgumentNullException(nameof(holyCommunionDetails));
                }

                DataTable fhcReportTable = new DataTable();
                fhcReportTable.Columns.Add("IssueDate", typeof(DateTime));
                fhcReportTable.Columns.Add("Remark", typeof(string));

                if (holyCommunionDetails.FHCReport != null)
                {
                    foreach (var report in holyCommunionDetails.FHCReport)
                    {
                       
                        if (report != null)
                        {
                            fhcReportTable.Rows.Add(report.IssueDate, report.Remark);
                        }
                    }
                }

                
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar, 50) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.RegistrationNumber)) },
            new SqlParameter("@Place", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Place)) },
            new SqlParameter("@DateOfFHC", SqlDbType.Date) { Value = holyCommunionDetails.DateOfFHC == DateTime.MinValue ? (object)DBNull.Value : holyCommunionDetails.DateOfFHC },
            new SqlParameter("@Minister", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Minister)) },
            new SqlParameter("@Parish", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Parish)) },
            new SqlParameter("@Church", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Church)) },
            new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.FirstName)) },
            new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.LastName)) },
            new SqlParameter("@Dob", SqlDbType.Date) { Value = holyCommunionDetails.Dob == DateTime.MinValue ? (object)DBNull.Value : holyCommunionDetails.Dob },
            new SqlParameter("@Gender", SqlDbType.NVarChar, 10) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Gender)) },
            new SqlParameter("@Age", SqlDbType.NVarChar, 10) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Age)) },
            new SqlParameter("@ParishBaptism", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.ParishBaptism)) },
            new SqlParameter("@PlaceOfBirth", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.PlaceOfBirth)) },
            new SqlParameter("@PlaceOfBaptism", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.PlaceOfBaptism)) },
            new SqlParameter("@DateOfBaptism", SqlDbType.Date) { Value = holyCommunionDetails.DateOfBaptism == DateTime.MinValue ? (object)DBNull.Value : holyCommunionDetails.DateOfBaptism },
            new SqlParameter("@Father", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Father)) },
            new SqlParameter("@Mother", SqlDbType.NVarChar, 100) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Mother)) },
            new SqlParameter("@Notes", SqlDbType.NVarChar, -1) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.Notes)) },
            new SqlParameter("@ChurchName", SqlDbType.NVarChar, 255) { Value = Convert.ToString(ReturnVal(holyCommunionDetails.ChurchName)) },
            new SqlParameter("@FHCReports", SqlDbType.Structured) { TypeName = "dbo.FHCReportTableType", Value = fhcReportTable }
                };

               
                if (string.IsNullOrEmpty(churchNo))
                {
                    throw new ArgumentException("churchNo cannot be null or empty.", nameof(churchNo));
                }

                ServiceDBO obService = new ServiceDBO(churchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertFHCData", param); // Ensure the procedure name matches
            }
            catch (Exception ex)
            {
                // Log the error and return failure code
                ErrorLogException.LogError(ex);
                return 0;
            }
        }



        public static int UpdateHolyCommunionDetails(Models.Chruch.HolyCommunion.FHC holyCommunionDetails, string churchNo)
        {
            try
            {
                DataTable fhcReportTable = new DataTable();
                fhcReportTable.Columns.Add("IssueDate", typeof(DateTime));
                fhcReportTable.Columns.Add("Remark", typeof(string));

                if (holyCommunionDetails.FHCReport != null)
                {
                    foreach (var report in holyCommunionDetails.FHCReport)
                    {
                        if (report != null)
                        {
                            fhcReportTable.Rows.Add(report.IssueDate == default(DateTime) ? (object)DBNull.Value : report.IssueDate, report.Remark);
                        }
                    }
                }
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar, 50)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.RegistrationNumber) ?? DBNull.Value
            },
            new SqlParameter("@Place", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Place) ?? DBNull.Value
            },
            new SqlParameter("@DateOfFHC", SqlDbType.Date)
            {
                Direction = ParameterDirection.Input,
                Value = holyCommunionDetails.DateOfFHC == DateTime.MinValue ? (object)DBNull.Value : holyCommunionDetails.DateOfFHC
            },
            new SqlParameter("@Minister", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Minister) ?? DBNull.Value
            },
            new SqlParameter("@Parish", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Parish) ?? DBNull.Value
            },
            new SqlParameter("@Church", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Church) ?? DBNull.Value
            },
            new SqlParameter("@FirstName", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.FirstName) ?? DBNull.Value
            },
            new SqlParameter("@LastName", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.LastName) ?? DBNull.Value
            },
            new SqlParameter("@Dob", SqlDbType.Date)
            {
                Direction = ParameterDirection.Input,
                Value = holyCommunionDetails.Dob != DateTime.MinValue ? (object)holyCommunionDetails.Dob : DBNull.Value
            },
            new SqlParameter("@Gender", SqlDbType.NVarChar, 10)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Gender) ?? DBNull.Value
            },
            new SqlParameter("@Age", SqlDbType.NVarChar, 10)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Age) ?? DBNull.Value
            },
            new SqlParameter("@ParishBaptism", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.ParishBaptism) ?? DBNull.Value
            },
            new SqlParameter("@PlaceOfBirth", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.PlaceOfBirth) ?? DBNull.Value
            },
            new SqlParameter("@PlaceOfBaptism", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.PlaceOfBaptism) ?? DBNull.Value
            },
            new SqlParameter("@DateOfBaptism", SqlDbType.Date)
            {
                Direction = ParameterDirection.Input,
                Value = holyCommunionDetails.DateOfBaptism != DateTime.MinValue ? (object)holyCommunionDetails.DateOfBaptism : DBNull.Value
            },
            new SqlParameter("@Father", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Father) ?? DBNull.Value
            },
            new SqlParameter("@Mother", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Mother) ?? DBNull.Value
            },
            new SqlParameter("@Notes", SqlDbType.NVarChar, -1) // -1 for NVARCHAR(MAX)
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.Notes) ?? DBNull.Value
            },
            new SqlParameter("@ChurchName", SqlDbType.NVarChar, 255) // Adjust if needed
            {
                Direction = ParameterDirection.Input,
                Value = (object)ReturnVal(holyCommunionDetails.ChurchName) ?? DBNull.Value
            },
            new SqlParameter("@FHCReports", SqlDbType.Structured)
            {
                Direction = ParameterDirection.Input,
                TypeName = "dbo.FHCReportTableType",
                Value = fhcReportTable
            }
                };

                // Execute the stored procedure
                ServiceDBO obService = new ServiceDBO(churchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateFHCData", param); // Ensure the procedure name matches
            }
            catch (Exception ex)
            {
                // Log the error and return failure code
                ErrorLogException.LogError(ex);
                return 0;
            }
        }



        // Placeholder for ReturnVal method
        private static object ReturnVal(object value)
        {
            return value ?? DBNull.Value;
        }

        public static DataTable GetHolyDetailsByName(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GeyHolyDetailsByName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetHolyDetailsByID(string churchName, string regNo, string name, DateTime? dateOfBirth)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@RegNo", SqlDbType.NVarChar) { Value = (object)regNo ?? DBNull.Value },
                    new SqlParameter("@Name", SqlDbType.NVarChar) { Value = (object)name ?? DBNull.Value },
                    //new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = (object)dateOfBirth ?? DBNull.Value }
                };

                ServiceDBO obService = new ServiceDBO(churchName, 0);
                DataTable result = obService.Return_DataTable("GetHolyCommunionDetails", parameters);
                return result;
            }
            catch (SqlException sqlEx)
            {
                ErrorLogException.LogError(sqlEx);
                return new DataTable();
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }



        public static DataSet GetHolyDetailsByReg(string chruchName, string RegistrationNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar)
            {
                Direction = ParameterDirection.Input,
                Value = RegistrationNo
            }
                };

                ServiceDBO obService = new ServiceDBO(chruchName, 0);

                return obService.Return_DataSet("GetFHCDataByRegistrationNumber", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataSet();
            }
        }



        public static DataTable DeleteHolyCommunionByID(string churchName, string registrationNumber)
        {
            try
            {
                
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNumber", SqlDbType.NVarChar) 
            {
                Direction = ParameterDirection.Input,
                Value = registrationNumber 
            }
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("DeleteHolyCommunionByRegNumber", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); 
            }
        }


        #endregion

        #region Community

        public static int InsertCommunityDetails(AddComunityViewModel holyCommunionDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[10];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(holyCommunionDetails.ChruchName));

                param[1] = new SqlParameter("@CommunityName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(holyCommunionDetails.CommunityName));

                param[2] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Designation));

                param[3] = new SqlParameter("@Mailid", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Mailid));

                param[4] = new SqlParameter("@MemberID", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(holyCommunionDetails.MemberID));

                param[5] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Name));

                param[6] = new SqlParameter("@Phoneno", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Phoneno));

                param[7] = new SqlParameter("@Surname", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Surname));

                param[8] = new SqlParameter("@ToYear", SqlDbType.Date);
                param[8].Direction = ParameterDirection.Input;
                if (holyCommunionDetails.ToYear == DateTime.MinValue)
                {
                    param[8].Value = Convert.ToString(holyCommunionDetails.ToYear);
                }
                else
                {
                    param[8].Value = Convert.ToString(holyCommunionDetails.ToYear);
                }
                param[9] = new SqlParameter("@FromYear", SqlDbType.Date);
                param[9].Direction = ParameterDirection.Input;
                if (holyCommunionDetails.FromYear == DateTime.MinValue)
                {
                    param[9].Value = Convert.ToString(holyCommunionDetails.FromYear);
                }
                else
                {
                    param[9].Value = Convert.ToString(holyCommunionDetails.FromYear);
                }

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertCommunityDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetCommunityDetailsByName(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetCommunityDetailsByDesignation", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }
        public static DataTable GetCommunityDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetCommunityByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static int UpdateCommunityDetails(AddComunityViewModel holyCommunionDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[11];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(holyCommunionDetails.ChruchName));

                param[1] = new SqlParameter("@CommunityName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(holyCommunionDetails.CommunityName));

                param[2] = new SqlParameter("@Designation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Designation));

                param[3] = new SqlParameter("@Mailid", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Mailid));

                param[4] = new SqlParameter("@MemberID", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(holyCommunionDetails.MemberID));

                param[5] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Name));

                param[6] = new SqlParameter("@Phoneno", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Phoneno));

                param[7] = new SqlParameter("@Surname", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(holyCommunionDetails.Surname));

                param[8] = new SqlParameter("@ToYear", SqlDbType.Date);
                param[8].Direction = ParameterDirection.Input;
                if (holyCommunionDetails.ToYear == DateTime.MinValue)
                {
                    param[8].Value = Convert.ToString(holyCommunionDetails.ToYear);
                }
                else
                {
                    param[8].Value = Convert.ToString(holyCommunionDetails.ToYear);
                }
                param[9] = new SqlParameter("@FromYear", SqlDbType.Date);
                param[9].Direction = ParameterDirection.Input;
                if (holyCommunionDetails.FromYear == DateTime.MinValue)
                {
                    param[9].Value = Convert.ToString(holyCommunionDetails.FromYear);
                }
                else
                {
                    param[9].Value = Convert.ToString(holyCommunionDetails.FromYear);
                }

                param[10] = new SqlParameter("@Id", SqlDbType.Int);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = holyCommunionDetails.Id;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateCommunityByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        #endregion

        #region Marriage 

        //public static DataTable GetMarriageAllDeatils(string churchName)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[]
        //        {
        //        new SqlParameter("@ChurchName", churchName)
        //        };
        //        ServiceDBO obService = new ServiceDBO(churchName, 0);
        //        return obService.Return_DataTable("GetMarriageDetails", param);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return new DataTable(); 
        //    }
        //}

        public static DataTable GetMarriageAllDeatils(string churchName, string registrationNo, string bridegroomName, string brideName, DateTime? dateOfMarriage, int pageNumber, int pageSize)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                   
                    new SqlParameter("@RegistrationNo", SqlDbType.NVarChar) { Value = (object)registrationNo ?? DBNull.Value },
                    new SqlParameter("@BridegroomName", SqlDbType.NVarChar) { Value = (object)bridegroomName ?? DBNull.Value },
                    new SqlParameter("@BrideName", SqlDbType.NVarChar) { Value = (object)brideName ?? DBNull.Value },
                    new SqlParameter("@DateOfMarriage", SqlDbType.VarChar) { Value = (object)dateOfMarriage ?? DBNull.Value }  // DateTime is handled properly
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetMarriageDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); 
            }

        }
        public static int InsertMarriageFormDetails(MarriageFormModel formDetails, string churchNo)
        {
            try
            {
                // Initialize the list of SQL parameters
                List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@RegistrationNo", SqlDbType.NVarChar, 50) { Value = (object)formDetails.RegistrationNo ?? DBNull.Value },
            new SqlParameter("@PlaceOfMarriage", SqlDbType.NVarChar, 255) { Value = (object)formDetails.PlaceOfMarriage ?? DBNull.Value },
            new SqlParameter("@DateOfMarriage", SqlDbType.DateTime) { Value = formDetails.DateOfMarriage.HasValue ? (object)formDetails.DateOfMarriage.Value : DBNull.Value },
            new SqlParameter("@MinisterOfMarriage", SqlDbType.NVarChar, 255) { Value = (object)formDetails.MinisterOfMarriage ?? DBNull.Value },
            new SqlParameter("@ChurchOfMarriage", SqlDbType.NVarChar, 255) { Value = (object)formDetails.ChurchOfMarriage ?? DBNull.Value },
            new SqlParameter("@IsReligionConversion", SqlDbType.NVarChar, 50) { Value = (object)formDetails.IsReligionConversion ?? DBNull.Value },
            new SqlParameter("@BridegroomBaptismParish", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomBaptismParish ?? DBNull.Value },
            new SqlParameter("@BrideBaptismParish", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideBaptismParish ?? DBNull.Value },
            new SqlParameter("@BridegroomParish", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomParish ?? DBNull.Value },
            new SqlParameter("@BrideParish", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideParish ?? DBNull.Value },
            new SqlParameter("@BridegroomName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomName ?? DBNull.Value },
            new SqlParameter("@BrideName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideName ?? DBNull.Value },
            new SqlParameter("@BridegroomSurname", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomSurname ?? DBNull.Value },
            new SqlParameter("@BrideSurname", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideSurname ?? DBNull.Value },
            new SqlParameter("@BridegroomDOB", SqlDbType.DateTime) { Value = formDetails.BridegroomDOB.HasValue ? (object)formDetails.BridegroomDOB.Value : DBNull.Value },
            new SqlParameter("@BrideDOB", SqlDbType.DateTime) { Value = formDetails.BrideDOB.HasValue ? (object)formDetails.BrideDOB.Value : DBNull.Value },
            new SqlParameter("@BridegroomAge", SqlDbType.Int) { Value = formDetails.BridegroomAge.HasValue ? (object)formDetails.BridegroomAge.Value : DBNull.Value },
            new SqlParameter("@BrideAge", SqlDbType.Int) { Value = formDetails.BrideAge.HasValue ? (object)formDetails.BrideAge.Value : DBNull.Value },
            new SqlParameter("@BridegroomPOB", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomPOB ?? DBNull.Value },
            new SqlParameter("@BridePOB", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridePOB ?? DBNull.Value },
            new SqlParameter("@BridegroomStatus", SqlDbType.NVarChar, 50) { Value = (object)formDetails.BridegroomStatus ?? DBNull.Value },
            new SqlParameter("@BrideStatus", SqlDbType.NVarChar, 50) { Value = (object)formDetails.BrideStatus ?? DBNull.Value },
            new SqlParameter("@BridegroomDofBaptism", SqlDbType.DateTime) { Value = formDetails.BridegroomDofBaptism.HasValue ? (object)formDetails.BridegroomDofBaptism.Value : DBNull.Value },
            new SqlParameter("@BrideDofBaptism", SqlDbType.DateTime) { Value = formDetails.BrideDofBaptism.HasValue ? (object)formDetails.BrideDofBaptism.Value : DBNull.Value },
            new SqlParameter("@BridegroomCofBaptism", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomCofBaptism ?? DBNull.Value },
            new SqlParameter("@BrideCofBaptism", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideCofBaptism ?? DBNull.Value },
            new SqlParameter("@BridegroomDofConfirmation", SqlDbType.DateTime) { Value = formDetails.BridegroomDofConfirmation.HasValue ? (object)formDetails.BridegroomDofConfirmation.Value : DBNull.Value },
            new SqlParameter("@BrideCofConfirmation", SqlDbType.DateTime) { Value = formDetails.BrideCofConfirmation.HasValue ? (object)formDetails.BrideCofConfirmation.Value : DBNull.Value },
            new SqlParameter("@BridegroomPofConfirmation", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomPofConfirmation ?? DBNull.Value },
            new SqlParameter("@BridePofConfirmation", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridePofConfirmation ?? DBNull.Value },
            new SqlParameter("@BridegroomOccupation", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomOccupation ?? DBNull.Value },
            new SqlParameter("@BrideOccupation", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideOccupation ?? DBNull.Value },
            new SqlParameter("@BridegroomReAddress", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomReAddress ?? DBNull.Value },
            new SqlParameter("@BrideReAddress", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideReAddress ?? DBNull.Value },
            new SqlParameter("@BridegroomCountry", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomCountry ?? DBNull.Value },
            new SqlParameter("@BrideCountry", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideCountry ?? DBNull.Value },
            new SqlParameter("@BridegroomFName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomFName ?? DBNull.Value },
            new SqlParameter("@BrideFName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideFName ?? DBNull.Value },
            new SqlParameter("@BridegroomMName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomMName ?? DBNull.Value },
            new SqlParameter("@BrideMName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideMName ?? DBNull.Value },
            new SqlParameter("@BridegroomWName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomWName ?? DBNull.Value },
            new SqlParameter("@BrideWName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideWName ?? DBNull.Value },
            new SqlParameter("@BridegroomDomicile", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BridegroomDomicile ?? DBNull.Value },
            new SqlParameter("@BrideDomicile", SqlDbType.NVarChar, 255) { Value = (object)formDetails.BrideDomicile ?? DBNull.Value },
            new SqlParameter("@BannLicence", SqlDbType.Int) { Value = formDetails.BannLicence.HasValue ? (object)formDetails.BannLicence.Value : DBNull.Value },
            new SqlParameter("@Impediments", SqlDbType.NVarChar, 255) { Value = (object)formDetails.Impediments ?? DBNull.Value },
            new SqlParameter("@Notes", SqlDbType.NVarChar, -1) { Value = (object)formDetails.Notes ?? DBNull.Value },
            new SqlParameter("@ChurchName", SqlDbType.NVarChar, 255) { Value = (object)formDetails.ChurchName ?? DBNull.Value },
            new SqlParameter("@AttendedCourse", SqlDbType.NVarChar, 255) { Value = (object)formDetails.AttendedCourse ?? DBNull.Value }
        };

                // Create and add the table-valued parameter for MarriageReports
                SqlParameter tvpMarriageReports = new SqlParameter
                {
                    ParameterName = "@MarriageReports",
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "dbo.MarriageReportType",
                    Value = CreateMarriageReportDataTable(formDetails.MarriageReport) // Method to create DataTable from formDetails.MarriageReport
                };
                parameters.Add(tvpMarriageReports);
                SqlParameter[] paramArray = parameters.ToArray();

                ServiceDBO obService = new ServiceDBO(churchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertMarriageFormDetail", paramArray);
            }
            catch (Exception ex)
            {
                // Log the exception and return 0
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        //private static object CreateMarriageReportDataTable(List<Models.Chruch.Marriage.MarriageReport> marriageReport)
        //{
        //    throw new NotImplementedException();
        //}


        //public static int InsertMarriageFormDetails(MarriageFormModel formDetails, string churchNo)
        //{
        //    try
        //    {

        //        List<SqlParameter> parameters = new List<SqlParameter>();
        //        parameters.Add(new SqlParameter("@RegistrationNo", SqlDbType.NVarChar) { Value = (object)formDetails.RegistrationNo ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@PlaceOfMarriage", SqlDbType.NVarChar) { Value = (object)formDetails.PlaceOfMarriage ?? DBNull.Value });

        //        SqlParameter dateOfMarriageParam = new SqlParameter("@DateOfMarriage", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.DateOfMarriage.HasValue ? (object)formDetails.DateOfMarriage.Value : DBNull.Value
        //        };
        //        parameters.Add(dateOfMarriageParam);

        //        parameters.Add(new SqlParameter("@MinisterOfMarriage", SqlDbType.NVarChar) { Value = (object)formDetails.MinisterOfMarriage ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@ChurchOfMarriage", SqlDbType.NVarChar) { Value = (object)formDetails.ChurchOfMarriage ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@IsReligionConversion", SqlDbType.NVarChar) { Value = (object)formDetails.IsReligionConversion ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomBaptismParish", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomBaptismParish ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideBaptismParish", SqlDbType.NVarChar) { Value = (object)formDetails.BrideBaptismParish ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomParish", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomParish ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideParish", SqlDbType.NVarChar) { Value = (object)formDetails.BrideParish ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomSurname", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomSurname ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideSurname", SqlDbType.NVarChar) { Value = (object)formDetails.BrideSurname ?? DBNull.Value });

        //        parameters.Add(new SqlParameter("@BridegroomDOB", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BridegroomDOB.HasValue ? (object)formDetails.BridegroomDOB.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BrideDOB", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BrideDOB.HasValue ? (object)formDetails.BrideDOB.Value : DBNull.Value
        //        });

        //        parameters.Add(new SqlParameter("@BridegroomAge", SqlDbType.Int) { Value = (object)formDetails.BridegroomAge ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideAge", SqlDbType.Int) { Value = (object)formDetails.BrideAge ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomPOB", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomPOB ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridePOB", SqlDbType.NVarChar) { Value = (object)formDetails.BridePOB ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomStatus", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomStatus ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideStatus", SqlDbType.NVarChar) { Value = (object)formDetails.BrideStatus ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomDofBaptism", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BridegroomDofBaptism.HasValue ? (object)formDetails.BridegroomDofBaptism.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BrideDofBaptism", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BrideDofBaptism.HasValue ? (object)formDetails.BrideDofBaptism.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BridegroomCofBaptism", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BridegroomCofBaptism.HasValue ? (object)formDetails.BridegroomCofBaptism.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BrideCofBaptism", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BrideCofBaptism.HasValue ? (object)formDetails.BrideCofBaptism.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BridegroomDofConfirmation", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BridegroomDofConfirmation.HasValue ? (object)formDetails.BridegroomDofConfirmation.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BrideCofConfirmation", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BrideCofConfirmation.HasValue ? (object)formDetails.BrideCofConfirmation.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BridegroomPofConfirmation", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BridegroomPofConfirmation.HasValue ? (object)formDetails.BridegroomPofConfirmation.Value : DBNull.Value
        //        });
        //        parameters.Add(new SqlParameter("@BridePofConfirmation", SqlDbType.DateTime)
        //        {
        //            Value = formDetails.BridePofConfirmation.HasValue ? (object)formDetails.BridePofConfirmation.Value : DBNull.Value
        //        });

        //        parameters.Add(new SqlParameter("@BridegroomOccupation", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomOccupation ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideOccupation", SqlDbType.NVarChar) { Value = (object)formDetails.BrideOccupation ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomReAddress", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomReAddress ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideReAddress", SqlDbType.NVarChar) { Value = (object)formDetails.BrideReAddress ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomCountry", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomCountry ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideCountry", SqlDbType.NVarChar) { Value = (object)formDetails.BrideCountry ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomFName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomFName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideFName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideFName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomMName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomMName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideMName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideMName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@AttendedCourse", SqlDbType.NVarChar) { Value = (object)formDetails.AttendedCourse ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomWName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomWName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideWName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideWName ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BridegroomDomicile", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomDomicile ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BrideDomicile", SqlDbType.NVarChar) { Value = (object)formDetails.BrideDomicile ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@BannLicence", SqlDbType.NVarChar) { Value = (object)formDetails.BannLicence ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@Impediments", SqlDbType.NVarChar) { Value = (object)formDetails.Impediments ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@Notes", SqlDbType.NVarChar) { Value = (object)formDetails.Notes ?? DBNull.Value });
        //        parameters.Add(new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = (object)formDetails.ChurchName ?? DBNull.Value });

        //        SqlParameter tvpMarriageReports = new SqlParameter
        //        {
        //            ParameterName = "@MarriageReports",
        //            SqlDbType = SqlDbType.Structured,
        //            TypeName = "dbo.MarriageReportType",
        //            Value = CreateMarriageReportDataTable(formDetails.MarriageReport) 
        //        };
        //        parameters.Add(tvpMarriageReports);

        //        SqlParameter[] paramArray = parameters.ToArray();

        //        ServiceDBO obService = new ServiceDBO(churchNo, 0);
        //        return obService.InsetUpdateDeleteRecord("InsertMarriageFormDetail", paramArray);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return 0;
        //    }
        //}

        private static DataTable CreateMarriageReportDataTable(IEnumerable<Models.Chruch.Marriage.MarriageReport> reports)
        {
            DataTable table = new DataTable();
            table.Columns.Add("IssueDate", typeof(DateTime));
            table.Columns.Add("Remark", typeof(string));

            foreach (var report in reports)
            {
                table.Rows.Add(report.IssueDate, report.Remark);
            }

            return table;
        }



        public static int UpdateMarriageDetails(MarriageFormModel formDetails, string chruchNo)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@RegistrationNo", SqlDbType.NVarChar) { Value = (object)formDetails.RegistrationNo ?? DBNull.Value });
                parameters.Add(new SqlParameter("@PlaceOfMarriage", SqlDbType.NVarChar) { Value = (object)formDetails.PlaceOfMarriage ?? DBNull.Value });

                SqlParameter dateOfMarriageParam = new SqlParameter("@DateOfMarriage", SqlDbType.DateTime);
                if (formDetails.DateOfMarriage.HasValue)
                {
                    dateOfMarriageParam.Value = formDetails.DateOfMarriage.Value;
                }
                else
                {
                    dateOfMarriageParam.Value = DBNull.Value;
                }
                parameters.Add(dateOfMarriageParam);

                parameters.Add(new SqlParameter("@MinisterOfMarriage", SqlDbType.NVarChar) { Value = (object)formDetails.MinisterOfMarriage ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ChurchOfMarriage", SqlDbType.NVarChar) { Value = (object)formDetails.ChurchOfMarriage ?? DBNull.Value });
                parameters.Add(new SqlParameter("@IsReligionConversion", SqlDbType.NVarChar) { Value = (object)formDetails.IsReligionConversion ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomBaptismParish", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomBaptismParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideBaptismParish", SqlDbType.NVarChar) { Value = (object)formDetails.BrideBaptismParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomParish", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideParish", SqlDbType.NVarChar) { Value = (object)formDetails.BrideParish ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomSurname", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomSurname ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideSurname", SqlDbType.NVarChar) { Value = (object)formDetails.BrideSurname ?? DBNull.Value });
                SqlParameter bridegroomDOBParam = new SqlParameter("@BridegroomDOB", SqlDbType.DateTime);
                if (formDetails.BridegroomDOB.HasValue)
                {
                    bridegroomDOBParam.Value = formDetails.BridegroomDOB.Value;
                }
                else
                {
                    bridegroomDOBParam.Value = DBNull.Value;
                }
                parameters.Add(bridegroomDOBParam);

                SqlParameter brideDOBParam = new SqlParameter("@BrideDOB", SqlDbType.DateTime);
                if (formDetails.BrideDOB.HasValue)
                {
                    brideDOBParam.Value = formDetails.BrideDOB.Value;
                }
                else
                {
                    brideDOBParam.Value = DBNull.Value;
                }
                parameters.Add(brideDOBParam);

                parameters.Add(new SqlParameter("@BridegroomAge", SqlDbType.Int) { Value = (object)formDetails.BridegroomAge ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideAge", SqlDbType.Int) { Value = (object)formDetails.BrideAge ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomPOB", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomPOB ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridePOB", SqlDbType.NVarChar) { Value = (object)formDetails.BridePOB ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomStatus", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomStatus ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideStatus", SqlDbType.NVarChar) { Value = (object)formDetails.BrideStatus ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomDofBaptism", SqlDbType.DateTime) { Value = formDetails.BridegroomDofBaptism.HasValue ? (object)formDetails.BridegroomDofBaptism.Value : DBNull.Value });
                parameters.Add(new SqlParameter("@BrideDofBaptism", SqlDbType.DateTime) { Value = formDetails.BrideDofBaptism.HasValue ? (object)formDetails.BrideDofBaptism.Value : DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomCofBaptism", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomCofBaptism ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideCofBaptism", SqlDbType.NVarChar) { Value = (object)formDetails.BrideCofBaptism ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomDofConfirmation", SqlDbType.DateTime) { Value = formDetails.BridegroomDofConfirmation.HasValue ? (object)formDetails.BridegroomDofConfirmation.Value : DBNull.Value });
                parameters.Add(new SqlParameter("@BrideCofConfirmation", SqlDbType.DateTime) { Value = formDetails.BrideCofConfirmation.HasValue ? (object)formDetails.BrideCofConfirmation.Value : DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomPofConfirmation", SqlDbType.NVarChar) { Value =(object) formDetails.BridegroomPofConfirmation ??  DBNull.Value });
                parameters.Add(new SqlParameter("@BridePofConfirmation", SqlDbType.NVarChar) { Value = (object) formDetails.BridePofConfirmation ?? DBNull.Value });

                parameters.Add(new SqlParameter("@BridegroomOccupation", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomOccupation ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideOccupation", SqlDbType.NVarChar) { Value = (object)formDetails.BrideOccupation ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomReAddress", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomReAddress ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideReAddress", SqlDbType.NVarChar) { Value = (object)formDetails.BrideReAddress ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomCountry", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomCountry ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideCountry", SqlDbType.NVarChar) { Value = (object)formDetails.BrideCountry ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomFName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomFName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideFName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideFName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomMName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomMName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideMName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideMName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@AttendedCourse", SqlDbType.NVarChar) { Value = (object)formDetails.AttendedCourse ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomWName", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomWName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideWName", SqlDbType.NVarChar) { Value = (object)formDetails.BrideWName ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BridegroomDomicile", SqlDbType.NVarChar) { Value = (object)formDetails.BridegroomDomicile ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BrideDomicile", SqlDbType.NVarChar) { Value = (object)formDetails.BrideDomicile ?? DBNull.Value });
                parameters.Add(new SqlParameter("@BannLicence", SqlDbType.Int)
                {
                    Value = formDetails.BannLicence.HasValue
             ? (object)formDetails.BannLicence.Value
             : DBNull.Value
                });

                parameters.Add(new SqlParameter("@Impediments", SqlDbType.NVarChar) { Value = (object)formDetails.Impediments ?? DBNull.Value });
                parameters.Add(new SqlParameter("@Notes", SqlDbType.NVarChar) { Value = (object)formDetails.Notes ?? DBNull.Value });
                parameters.Add(new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = (object)formDetails.ChurchName ?? DBNull.Value });

                var tvpMarriageReports = new SqlParameter
                {
                    ParameterName = "@MarriageReports",
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "dbo.MarriageReportType",
                    Value = CreateMarriageReportDataTable(formDetails.MarriageReport)
                };
                parameters.Add(tvpMarriageReports);

                SqlParameter[] paramArray = parameters.ToArray();

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateMarriageDetails", paramArray);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        //private static DataTable CreateMarriageReportDataTable(List<PSP.Models.Chruch.Marriage.MarriageReport> marriageReports)
        //{
        //    DataTable table = new DataTable();
        //    table.Columns.Add("ReportId", typeof(int));
        //    table.Columns.Add("ReportDetails", typeof(string));
        //    // Add other columns as needed

        //    foreach (var report in marriageReports)
        //    {
        //        DataRow row = table.NewRow();
        //        row["ReportId"] = report.IssueDate;
        //        row["ReportDetails"] = report.Remark;
        //        // Set other properties as needed

        //        table.Rows.Add(row);
        //    }

        //    return table;
        //}
        private static DataTable CreateMarriageReportDataTable(IEnumerable<Models.MarriageReport> reports)
        {
            DataTable table = new DataTable();
            table.Columns.Add("IssueDate", typeof(DateTime));
            table.Columns.Add("Remark", typeof(string));

            foreach (var report in reports)
            {
                table.Rows.Add(report.IssueDate, report.Remark);
            }

            return table;
        }


        public static DataTable GetMarriageDetailsByBrideGroomName(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@BrideGroomName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetMarriageDetailsByBrideGroomName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetMarriageDetailsByBrideName(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@BrideName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetMarriageDetailsByBrideName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetMarriageDetailsByID(string registrationNo, string churchName)
        {
            try
            {
                
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNo", SqlDbType.VarChar)
            {
                Direction = ParameterDirection.Input,
                Value = registrationNo ?? (object)DBNull.Value
            }
                };
                ServiceDBO serviceDBO = new ServiceDBO(churchName, 0);

     
                return serviceDBO.Return_DataTable("GetMarriageDetailsByRegNo", parameters);
            }
            catch (Exception ex)
            {
                // Log the exception
                ErrorLogException.LogError(ex);
                // Return an empty DataTable on error
                return new DataTable();
            }
        }



        public static DataTable DeleteGetDataTableMarriage(string chruchName, string RegistrationNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@RegistrationNo", SqlDbType.NVarChar, 255);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = RegistrationNo;  
                ServiceDBO obService = new ServiceDBO(chruchName, 0);

                return obService.Return_DataTable("DeleteMarriageByRegNo", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        #endregion

        #region Betrothal 
        public static int InsertBetrothalDetails(AddBetrothalModel BetrothalViewModel, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[38];
                param[0] = new SqlParameter("@DateOfBetrothal", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.DateOfBetrothal == DateTime.MinValue)
                {
                    param[0].Value = "";
                }
                else
                {
                    param[0].Value = Convert.ToString(BetrothalViewModel.DateOfBetrothal);
                }



                param[1] = new SqlParameter("@BGbaptismName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGbaptismName));

                param[2] = new SqlParameter("@BGSurname", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGSurname));

                param[3] = new SqlParameter("@BGAddress", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGAddress));

                param[4] = new SqlParameter("@BGParish", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGParish));

                param[5] = new SqlParameter("@BGSuiChurch", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGSuiChurch));

                param[6] = new SqlParameter("@BGFather", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGFather));


                param[7] = new SqlParameter("@BGMother", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGMother));

                param[8] = new SqlParameter("@BGParishDio", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGParishDio));

                param[9] = new SqlParameter("@BGDOBirth", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BGDOBirth == DateTime.MinValue)
                {
                    param[22].Value = "";
                }
                else
                {
                    param[22].Value = Convert.ToString(BetrothalViewModel.BGDOBirth);
                }


                param[10] = new SqlParameter("@BGDOBaptism", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BGDOBaptism == DateTime.MinValue)
                {
                    param[10].Value = "";
                }
                else
                {
                    param[10].Value = Convert.ToString(BetrothalViewModel.BGDOBaptism);
                }


                param[11] = new SqlParameter("@BGPlaceOfBaptism", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGPlaceOfBaptism));


                param[12] = new SqlParameter("@BBaptismName", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                param[12].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BBaptismName));

                param[13] = new SqlParameter("@BSurname", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGSurname));

                param[14] = new SqlParameter("@BAddress", SqlDbType.NVarChar);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BAddress));

                param[15] = new SqlParameter("@BParish", SqlDbType.NVarChar);
                param[15].Direction = ParameterDirection.Input;
                param[15].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BParish));

                param[16] = new SqlParameter("@BSuriChruch", SqlDbType.NVarChar);
                param[16].Direction = ParameterDirection.Input;
                param[16].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BSuriChruch));

                param[17] = new SqlParameter("@BFather", SqlDbType.NVarChar);
                param[17].Direction = ParameterDirection.Input;
                param[17].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BFather));

                param[18] = new SqlParameter("@BMother", SqlDbType.NVarChar);
                param[18].Direction = ParameterDirection.Input;
                param[18].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BMother));

                param[19] = new SqlParameter("@BParishDio", SqlDbType.NVarChar);
                param[19].Direction = ParameterDirection.Input;
                param[19].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGParishDio));

                param[20] = new SqlParameter("@BDOBrith", SqlDbType.NVarChar);
                param[20].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BDOBrith == DateTime.MinValue)
                {
                    param[20].Value = "";
                }
                else
                {
                    param[20].Value = Convert.ToString(BetrothalViewModel.BDOBrith);
                }



                param[21] = new SqlParameter("@BDOBaptism", SqlDbType.NVarChar);
                param[21].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BDOBaptism == DateTime.MinValue)
                {
                    param[21].Value = "";
                }
                else
                {
                    param[21].Value = Convert.ToString(BetrothalViewModel.BDOBaptism);
                }


                param[22] = new SqlParameter("@BPlaceOfBaptism", SqlDbType.NVarChar);
                param[22].Direction = ParameterDirection.Input;
                param[23].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BPlaceOfBaptism));


                param[23] = new SqlParameter("@SignOfBrideGroom", SqlDbType.NVarChar);
                param[23].Direction = ParameterDirection.Input;
                param[23].Value = Convert.ToString(ReturnVal(BetrothalViewModel.SignOfBrideGroom));

                param[24] = new SqlParameter("@SignOfBride", SqlDbType.NVarChar);
                param[24].Direction = ParameterDirection.Input;
                param[24].Value = Convert.ToString(ReturnVal(BetrothalViewModel.SignOfBride));

                param[25] = new SqlParameter("@Minister", SqlDbType.NVarChar);
                param[25].Direction = ParameterDirection.Input;
                param[25].Value = Convert.ToString(ReturnVal(BetrothalViewModel.Minister));

                param[26] = new SqlParameter("@W1Name", SqlDbType.NVarChar);
                param[26].Direction = ParameterDirection.Input;
                param[26].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W1Name));

                param[27] = new SqlParameter("@W1Parish", SqlDbType.NVarChar);
                param[27].Direction = ParameterDirection.Input;
                param[27].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W1Parish));

                param[28] = new SqlParameter("@W1Sign", SqlDbType.NVarChar);
                param[28].Direction = ParameterDirection.Input;
                param[28].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W1Sign));

                param[29] = new SqlParameter("@W2Name", SqlDbType.NVarChar);
                param[29].Direction = ParameterDirection.Input;
                param[29].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W2Name));


                param[30] = new SqlParameter("@W2Parish", SqlDbType.NVarChar);
                param[30].Direction = ParameterDirection.Input;
                param[30].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W2Parish));

                param[31] = new SqlParameter("@W2Sign", SqlDbType.NVarChar);
                param[31].Direction = ParameterDirection.Input;
                param[31].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W2Sign));

                param[32] = new SqlParameter("@DOBanns", SqlDbType.NVarChar);
                param[32].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.DOBanns == DateTime.MinValue)
                {
                    param[32].Value = "";
                }
                else
                {
                    param[32].Value = Convert.ToString(BetrothalViewModel.DOBanns);
                }



                param[33] = new SqlParameter("@DOMarriage", SqlDbType.NVarChar);
                param[33].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.DOMarriage == DateTime.MinValue)
                {
                    param[33].Value = "";
                }
                else
                {
                    param[33].Value = Convert.ToString(BetrothalViewModel.DOMarriage);
                }



                param[34] = new SqlParameter("@PlaceOfMarriage", SqlDbType.NVarChar);
                param[34].Direction = ParameterDirection.Input;
                param[34].Value = Convert.ToString(ReturnVal(BetrothalViewModel.PlaceOfMarriage));

                param[35] = new SqlParameter("@PermissionObtined", SqlDbType.NVarChar);
                param[35].Direction = ParameterDirection.Input;
                param[35].Value = Convert.ToString(ReturnVal(BetrothalViewModel.PermissionObtined));

                param[36] = new SqlParameter("@NameAndSignOfPriest", SqlDbType.NVarChar);
                param[36].Direction = ParameterDirection.Input;
                param[36].Value = Convert.ToString(ReturnVal(BetrothalViewModel.NameAndSignOfPriest));

                param[37] = new SqlParameter("@Remarks", SqlDbType.NVarChar);
                param[37].Direction = ParameterDirection.Input;
                param[37].Value = Convert.ToString(ReturnVal(BetrothalViewModel.Remarks ));



                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertBetrothalDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdateBetrothalDetails(AddBetrothalModel BetrothalViewModel, string chruchNo)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[39];
                param[0] = new SqlParameter("@DateOfBetrothal", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.DateOfBetrothal == DateTime.MinValue)
                {
                    param[0].Value = "";
                }
                else
                {
                    param[0].Value = Convert.ToString(BetrothalViewModel.DateOfBetrothal);
                }



                param[1] = new SqlParameter("@BGbaptismName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGbaptismName));

                param[2] = new SqlParameter("@BGSurname", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGSurname));

                param[3] = new SqlParameter("@BGAddress", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGAddress));

                param[4] = new SqlParameter("@BGParish", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGParish));

                param[5] = new SqlParameter("@BGSuiChurch", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGSuiChurch));

                param[6] = new SqlParameter("@BGFather", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGFather));


                param[7] = new SqlParameter("@BGMother", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGMother));

                param[8] = new SqlParameter("@BGParishDio", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGParishDio));

                param[9] = new SqlParameter("@BGDOBirth", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BGDOBirth == DateTime.MinValue)
                {
                    param[22].Value = "";
                }
                else
                {
                    param[22].Value = Convert.ToString(BetrothalViewModel.BGDOBirth);
                }


                param[10] = new SqlParameter("@BGDOBaptism", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BGDOBaptism == DateTime.MinValue)
                {
                    param[10].Value = "";
                }
                else
                {
                    param[10].Value = Convert.ToString(BetrothalViewModel.BGDOBaptism);
                }


                param[11] = new SqlParameter("@BGPlaceOfBaptism", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGPlaceOfBaptism));


                param[12] = new SqlParameter("@BBaptismName", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                param[12].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BBaptismName));

                param[13] = new SqlParameter("@BSurname", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGSurname));

                param[14] = new SqlParameter("@BAddress", SqlDbType.NVarChar);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BAddress));

                param[15] = new SqlParameter("@BParish", SqlDbType.NVarChar);
                param[15].Direction = ParameterDirection.Input;
                param[15].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BParish));

                param[16] = new SqlParameter("@BSuriChruch", SqlDbType.NVarChar);
                param[16].Direction = ParameterDirection.Input;
                param[16].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BSuriChruch));

                param[17] = new SqlParameter("@BFather", SqlDbType.NVarChar);
                param[17].Direction = ParameterDirection.Input;
                param[17].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BFather));

                param[18] = new SqlParameter("@BMother", SqlDbType.NVarChar);
                param[18].Direction = ParameterDirection.Input;
                param[18].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BMother));

                param[19] = new SqlParameter("@BParishDio", SqlDbType.NVarChar);
                param[19].Direction = ParameterDirection.Input;
                param[19].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BGParishDio));

                param[20] = new SqlParameter("@BDOBrith", SqlDbType.NVarChar);
                param[20].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BDOBrith == DateTime.MinValue)
                {
                    param[20].Value = "";
                }
                else
                {
                    param[20].Value = Convert.ToString(BetrothalViewModel.BDOBrith);
                }



                param[21] = new SqlParameter("@BDOBaptism", SqlDbType.NVarChar);
                param[21].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.BDOBaptism == DateTime.MinValue)
                {
                    param[21].Value = "";
                }
                else
                {
                    param[21].Value = Convert.ToString(BetrothalViewModel.BDOBaptism);
                }


                param[22] = new SqlParameter("@BPlaceOfBaptism", SqlDbType.NVarChar);
                param[22].Direction = ParameterDirection.Input;
                param[23].Value = Convert.ToString(ReturnVal(BetrothalViewModel.BPlaceOfBaptism));


                param[23] = new SqlParameter("@SignOfBrideGroom", SqlDbType.NVarChar);
                param[23].Direction = ParameterDirection.Input;
                param[23].Value = Convert.ToString(ReturnVal(BetrothalViewModel.SignOfBrideGroom));

                param[24] = new SqlParameter("@SignOfBride", SqlDbType.NVarChar);
                param[24].Direction = ParameterDirection.Input;
                param[24].Value = Convert.ToString(ReturnVal(BetrothalViewModel.SignOfBride));

                param[25] = new SqlParameter("@Minister", SqlDbType.NVarChar);
                param[25].Direction = ParameterDirection.Input;
                param[25].Value = Convert.ToString(ReturnVal(BetrothalViewModel.Minister));

                param[26] = new SqlParameter("@W1Name", SqlDbType.NVarChar);
                param[26].Direction = ParameterDirection.Input;
                param[26].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W1Name));

                param[27] = new SqlParameter("@W1Parish", SqlDbType.NVarChar);
                param[27].Direction = ParameterDirection.Input;
                param[27].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W1Parish));

                param[28] = new SqlParameter("@W1Sign", SqlDbType.NVarChar);
                param[28].Direction = ParameterDirection.Input;
                param[28].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W1Sign));

                param[29] = new SqlParameter("@W2Name", SqlDbType.NVarChar);
                param[29].Direction = ParameterDirection.Input;
                param[29].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W2Name));


                param[30] = new SqlParameter("@W2Parish", SqlDbType.NVarChar);
                param[30].Direction = ParameterDirection.Input;
                param[30].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W2Parish));

                param[31] = new SqlParameter("@W2Sign", SqlDbType.NVarChar);
                param[31].Direction = ParameterDirection.Input;
                param[31].Value = Convert.ToString(ReturnVal(BetrothalViewModel.W2Sign));

                param[32] = new SqlParameter("@DOBanns", SqlDbType.NVarChar);
                param[32].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.DOBanns == DateTime.MinValue)
                {
                    param[32].Value = "";
                }
                else
                {
                    param[32].Value = Convert.ToString(BetrothalViewModel.DOBanns);
                }



                param[33] = new SqlParameter("@DOMarriage", SqlDbType.NVarChar);
                param[33].Direction = ParameterDirection.Input;
                if (BetrothalViewModel.DOMarriage == DateTime.MinValue)
                {
                    param[33].Value = "";
                }
                else
                {
                    param[33].Value = Convert.ToString(BetrothalViewModel.DOMarriage);
                }



                param[34] = new SqlParameter("@PlaceOfMarriage", SqlDbType.NVarChar);
                param[34].Direction = ParameterDirection.Input;
                param[34].Value = Convert.ToString(ReturnVal(BetrothalViewModel.PlaceOfMarriage));

                param[35] = new SqlParameter("@PermissionObtined", SqlDbType.NVarChar);
                param[35].Direction = ParameterDirection.Input;
                param[35].Value = Convert.ToString(ReturnVal(BetrothalViewModel.PermissionObtined));

                param[36] = new SqlParameter("@NameAndSignOfPriest", SqlDbType.NVarChar);
                param[36].Direction = ParameterDirection.Input;
                param[36].Value = Convert.ToString(ReturnVal(BetrothalViewModel.NameAndSignOfPriest));

                param[37] = new SqlParameter("@Remarks", SqlDbType.NVarChar);
                param[37].Direction = ParameterDirection.Input;
                param[37].Value = Convert.ToString(ReturnVal(BetrothalViewModel.Remarks));


                param[38] = new SqlParameter("@Id", SqlDbType.Int);
                param[38].Direction = ParameterDirection.Input;
                param[38].Value = BetrothalViewModel.ID;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateBetrothalById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetBetrothalDetailsByBGBaptismName (string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@BGbaptismName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBetrothalDetailsByBGBaptismName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetBetrothalDetailsByBBaptismName (string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@BBaptismName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBetrothalDetailsByBBaptismName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }


        public static DataTable GetBetrothalDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetBetrothalDetailsById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable DeleteGetDataTableBetrothal(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("DeleteBetrothalByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        #endregion

        #region Village Chapel

        public static int InsertVillageChapelDetails(AddVillageChapel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@VillageName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.VillageName));

                param[1] = new SqlParameter("@Capacity", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.Capacity));

                param[2] = new SqlParameter("@ChapelName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChapelName));

                param[3] = new SqlParameter("@Historyofthechapel", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.Historyofthechapel));

                param[4] = new SqlParameter("@Year", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Year));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertVillageChapels", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdateVillageChapelDetails(AddVillageChapel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@VillageName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.VillageName));

                param[1] = new SqlParameter("@Capacity", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.Capacity));

                param[2] = new SqlParameter("@ChapelName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChapelName));

                param[3] = new SqlParameter("@Historyofthechapel", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.Historyofthechapel));

                param[4] = new SqlParameter("@Year", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Year));

                param[5] = new SqlParameter("@Id", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = familyHeadDetails.ID;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateVillageChapels", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetVillageChapelByVillageName(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVillageByVillageName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetVillageChapelByVillageChapels(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVillageByVillageChapels", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable GetVillageChapelByVillageYear(string chruchName, string Name)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Year", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(Name);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVillageByVillageYear", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }
        public static DataTable GetVillageChapelDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVillageByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        #endregion

        #region Village



        public static int InsertVillageDetails(VillageModule familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[11];
                param[0] = new SqlParameter("@CatGroup", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.CatGroup));

                param[1] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[2] = new SqlParameter("@FatherName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.FatherName));

                param[3] = new SqlParameter("@Headoffamilyname", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.Headoffamilyname));

                param[4] = new SqlParameter("@Idno", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Idno));

                param[5] = new SqlParameter("@MotherName", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.MotherName));

                param[6] = new SqlParameter("@NoofFemaleChildren", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(familyHeadDetails.NoofFemaleChildren));


                param[7] = new SqlParameter("@NoofMaleChildren", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(familyHeadDetails.NoofMaleChildren));

                param[8] = new SqlParameter("@OtherMembers", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(familyHeadDetails.OtherMembers));

                param[9] = new SqlParameter("@Sex", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(familyHeadDetails.Sex));

                param[10] = new SqlParameter("@VillageName", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(familyHeadDetails.VillageName));
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertPSPVillageDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdateVillageDetails(VillageModule familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[12];
                param[0] = new SqlParameter("@CatGroup", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString((familyHeadDetails.CatGroup));

                param[1] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[2] = new SqlParameter("@FatherName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.FatherName));

                param[3] = new SqlParameter("@Headoffamilyname", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.Headoffamilyname));

                param[4] = new SqlParameter("@Idno", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Idno));

                param[5] = new SqlParameter("@MotherName", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.MotherName));

                param[6] = new SqlParameter("@NoofFemaleChildren", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(familyHeadDetails.NoofFemaleChildren));


                param[7] = new SqlParameter("@NoofMaleChildren", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(familyHeadDetails.NoofMaleChildren));

                param[8] = new SqlParameter("@OtherMembers", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(familyHeadDetails.OtherMembers));

                param[9] = new SqlParameter("@Sex", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(familyHeadDetails.Sex));

                param[10] = new SqlParameter("@VillageName", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(familyHeadDetails.VillageName));

                param[11] = new SqlParameter("@Id", SqlDbType.Int);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = familyHeadDetails.Id;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdatePSPVillageByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetVillageDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetPSPVillageByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetVillageDetailsByIDNo(string chruchName, string id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@IdNo", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetPSPVillageByIDNO", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetVillageDetailsByName(string chruchName, string Name)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetPSPVillageByName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        #endregion

        #region Vocation
        
        public static int InsertVocationDetails(VocationModel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[1] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));

                param[2] = new SqlParameter("@NameoftheCongregation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.NameoftheCongregation));

                param[3] = new SqlParameter("@NameoftheDiocese", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.NameoftheDiocese));

                param[4] = new SqlParameter("@Novice", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Novice));

                param[5] = new SqlParameter("@PrefixName", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.PrefixName));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertVocationDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdateVocationDetails(VocationModel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[1] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));

                param[2] = new SqlParameter("@NameoftheCongregation", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.NameoftheCongregation));

                param[3] = new SqlParameter("@NameoftheDiocese", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.NameoftheDiocese));

                param[4] = new SqlParameter("@Novice", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.Novice));

                param[5] = new SqlParameter("@PrefixName", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.PrefixName));               

                param[6] = new SqlParameter("@Id", SqlDbType.Int);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = familyHeadDetails.ID;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateVocationByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetVocationDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVocationDetailsById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetVocationDetailsByName(string chruchName, string Name)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVocationByName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetVocationByCongregation(string chruchName, string Name)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Congregation", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVocationByCongregation", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetVocationByDiocese(string chruchName, string Name)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Diocese", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetVocationByDiocese", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        #endregion

        #region Congregation

        public static int InsertCongregationDetails(CongregationModule familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[1] = new SqlParameter("@CommunityName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.CommunityName));

                param[2] = new SqlParameter("@PrefixName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.PrefixName));

                param[3] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));

                param[4] = new SqlParameter("@PhoneNo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.PhoneNo));
               
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertCongregationDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdateCongregationDetails(CongregationModule familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[1] = new SqlParameter("@CommunityName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(familyHeadDetails.CommunityName));

                param[2] = new SqlParameter("@PrefixName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.PrefixName));

                param[3] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));

                param[4] = new SqlParameter("@PhoneNo", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.PhoneNo));

                param[5] = new SqlParameter("@Id", SqlDbType.Int);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = familyHeadDetails.ID;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateCongregationById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetCongregationDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetCongregationById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetCongregationDetailsByName(string chruchName, string Name)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetCongregationByName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable GetCongregationDetailsByCommunity(string chruchName, string Name)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetCongregationByCommunity", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        #endregion


        #region Confirmation

        public static int InsertConfirmationDetails(ConfirmationModel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[15];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[1] = new SqlParameter("@DateofBaptism", SqlDbType.Date);
                param[1].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBaptism == DateTime.MinValue)
                {
                    param[1].Value = Convert.ToString(familyHeadDetails.DateofBaptism);
                }
                else
                {
                    param[1].Value = Convert.ToString(familyHeadDetails.DateofBaptism);
                }

                param[2] = new SqlParameter("@DateofConfirmation", SqlDbType.Date);
                param[2].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofConfirmation == DateTime.MinValue)
                {
                    param[2].Value = Convert.ToString(familyHeadDetails.DateofConfirmation);
                }
                else
                {
                    param[2].Value = Convert.ToString(familyHeadDetails.DateofConfirmation);
                }

                param[3] = new SqlParameter("@FatherName", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.FatherName));

                param[4] = new SqlParameter("@GodFather", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodFather));

                param[5] = new SqlParameter("@GodMother", SqlDbType.NVarChar);
                param[5].Direction = ParameterDirection.Input;
                param[5].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodMother));


                param[6] = new SqlParameter("@MinisterofConfirmation", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(familyHeadDetails.MinisterofConfirmation));


                param[7] = new SqlParameter("@MotherName", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(familyHeadDetails.MotherName));



                param[8] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));



                param[9] = new SqlParameter("@PlaceofBaptism", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(familyHeadDetails.PlaceofBaptism));

                param[10] = new SqlParameter("@PlaceofConfirmation", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(familyHeadDetails.PlaceofConfirmation));


                param[11] = new SqlParameter("@Residence", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(familyHeadDetails.Residence));


                param[12] = new SqlParameter("@Surname", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                param[12].Value = Convert.ToString(ReturnVal(familyHeadDetails.Surname));



                param[13] = new SqlParameter("@No", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(familyHeadDetails.No));

                param[14] = new SqlParameter("@gender", SqlDbType.NVarChar);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString(ReturnVal(familyHeadDetails.gender));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("InsertConfirmationDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int UpdateConfirmationDetails(ConfirmationModel familyHeadDetails, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[16];
                param[0] = new SqlParameter("@ChruchName", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(familyHeadDetails.ChruchName));

                param[1] = new SqlParameter("@DateofBaptism", SqlDbType.Date);
                param[1].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofBaptism == DateTime.MinValue)
                {
                    param[1].Value = Convert.ToString(familyHeadDetails.DateofBaptism);
                }
                else
                {
                    param[1].Value = Convert.ToString(familyHeadDetails.DateofBaptism);
                }

                param[2] = new SqlParameter("@FatherName", SqlDbType.NVarChar);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = Convert.ToString(ReturnVal(familyHeadDetails.FatherName));

                param[3] = new SqlParameter("@GodFather", SqlDbType.NVarChar);
                param[3].Direction = ParameterDirection.Input;
                param[3].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodFather));

                param[4] = new SqlParameter("@GodMother", SqlDbType.NVarChar);
                param[4].Direction = ParameterDirection.Input;
                param[4].Value = Convert.ToString(ReturnVal(familyHeadDetails.GodMother));


                param[5] = new SqlParameter("@DateofConfirmation", SqlDbType.Date);
                param[5].Direction = ParameterDirection.Input;
                if (familyHeadDetails.DateofConfirmation == DateTime.MinValue)
                {
                    param[5].Value = Convert.ToString(familyHeadDetails.DateofConfirmation);
                }
                else
                {
                    param[5].Value = Convert.ToString(familyHeadDetails.DateofConfirmation);
                }


                param[6] = new SqlParameter("@MinisterofConfirmation", SqlDbType.NVarChar);
                param[6].Direction = ParameterDirection.Input;
                param[6].Value = Convert.ToString(ReturnVal(familyHeadDetails.MinisterofConfirmation));


                param[7] = new SqlParameter("@MotherName", SqlDbType.NVarChar);
                param[7].Direction = ParameterDirection.Input;
                param[7].Value = Convert.ToString(ReturnVal(familyHeadDetails.MotherName));



                param[8] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[8].Direction = ParameterDirection.Input;
                param[8].Value = Convert.ToString(ReturnVal(familyHeadDetails.Name));



                param[9] = new SqlParameter("@PlaceofBaptism", SqlDbType.NVarChar);
                param[9].Direction = ParameterDirection.Input;
                param[9].Value = Convert.ToString(ReturnVal(familyHeadDetails.PlaceofBaptism));

                param[10] = new SqlParameter("@PlaceofConfirmation", SqlDbType.NVarChar);
                param[10].Direction = ParameterDirection.Input;
                param[10].Value = Convert.ToString(ReturnVal(familyHeadDetails.PlaceofConfirmation));


                param[11] = new SqlParameter("@Residence", SqlDbType.NVarChar);
                param[11].Direction = ParameterDirection.Input;
                param[11].Value = Convert.ToString(ReturnVal(familyHeadDetails.Residence));


                param[12] = new SqlParameter("@Surname", SqlDbType.NVarChar);
                param[12].Direction = ParameterDirection.Input;
                param[12].Value = Convert.ToString(ReturnVal(familyHeadDetails.Surname));

                param[13] = new SqlParameter("@No", SqlDbType.NVarChar);
                param[13].Direction = ParameterDirection.Input;
                param[13].Value = Convert.ToString(ReturnVal(familyHeadDetails.No));

                param[14] = new SqlParameter("@Id", SqlDbType.Int);
                param[14].Direction = ParameterDirection.Input;
                param[14].Value = Convert.ToString((familyHeadDetails.ID));

             
                param[15] = new SqlParameter("@gender", SqlDbType.NVarChar);
                param[15].Direction = ParameterDirection.Input;
                param[15].Value =  Convert.ToString((familyHeadDetails.gender));

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("UpdateConfirmationDetailsById", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetConfirmationDetailsByName(string chruchName, string Name)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetConfirmationDetailsByName", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetConfirmationDetailsBy(string chruchName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[0];
                //param[0] = new SqlParameter("@Name", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString("%" + Name + "%");
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetConfirmationDetailsBy", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable GetConfirmationDetailsByID(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetConfirmationDetailsByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static DataTable DeleteGetDataTableConfirmation(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("DeleteConfirmationByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }
        #endregion

        #region Settings

        public static int SettingAdd(SettingsModel settingViewModel, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@UserRole", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(settingViewModel.UserRole));

                param[1] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(settingViewModel.Status));

                

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("SettingAdd", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable SettingUserRole( string UserRole)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@UserRole", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString("%" + UserRole + "%");
                ServiceDBO obService = new ServiceDBO(UserRole, 0);
                return obService.Return_DataTable("SettingUserRole", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        public static int Settingupdate(SettingsModel UserInfo, string chruchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@UserRole", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(UserInfo.UserRole));

                

                param[1] = new SqlParameter("@Status", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(UserInfo.Status));

                

                param[2] = new SqlParameter("@ID", SqlDbType.Int);
                param[2].Direction = ParameterDirection.Input;
                param[2].Value = UserInfo.ID;

                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.InsetUpdateDeleteRecord("Settingupdate", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable Settingdelete(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ID", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable(" Settingdelete", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }

        }

        public static DataTable Settingid(string chruchName, int id)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", SqlDbType.Int);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(id);
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("Settingid", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        #endregion

        #region Subscription
        public static DataTable GetLastYearDues(string chruchNo,int HeadFamilyId,string year,string Heading)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@HeadFamilyId", SqlDbType.Int) { Value = HeadFamilyId },
                    new SqlParameter("@year", SqlDbType.VarChar) { Value = HeadFamilyId },
                    new SqlParameter("@Heading", SqlDbType.VarChar) { Value = Heading },
                };
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.Return_DataTable("GetLastYearDuesAmount", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }
        public static DataSet GetBillingWithDetails(int chruchNo, int BillId)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@BillingId", SqlDbType.Int) { Value = BillId },
                    new SqlParameter("@ChurchId", SqlDbType.Int) { Value = chruchNo }

                };
                ServiceDBO obService = new ServiceDBO(chruchNo, 0);
                return obService.Return_DataSet("usp_GetBillingWithDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }
        #endregion

        #region MassBooking
        public static DataTable GetAllMassBooking(string churchName, string name, string MassBookigOffer, string bookingDate, int pageNumber, int pageSize, string PaymentMode)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber },  // No need for conversion
                    new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize },      // No need for conversion
                    new SqlParameter("@MassBookingName", SqlDbType.NVarChar) { Value = (object)name ?? DBNull.Value },
                    new SqlParameter("@MassBookigOffer", SqlDbType.NVarChar) { Value = (object)MassBookigOffer ?? DBNull.Value },
                    new SqlParameter("@BookingDate", SqlDbType.NVarChar) { Value = (object)bookingDate ?? DBNull.Value },
                   // new SqlParameter("@PhoneNo", SqlDbType.NVarChar) { Value = (object)PaymentMode ?? DBNull.Value },

                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetAllMassBooking", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static DataTable GetMassBookingReciept(int MassBookigId, string churchName)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@MassBookigId", SqlDbType.Int) { Value = MassBookigId },
                     new SqlParameter("@ChurchId", SqlDbType.Int) { Value = churchName },


                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetMassBookingReceipt", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int DeleteMassBookng(string churchName, string MassBookingId)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@MassBookingId", SqlDbType.Int) { Value = MassBookingId },  // No need for conversion
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.InsetUpdateDeleteRecord("UpdateMassBookingActiveStatus", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        #endregion

        private static string ReturnVal(string val)
        {
            if (!string.IsNullOrWhiteSpace(val))
            {
                return val;
            }
            else
            {
                return "";
            }

        }

        internal static int InsertParishDetails(AddParishViewModel familyViewModel, object churchName)
        {
            throw new NotImplementedException();
        }

        internal static int SaveDetailsBilling(Models.Chruch.Subscription.DetailBilling detailsBilling, string v)
        {
            throw new NotImplementedException();
        }

        public static int AddUpdateModule(int Id, string ModuleName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Id", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(Id));

                param[1] = new SqlParameter("@ModuleName", SqlDbType.NVarChar);
                param[1].Direction = ParameterDirection.Input;
                param[1].Value = Convert.ToString(ReturnVal(ModuleName));

                ServiceDBO obService = new ServiceDBO("1", 0);
                return obService.InsetUpdateDeleteRecord("AddUpdateModule", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static int AddRole(string RoleName)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                //param[0] = new SqlParameter("@UserRole", SqlDbType.NVarChar);
                //param[0].Direction = ParameterDirection.Input;
                //param[0].Value = Convert.ToString(ReturnVal(settingViewModel.UserRole));

                //param[1] = new SqlParameter("@Status", SqlDbType.NVarChar);
                //param[1].Direction = ParameterDirection.Input;
                //param[1].Value = Convert.ToString(ReturnVal(settingViewModel.Status));



                ServiceDBO obService = new ServiceDBO("1", 0);
                return obService.InsetUpdateDeleteRecord("SettingAdd", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static DataTable getAllUserRoles()
        {
            try
            {
                SqlParameter[] param = new SqlParameter[0];
                ServiceDBO obService = new ServiceDBO("1", 0);
                return obService.Return_DataTable("GetAllUserRoles", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static DataTable getAllModulePermissionByRoleID(int RoleId)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@RoleId", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(RoleId));

                ServiceDBO obService = new ServiceDBO("1", 0);
                return obService.Return_DataTable("getAllModulePermissionByRoleID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }
        public static bool UpdateModulePermissions(List<RoleModulePermission> permissions, int RoleId)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@RoleId", SqlDbType.NVarChar);
                param[0].Direction = ParameterDirection.Input;
                param[0].Value = Convert.ToString(ReturnVal(RoleId));

                ServiceDBO obService = new ServiceDBO("1", 0);
                return obService.UpdateModulePermissions(permissions, RoleId);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return false;
            }
        }
        #region Donation
        public static DataTable GetDonationRecords(string churchName, string DonarName, string DonarContact, string DonarEmail, string DonarAddress, string PaidAmount, string PaymentMode, string Id = null)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[]
                {
                   // new SqlParameter("@ChurchName", SqlDbType.NVarChar) { Value = churchName },
                    new SqlParameter("@Id", SqlDbType.NVarChar) { Value =(object)Id ??DBNull.Value },
                    new SqlParameter("@DonarName", SqlDbType.NVarChar) { Value = (object)DonarName ?? DBNull.Value },
                    new SqlParameter("@DonarContact", SqlDbType.NVarChar) { Value = (object)DonarContact ?? DBNull.Value },
                    new SqlParameter("@DonarEmail", SqlDbType.NVarChar) { Value = (object)DonarEmail ?? DBNull.Value },
                    new SqlParameter("@DonarAddress", SqlDbType.NVarChar) { Value =(object)DonarAddress ??DBNull.Value },
                    new SqlParameter("@PaidAmount", SqlDbType.NVarChar) { Value =(object)PaidAmount ??DBNull.Value },
                    new SqlParameter("@PaymentMode", SqlDbType.NVarChar) { Value =(object)PaymentMode ??DBNull.Value },
                };
                ServiceDBO obService = new ServiceDBO(churchName, 0);
                return obService.Return_DataTable("GetDonarDetails", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // Return empty DataTable in case of error
            }
        }
        public static int InsertOrUpdateDonation(DonationMaster donation, string churchNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[20];

                param[0] = new SqlParameter("@id", SqlDbType.BigInt);
                param[0].Value = Convert.ToInt64(ReturnVal(donation.DonationId));

                param[1] = new SqlParameter("@DonarName", SqlDbType.NVarChar);
                param[1].Value = Convert.ToString(ReturnVal(donation.DonarName));

                param[2] = new SqlParameter("@DonarContact", SqlDbType.NVarChar);
                param[2].Value = Convert.ToString(ReturnVal(donation.DonarContact));

                param[3] = new SqlParameter("@DonarEmail", SqlDbType.NVarChar);
                param[3].Value = Convert.ToString(ReturnVal(donation.DonarEmail));

                param[4] = new SqlParameter("@DonarAddress", SqlDbType.NVarChar);
                param[4].Value = Convert.ToString(ReturnVal(donation.DonarAddress));

                param[5] = new SqlParameter("@DonarCountry", SqlDbType.NVarChar);
                param[5].Value = Convert.ToString(ReturnVal(donation.DonarCountry));

                param[6] = new SqlParameter("@DonarPANCardNo", SqlDbType.NVarChar);
                param[6].Value = Convert.ToString(ReturnVal(donation.DonarPANCardNo));

                param[7] = new SqlParameter("@DonarGSTNo", SqlDbType.NVarChar);
                param[7].Value = Convert.ToString(ReturnVal(donation.DonarGSTNo));

                param[8] = new SqlParameter("@DonationType", SqlDbType.NVarChar);
                param[8].Value = Convert.ToString(ReturnVal(donation.DonationType));

                param[9] = new SqlParameter("@PaymentMode", SqlDbType.NVarChar);
                param[9].Value = Convert.ToString(ReturnVal(donation.PaymentMode));

                param[10] = new SqlParameter("@Description", SqlDbType.NVarChar);
                param[10].Value = Convert.ToString(ReturnVal(donation.Description));

                param[11] = new SqlParameter("@ChequeNo", SqlDbType.NVarChar);
                param[11].Value = Convert.ToString(ReturnVal(donation.ChequeNo));

                param[12] = new SqlParameter("@BankName", SqlDbType.NVarChar);
                param[12].Value = Convert.ToString(ReturnVal(donation.BankName));

                param[13] = new SqlParameter("@IFSCCode", SqlDbType.NVarChar);
                param[13].Value = Convert.ToString(ReturnVal(donation.IFSCCode));

                param[14] = new SqlParameter("@TransactionNo", SqlDbType.NVarChar);
                param[14].Value = Convert.ToString(ReturnVal(donation.TransactionNo));

                param[15] = new SqlParameter("@TransactionDate", SqlDbType.DateTime);
                param[15].Value = Convert.ToDateTime(ReturnVal(donation.TransactionDate));

                param[16] = new SqlParameter("@IsActive", SqlDbType.Bit);
                param[16].Value = Convert.ToBoolean(ReturnVal(donation.IsActive));

                param[17] = new SqlParameter("@CreatedBy", SqlDbType.NVarChar);
                param[17].Value = Convert.ToString(ReturnVal(donation.CreatedBy));

                param[18] = new SqlParameter("@UpdatedBy", SqlDbType.NVarChar);
                param[18].Value = Convert.ToString(ReturnVal(donation.UpdatedBy));

                param[19] = new SqlParameter("@PaidAmount", SqlDbType.Decimal);
                //param[19].Precision = 18;
                //param[19].Scale = 2;
                param[19].Value = Convert.ToDecimal(ReturnVal(donation.PaidAmount));

                ServiceDBO obService = new ServiceDBO(churchNo, 0);
                return obService.InsetUpdateDeleteRecordOutput("usp_InsertOrUpdate_DonationMaster", param);

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        #endregion Donation


        // Get All Calendar Events
        public static DataTable GetCalendarEvents(string chruchName)
        {
            if (string.IsNullOrEmpty(chruchName))
                throw new ArgumentNullException(nameof(chruchName), "Church name cannot be null");

            try
            {
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                if (obService == null)
                    throw new Exception("ServiceDBO is null");

                return obService.Return_DataTable("GetCalendarEvents", null);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }


        // Get Calendar Event By ID
        public static DataTable GetCalendarEventByID(int id, string chruchName)
        {
            try
            {
                SqlParameter[] param = { new SqlParameter("@ID", SqlDbType.Int) { Value = id } };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.Return_DataTable("GetCalendarEventByID", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable();
            }
        }

        // Insert Calendar Event
        public static int InsertCalendarEvent(CalendarEvent calendar, string chruchName)
        {
            try
            {
                SqlParameter[] param = {
            new SqlParameter("@CalendarName", SqlDbType.NVarChar, 250) { Value = calendar.CalendarName },
            new SqlParameter("@CalendarDate", SqlDbType.Date) { Value = calendar.CalendarDate },
            new SqlParameter("@CalendarType", SqlDbType.NVarChar, 100) { Value = (object)calendar.CalendarType ?? DBNull.Value }
        };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.InsetUpdateDeleteRecord("InsertCalendarEvent", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        // Update Calendar Event
        public static int UpdateCalendarEvent(CalendarEvent calendar, string chruchName)
        {
            try
            {
                SqlParameter[] param = {
            new SqlParameter("@ID", SqlDbType.Int) { Value = calendar.ID },
            new SqlParameter("@CalendarName", SqlDbType.NVarChar, 250) { Value = calendar.CalendarName },
            new SqlParameter("@CalendarDate", SqlDbType.Date) { Value = calendar.CalendarDate },
            new SqlParameter("@CalendarType", SqlDbType.NVarChar, 100) { Value = (object)calendar.CalendarType ?? DBNull.Value }
        };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.InsetUpdateDeleteRecord("UpdateCalendarEvent", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        // Delete Calendar Event
        public static int DeleteCalendarEvent(int id, string chruchName)
        {
            try
            {
                SqlParameter[] param = { new SqlParameter("@ID", SqlDbType.Int) { Value = id } };
                ServiceDBO obService = new ServiceDBO(chruchName, 0);
                return obService.InsetUpdateDeleteRecord("DeleteCalendarEvent", param);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static DataTable GetAllHistory(string churchName)
        {
            ServiceDBO obService = new ServiceDBO(churchName, 0);
            return obService.Return_DataTable("GetAllHistory", null);
        }

        public static DataTable GetHistoryByID(int id, string churchName)
        {
            SqlParameter[] param = { new SqlParameter("@ID", SqlDbType.Int) { Value = id } };
            ServiceDBO obService = new ServiceDBO(churchName, 0);
            return obService.Return_DataTable("GetHistoryByID", param);
        }

        public static int InsertHistory(HistoryModel h, string churchName)
        {
            SqlParameter[] param = {
            new SqlParameter("@Topic", SqlDbType.NVarChar, 250){ Value = h.Topic },
            new SqlParameter("@History", SqlDbType.NVarChar){ Value = h.History },
            new SqlParameter("@Image", SqlDbType.NVarChar, 500){ Value = (object)h.Image ?? DBNull.Value },
            new SqlParameter("@Document", SqlDbType.NVarChar, 500){ Value = (object)h.Document ?? DBNull.Value }
        };
            ServiceDBO obService = new ServiceDBO(churchName, 0);
            return obService.InsetUpdateDeleteRecord("InsertHistory", param);
        }

        public static int UpdateHistory(HistoryModel h, string churchName)
        {
            SqlParameter[] param = {
            new SqlParameter("@ID", SqlDbType.Int){ Value = h.ID },
            new SqlParameter("@Topic", SqlDbType.NVarChar, 250){ Value = h.Topic },
            new SqlParameter("@History", SqlDbType.NVarChar){ Value = h.History },
            new SqlParameter("@Image", SqlDbType.NVarChar, 500){ Value = (object)h.Image ?? DBNull.Value },
            new SqlParameter("@Document", SqlDbType.NVarChar, 500){ Value = (object)h.Document ?? DBNull.Value }
        };
            ServiceDBO obService = new ServiceDBO(churchName, 0);
            return obService.InsetUpdateDeleteRecord("UpdateHistory", param);
        }

        public static int DeleteHistory(int id, string churchName)
        {
            SqlParameter[] param = { new SqlParameter("@ID", SqlDbType.Int) { Value = id } };
            ServiceDBO obService = new ServiceDBO(churchName, 0);
            return obService.InsetUpdateDeleteRecord("DeleteHistory", param);
        }

    }
}