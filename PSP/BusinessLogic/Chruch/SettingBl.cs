using PSP.DataBaseLogic;
using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using System;

using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


namespace PSP.BusinessLogic.Chruch
{
    public class SettingBl
    {
        public static int UpdateSettingModelDetails(SettingsModel UserInfo)
        {
            string chruchName = "1";


            int result = ChruchServiceDBO.Settingupdate(UserInfo, chruchName);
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

        internal static int AddSettingModelDetails(SettingsModel settingViewModel)
        {
            string chruchName = "1";

            int result = ChruchServiceDBO.SettingAdd(settingViewModel, chruchName);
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

        public static SettingsModel GetSettingModelByID(string chruchName, int id)
        {
            try
            {

                SettingsModel holyDetails = new SettingsModel();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.Settingid(chruchName, id);

                if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDTHOF.Rows)
                    {

                        holyDetails = MappingDBTOModelViewSettingDetailsByID(drow);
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

        public static SettingsModel MappingDBTOModelViewSettingDetailsByID(DataRow row)
        {
            SettingsModel holyViewDetails = new SettingsModel();
          
            holyViewDetails.ID = Convert.ToInt32(row["ID"]);
            holyViewDetails.UserRole = Convert.ToString(row["UserRole"]);
           
            holyViewDetails.Status = Convert.ToString(row["Status"]);
            return holyViewDetails;

        }

       
        public static List<ViewSettingModel> GetSettingByUserRole( string UserRole)
        {
            
            try
            {

                List<ViewSettingModel> baptismList = new List<ViewSettingModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.SettingUserRole(UserRole);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewSettingDetailsByUserRole(drow));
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

        public static ViewSettingModel MappingDBTOModelViewSettingDetailsByUserRole(DataRow row)
        {
            ViewSettingModel holyViewDetails = new ViewSettingModel();

            holyViewDetails.ID = Convert.ToInt32(row["ID"]);
            holyViewDetails.UserRole = Convert.ToString(row["UserRole"]);

            holyViewDetails.Status = Convert.ToString(row["Status"]);
            return holyViewDetails;

        }

        public static List<ViewSettingModel> DeleteSettingById(string chruchName, int id)
        {
            try
            {

                List<ViewSettingModel> baptismList = new List<ViewSettingModel>();
                DataTable resultDT = new DataTable();

              //  resultDT = ChruchServiceDBO.DeleteGetDataTableMarriage(chruchName, id);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewSettingDetailsByUserRole(drow));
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

        public static int AddRole(string RoleName)
        {
            int result = ChruchServiceDBO.AddRole(RoleName);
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

        public static int AddUpdateModule(int Id, string ModuleName)
        {
            try
            {
                return ChruchServiceDBO.AddUpdateModule(Id, ModuleName);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static List<ViewSettingModel> getAllUserRoles()
        {
            try
            {
                List<ViewSettingModel> baptismList = new List<ViewSettingModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.getAllUserRoles();

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {
                    foreach (DataRow drow in resultDT.Rows)
                    {
                        baptismList.Add(MappingDBTOModelViewSettingDetailsByUserRole(drow));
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

        public static List<RoleModulePermission> getAllModulePermissionByRoleID(int RoleId)
        {
            try
            {
                List<RoleModulePermission> modulePermissions = new List<RoleModulePermission>();
                DataTable dtModulePermissions = new DataTable();

                dtModulePermissions = ChruchServiceDBO.getAllModulePermissionByRoleID(RoleId);

                if (dtModulePermissions != null && dtModulePermissions.Rows != null && dtModulePermissions.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtModulePermissions.Rows)
                    {
                        modulePermissions.Add(MappingDBToModelRoleModulePermission(drow));
                    }
                }
                return modulePermissions;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }

        public static RoleModulePermission MappingDBToModelRoleModulePermission(DataRow row)
        {
            RoleModulePermission modulePermissions = new RoleModulePermission();

            modulePermissions.Id = Convert.ToInt32(row["Id"]);
            modulePermissions.RoleId = Convert.ToInt32(row["RoleId"]);
            modulePermissions.RoleName = Convert.ToString(row["RoleName"]);
            modulePermissions.ModuleId = Convert.ToInt32(row["ModuleId"]);
            modulePermissions.ModuleName = Convert.ToString(row["ModuleName"]);
            modulePermissions.View = Convert.ToBoolean(row["View"]);
            modulePermissions.Add = Convert.ToBoolean(row["Add"]);
            modulePermissions.Edit = Convert.ToBoolean(row["Edit"]);
            modulePermissions.Delete = Convert.ToBoolean(row["Delete"]);
            return modulePermissions;
        }

        public static bool UpdateModulePermissions(List<RoleModulePermission> permissions, int RoleId)
        {
            try
            {
                return ChruchServiceDBO.UpdateModulePermissions(permissions, RoleId);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return false;
            }
        }
    }
}
