using PSP.Controllers;
using PSP.DataBaseLogic;
using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Baptism;
using PSP.Models.Chruch.Family;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Web;


namespace PSP.BusinessLogic.Chruch
{
    public class FamilyBL
    {

        public static int AddHOFDetails(AddFamilyHeadViewModel familyViewModel)
        {
            try
            {

                string chruchName = "";

                switch (familyViewModel.ChruchName)
                {
                    case "St.JOHN THE EVANLIST CHURCH":
                        chruchName = "1";
                        break;
                    case "Chruch2":
                        chruchName = "2";
                        break;
                    case "Chruch3":
                        chruchName = "3";
                        break;
                    case "Chruch4":
                        chruchName = "4";
                        break;
                    default:
                        chruchName = "5";
                        break;

                }
                int result = ChruchServiceDBO.InsertHeadOfFamilyDetails(familyViewModel, chruchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;

            }
        }

        public static int AddFamilyDetails(AddFamilyViewModel familyModelView)
        {


            try
            {
                string chruchName = "";

                switch (familyModelView.ChruchName)
                {
                    case "St.JOHN THE EVANLIST CHURCH":
                        chruchName = "1";
                        break;
                    case "Chruch2":
                        chruchName = "2";
                        break;
                    case "Chruch3":
                        chruchName = "3";
                        break;
                    case "Chruch4":
                        chruchName = "4";
                        break;
                    default:
                        chruchName = "5";
                        break;

                }
                int result = ChruchServiceDBO.InsertFamilyDetails(familyModelView, chruchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }

            }


            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;

            }

        }

        public static int AddNewHeadFamily(HeadFamilyModel model)
        {
            try
            {
                

                int result = ChruchServiceDBO.InsertHeadFamilyDetails(model, "1");

                return result ;
            }
            catch (SqlException sqlEx)
            {
                // Check for duplicate entry error
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601) // Error numbers for unique constraint violations
                {
                    throw new DuplicateRegistrationException("A record with the same RegistrationNumber already exists. Please use a unique RegistrationNumber.");
                }

                // Log and rethrow any other SQL exception
                ErrorLogException.LogError(sqlEx);
                throw;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                throw; // Rethrow the exception to be handled by the controller
            }
        }

        

public class DuplicateRegistrationException : Exception
    {
        public DuplicateRegistrationException() : base() { }

        public DuplicateRegistrationException(string message) : base(message) { }

        public DuplicateRegistrationException(string message, Exception innerException)
            : base(message, innerException) { }
    }



    public static int UpdateHOFDetails(HeadFamilyModel familyViewModel)
        {
            try
            {

                string chruchName = "1";
                familyViewModel.ChurchName = chruchName;

                //switch (familyViewModel.ChurchName)
                //{
                //    case "St.JOHN THE EVANLIST CHURCH":
                //        chruchName = "1";
                //        break;
                //    case "Chruch2":
                //        chruchName = "2";
                //        break;
                //    case "Chruch3":
                //        chruchName = "3";
                //        break;
                //    case "Chruch4":
                //        chruchName = "4";
                //        break;
                //    default:
                //        chruchName = "5";
                //        break;

                //}
                int result = ChruchServiceDBO.UpdateHeadOfFamilyDetails(familyViewModel, chruchName);
                if (result != 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;

            }
        }

        public static int UpdateFamilyDetails(AddFamilyViewModel familyModelView)
        {


            try
            {
                string chruchName = "";

                switch (familyModelView.ChruchName)
                {
                    case "St.JOHN THE EVANLIST CHURCH":
                        chruchName = "1";
                        break;
                    case "Chruch2":
                        chruchName = "2";
                        break;
                    case "Chruch3":
                        chruchName = "3";
                        break;
                    case "Chruch4":
                        chruchName = "4";
                        break;
                    default:
                        chruchName = "5";
                        break;

                }
                int result = ChruchServiceDBO.UpdateFamilyDetails(familyModelView, chruchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }

            }


            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;

            }

        }

