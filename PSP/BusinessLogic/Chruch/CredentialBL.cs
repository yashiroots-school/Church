

using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class CredentialBL
    {

        internal static int AddCredentialDetails(LoginCredential credentialViewModel)
        {

            string chruchName = "1";




            int result = ChruchServiceDBO.InsertCredentialDetails(credentialViewModel, chruchName);
            if (result > 0)
            {
                return result;
            }
            else
            {
                return 0;
            }

            throw new NotImplementedException();
        }

        internal static int AddPermissionDetails(RolePermissionModel PermissionViewModel)
        {


            string chruchName = "1";




            int result = ChruchServiceDBO.InsertPermissionDetails(PermissionViewModel, chruchName);
            if (result > 0)
            {
                return result;
            }
            else
            {
                return 0;
            }

            throw new NotImplementedException();
        }


        internal static int UpdateCredentialDetails(LoginCredential credentialViewModel)
        {
            

            string chruchName = "1";



             int result = ChruchServiceDBO.UpdateCredentialDetails(credentialViewModel,chruchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }
            throw new NotImplementedException();

        }

    

        public static int UpdatePermissionDetails(RolePermissionModel familyModelView)
        {


            try
            {
                string Role = "";

                switch (familyModelView.Role)
                {
                    case "Role":
                        Role = "1";
                        break;
                    case "Role2":
                        Role = "2";
                        break;
                    case "Role3":
                        Role = "3";
                        break;
                    case "Role4":
                        Role = "4";
                        break;
                    default:
                        Role = "5";
                        break;

                }
                int result = ChruchServiceDBO.UpdatePermissionDetails(familyModelView, Role);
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


        public static List<ViewCredentail> GetCredentailDetailsByMemberName(string NameOfTheMember)
        {
            try
            {

                List<ViewCredentail> baptismList = new List<ViewCredentail>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetCredentialDetailsByMember(NameOfTheMember);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewCredentailDetails(drow));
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
        public static List<ViewCredentail> GetCredentailDetailsByStatus(string Status)
        {
            try
            {

                List<ViewCredentail> baptismList = new List<ViewCredentail>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetCredentialDetailsByStatus(Status);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewCredentailDetails(drow));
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

        public static ViewCredentail MappingDBTOModelViewCredentailDetails(DataRow row)
        {

            ViewCredentail familyViewDetails = new ViewCredentail();
            familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.UserName= Convert.ToString(row["UserName"]);
            familyViewDetails. Password= Convert.ToString(row["Password"]);
            familyViewDetails.NameOfTheMember = Convert.ToString(row["NameOfTheMember"]);
            familyViewDetails.Role= Convert.ToString(row["Role"]);
            familyViewDetails.Status = Convert.ToString(row["Status"]);
             return familyViewDetails;

        }

        public static LoginCredential GetCredentailByID(int ID)
        {
            try
            {

                LoginCredential holyDetails = new LoginCredential();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetCredentialDetailsById(ID);

                if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDTHOF.Rows)
                    {

                        holyDetails = MappingDBTOModelViewCredentailDetailsByID(drow);
                    }

                }

                return holyDetails;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }

        }
        public static List<LoginCredential> GetCredentialDetails(int ID, string UserName, string Password, string NameOfTheMember, string Role, int PageNo, int Size)
        {
            List<LoginCredential> loginCredentials = new List<LoginCredential>();
            try
            {
                
                LoginCredential holyDetails = new LoginCredential();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetCredentialDetailsd(ID, UserName, Password, NameOfTheMember, Role, PageNo, Size);

                if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDTHOF.Rows)
                    {

                        holyDetails = MappingDBTOModelViewCredentailDetailsByID(drow);
                        loginCredentials.Add(holyDetails);
                    }

                }

                return loginCredentials;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return loginCredentials;
            }

        }

        public static LoginCredential MappingDBTOModelViewCredentailDetailsByID(DataRow row)
        {
            LoginCredential holyViewDetails = new LoginCredential();
            holyViewDetails.ID = Convert.ToInt16(row["ID"]);
            holyViewDetails.UserName = Convert.ToString(row["UserName"]);
            holyViewDetails.Password = Convert.ToString(row["Password"]);
            holyViewDetails.NameOfTheMember = Convert.ToString(row["NameOfTheMember"]);
            holyViewDetails.Role = Convert.ToString(row["Role"]);
            holyViewDetails.Status = Convert.ToString(row["Status"]);
            return holyViewDetails;

        }
        public static List<Roles> GetAllRoles()
        {
            DataTable resultDTHOF = new DataTable();
            List<Roles> roles = new List<Roles>();
            string chruchName = "1";
            resultDTHOF = ChruchServiceDBO.Roles(chruchName);
            if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
            {

                foreach (DataRow drow in resultDTHOF.Rows)
                {
                    Roles role = new Roles();
                    role.RoleID = Convert.ToInt32(drow["RoleID"]); // Example column
                    role.RolesName = drow["RolesName"].ToString(); // Example column
                    roles.Add(role);
                }

            }
            return roles;

        }

    }
}