        public static List<ViewFamilyDetailsModel> GetFamilyDetailsListByEthnicity(string chruchName, string ethnicity)
        {
            try
            {

                List<ViewFamilyDetailsModel> baptismList = new List<ViewFamilyDetailsModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetFamilyDetailsByEthnicity(chruchName, ethnicity);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewFamilyDetails(drow));
                    }

                }

                return baptismList;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }

        }


        public static List<ViewFamilyDetailsModel> GetFamilyDetailsListByName(string chruchName, string name)
        {
            try
            {

                List<ViewFamilyDetailsModel> baptismList = new List<ViewFamilyDetailsModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetFamilyDetailsByName(chruchName, name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewFamilyDetails(drow));
                    }

                }

                return baptismList;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }

        }


        public static ViewFamilyDetailsModel MappingDBTOModelViewFamilyDetails(DataRow row)
        {

            ViewFamilyDetailsModel familyViewDetails = new ViewFamilyDetailsModel();
           // familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.HeadName = Convert.ToString(row["Name"]);
            familyViewDetails.PhoneNumber = Convert.ToString(row["PersonalPhoneNo"]);
            familyViewDetails.Ethnicity = Convert.ToString(row["Ethnicity"]);
            return familyViewDetails;

        }


        //public static FamilyDetails GetFamilyByID(string chruchName, int id)
        //{
        //    try
        //    {

        //        FamilyDetails baptismList = new FamilyDetails();
        //        DataTable resultDTHOF = new DataTable();
        //        DataTable resultDTFamily = new DataTable();
        //        resultDTHOF = ChruchServiceDBO.GetHOFDetailsByID(chruchName, id);
        //        resultDTFamily = ChruchServiceDBO.GetFamilyDetailsByID(chruchName, id);

        //        if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
        //        {

        //            foreach (DataRow drow in resultDTHOF.Rows)
        //            {

        //                baptismList.HOF = MappingDBTOModelViewHODDetailsByID(drow);
        //            }

        //        }

        //        List<AddFamilyViewModel> oFList = new List<AddFamilyViewModel>();

        //        if (resultDTFamily != null && resultDTFamily.Rows != null && resultDTFamily.Rows.Count > 0)
        //        {
        //            foreach (DataRow drow in resultDTFamily.Rows)
        //            {

        //                oFList.Add(MappingDBTOModelViewFamilyDetailsByID(drow));
        //            }


        //        }
        //        baptismList.FD = oFList;
        //        return baptismList;

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return null;
        //    }

        //}

        public static HeadFamilyModel GetFamilyDetails(string chruchName, string RegistrationNumber)
        {
            try
            {
                
                ServiceDBO obService = new ServiceDBO(chruchName, 0); 

                // Define the SQL parameter
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNumber", RegistrationNumber)
                };

                // Execute the stored procedure and retrieve data
                DataSet dataSet = obService.Return_DataSet("GetFamilyDetailsByRegNumber", param);

                if (dataSet != null && dataSet.Tables.Count >= 2)
                {
                    // Load head family details
                    DataTable headFamilyTable = dataSet.Tables[0];
                    HeadFamilyModel headFamily = null;

                    if (headFamilyTable.Rows.Count > 0)
                    {
                        headFamily = MappingDBTOModelHeadFamilyDetails(headFamilyTable.Rows[0]);
                    }

                    // Load family members
                    DataTable familyMembersTable = dataSet.Tables[1];
                    if (headFamily != null)
                    {
                        headFamily.FamilyMembers = MappingDBToFamilyMembers(familyMembersTable);
                    }

                    return headFamily;
                }
                else
                {
                    // No data returned
                    return null;
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                ErrorLogException.LogError(ex);
                return null;
            }
        }



        public static HeadFamilyModel GetHeadFamilyDetails(string registrationNumber, string id)
            {
                try
                {
                    ServiceDBO obService = new ServiceDBO("id", 0);
                    SqlParameter[] param = new SqlParameter[]
                    {
                new SqlParameter("@RegistrationNumber", registrationNumber)
                    };

                    DataTable headFamilyTable = obService.Return_DataTable("GetHeadFamilyDetails", param);

                    if (headFamilyTable != null && headFamilyTable.Rows.Count > 0)
                    {
                        return MappingDBTOModelHeadFamilyDetails(headFamilyTable.Rows[0]);
                    }

                    return null;
                }
                catch (Exception ex)
                {
                    ErrorLogException.LogError(ex);
                    return null;
                }
            }

            public static List<FamilyMember> GetFamilyMembers(string registrationNumber, string id)
            {
                try
                {
                    ServiceDBO obService = new ServiceDBO("id", 0);
                    SqlParameter[] param = new SqlParameter[]
                    {
                new SqlParameter("@RegistrationNumber", registrationNumber)
                    };

                    DataTable familyMembersTable = obService.Return_DataTable("GetFamilyMembers", param);

                    if (familyMembersTable != null)
                    {
                        return MappingDBToFamilyMembers(familyMembersTable);
                    }

                    return new List<FamilyMember>();
                }
                catch (Exception ex)
                {
                    ErrorLogException.LogError(ex);
                    return new List<FamilyMember>();
                }
            }


        public static HeadFamilyModel MappingDBTOModelHeadFamilyDetails(DataRow row)
        {
            return new HeadFamilyModel
            {
                ChurchName = Convert.ToString(row["ChurchName"]),
                RegistrationNumber = Convert.ToString(row["RegistrationNumber"]),
                //DateOfLeaving= Convert.ToDateTime(row["DateOfLeaving"]),
                DateOfLeaving = row["DateOfLeaving"] == DBNull.Value ? (DateTime?)null : (DateTime)row["DateOfLeaving"],
                HeadName = Convert.ToString(row["HeadName"]),
                PhoneNumber = Convert.ToString(row["PhoneNumber"]),
                PersonalEmail = Convert.ToString(row["PersonalEmail"]),
                DateOfRegistration = Convert.ToDateTime(row["DateOfRegistration"]),
                HeadNativeParish = Convert.ToString(row["HeadNativeParish"]),
                PreviousParish = Convert.ToString(row["PreviousParish"]),
                Ethnicity = Convert.ToString(row["Ethnicity"]),
                Residence = Convert.ToString(row["Residence"]),
                LanguageCommunity = Convert.ToString(row["LanguageCommunity"]),
                Zone = Convert.ToString(row["Zone"]),
                ZoneCode = Convert.ToString(row["ZoneCode"]),
                ZonePatron = Convert.ToString(row["ZonePatron"]),
                DoorNo = Convert.ToString(row["DoorNo"]),
                Street = Convert.ToString(row["Street"]),
                State = Convert.ToString(row["State"]),
                PinCode = Convert.ToString(row["PinCode"]),
                ZoneBcc = Convert.ToString(row["ZoneBcc"]),
                PermanentDoorNo = Convert.ToString(row["PermanentDoorNo"]),
                PermanentStreet = Convert.ToString(row["PermanentStreet"]),
                PermanentState = Convert.ToString(row["PermanentState"]),
                PermanentPin = Convert.ToString(row["PermanentPin"]),
                PermanentZoneBcc = Convert.ToString(row["PermanentZoneBcc"]),
                Notes = Convert.ToString(row["Notes"]),
                ZoneId = row["ZoneId"] != DBNull.Value ? Convert.ToInt32(row["ZoneId"]) : 0,
            };
        }

        public static List<FamilyMember> MappingDBToFamilyMembers(DataTable table)
        {
            List<FamilyMember> familyMembers = new List<FamilyMember>();
            foreach (DataRow row in table.Rows)
            {
                familyMembers.Add(new FamilyMember
                {
                    Name = Convert.ToString(row["Name"]),
                    Gender = Convert.ToString(row["Gender"]),
                    Relationship = Convert.ToString(row["Relationship"]),
                    IsFamilyHead = Convert.ToBoolean(row["IsFamilyHead"])
                });
            }
            return familyMembers;
        }





        public static AddFamilyViewModel MappingDBTOModelViewFamilyDetailsByID(DataRow row)
        {

            AddFamilyViewModel hofViewDetails = new AddFamilyViewModel();
            hofViewDetails.CertificatesNo = Convert.ToString(row["HOFID"]);
            hofViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            hofViewDetails.Name = Convert.ToString(row["Name"]);
            var date = Convert.ToDateTime(row["DateofBirth"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                hofViewDetails.DateofBirthStr = date;
            }

            hofViewDetails.Country = Convert.ToString(row["Country"]);
            hofViewDetails.Place = Convert.ToString(row["Place"]);

            date = Convert.ToDateTime(row["DateofBaptism"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                hofViewDetails.DateofBaptismStr = date;
            }

            hofViewDetails.PBChruchName = Convert.ToString(row["PBChruchName"]);
            hofViewDetails.PBChruchPlace = Convert.ToString(row["PBChruchPlace"]);
            hofViewDetails.Sex = Convert.ToString(row["Sex"]);
            hofViewDetails.GodFather = Convert.ToString(row["GodFather"]);
            hofViewDetails.GodMother = Convert.ToString(row["GodMother"]);

            date = Convert.ToDateTime(row["DateofConfirmation"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                hofViewDetails.DateofConfirmationStr = date;
            }

            hofViewDetails.PCChruchName = Convert.ToString(row["PCChruchName"]);
            hofViewDetails.PCChruchPlace = Convert.ToString(row["PCChruchPlace"]);
            hofViewDetails.PCChruchPristName = Convert.ToString(row["PCChruchPristName"]);

            date = Convert.ToDateTime(row["Dateoffirstcommunion"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                hofViewDetails.DateoffirstcommunionStr = date;
            }

            hofViewDetails.PCOChruchName = Convert.ToString(row["PCOChruchName"]);
            hofViewDetails.PCOChruchPlace = Convert.ToString(row["PCOChruchPlace"]);
            hofViewDetails.Nameoftheschools = Convert.ToString(row["Nameoftheschools"]);
            hofViewDetails.Placeoftheschools = Convert.ToString(row["Placeoftheschools"]);
            hofViewDetails.Qualification = Convert.ToString(row["Qualification"]);
            hofViewDetails.Occupation = Convert.ToString(row["Occupation"]);

            date = Convert.ToDateTime(row["DateofMarriage"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                hofViewDetails.DateofBirthStr = date;
            }

            hofViewDetails.PMChruchName = Convert.ToString(row["PMChruchName"]);
            hofViewDetails.PMChruchPlace = Convert.ToString(row["PMChruchPlace"]);
            hofViewDetails.MassPreferance = Convert.ToString(row["MassPreferance"]);
            hofViewDetails.ChurchActivities = Convert.ToString(row["ChurchActivities"]);

            date = Convert.ToDateTime(row["DateofAnointment"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                hofViewDetails.DateofAnointmentStr = date;
            }
            hofViewDetails.PlaceofAnointment = Convert.ToString(row["PlaceofAnointment"]);

            date = Convert.ToDateTime(row["DateofDeath"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                hofViewDetails.DateofDeathStr = date;
            }
            hofViewDetails.Cemetary = Convert.ToString(row["Cemetary"]);
            hofViewDetails.OtherDetails = Convert.ToString(row["OtherDetails"]);
            hofViewDetails.FamilyMemberType = Convert.ToString(row["FamilyMember"]);
            return hofViewDetails;

        }


            public static List<ViewFamilyDetailsModel> GetAllRecordsDeatils(string churchName, string nameOfTheFamilyHead, string registrationNumber, string phoneNo, int pageNumber, int pageSize,string ZoneCode,string ZoneName)
            {
                try
                {
                    // Initialize the list to hold the mapped records
                    List<ViewFamilyDetailsModel> certificatesList = new List<ViewFamilyDetailsModel>();

                    // Fetch data from the database
                    DataTable resultDt = ChruchServiceDBO.GetFamilyAllDeatils(churchName, nameOfTheFamilyHead, registrationNumber, phoneNo, pageNumber, pageSize,ZoneCode,ZoneName);

                    // Check if the DataTable is not null and contains rows
                    if (resultDt != null && resultDt.Rows.Count > 0)
                    {
                        // Iterate over each row and map it to the model
                        foreach (DataRow row in resultDt.Rows)
                        {
                            certificatesList.Add(MappingDBTOModelGetFamilyAllDeatils(row));
                        }
                    }

                    return certificatesList;
                }
                catch (Exception ex)
                {
                    // Log any exceptions and return an empty list
                    ErrorLogException.LogError(ex);
                    return new List<ViewFamilyDetailsModel>();
                }
            }




        public static ViewFamilyDetailsModel MappingDBTOModelGetFamilyAllDeatils(DataRow row)
        {
           
            ViewFamilyDetailsModel familyDetails = new ViewFamilyDetailsModel
            {
                HeadFamilyId = row["HeadFamilyId"] != DBNull.Value ? Convert.ToInt32(row["HeadFamilyId"]) : 0,
                RegistrationNumber = row["RegistrationNumber"] != DBNull.Value ? Convert.ToString(row["RegistrationNumber"]) : null,
                HeadName = row["HeadName"] != DBNull.Value ? Convert.ToString(row["HeadName"]) : null,
                Ethnicity = row["Ethnicity"] != DBNull.Value ? Convert.ToString(row["Ethnicity"]) : null,
                PhoneNumber = row["PhoneNumber"] != DBNull.Value ? Convert.ToString(row["PhoneNumber"]) : null,
                Zone= row["Zone"] != DBNull.Value ? Convert.ToString(row["Zone"]) : null,
                ZoneCode = row["ZoneCode"] != DBNull.Value ? Convert.ToString(row["ZoneCode"]) : null,

            };

            return familyDetails;
        }




    }
}