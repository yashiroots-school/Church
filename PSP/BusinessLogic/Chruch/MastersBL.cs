using PSP.Controllers;
using PSP.DataBaseLogic;
using PSP.DataBaseLogic.Chruch;
using PSP.Models;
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
    public class MastersBL
    {
        public static List<Masters> GetMasteDropDown(string churchName, string Type)
        {

            List<Masters> list = new List<Masters>();  
            try
            {
                DataTable resultDt = ChruchServiceDBO.GetMastersDropDown(churchName, Type);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        list.Add(MappingDBTOModelGetMasters(row));
                    }
                }
                return list;
            }

            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<Masters>();
            }
        }
        public static Masters MappingDBTOModelGetMasters(DataRow row)
        {

            Masters masters = new Masters
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Name = row["Name"] != DBNull.Value ? Convert.ToString(row["Name"]) : null,
                Type = row["Type"] != DBNull.Value ? Convert.ToString(row["Type"]) :null,
                IsActive = row["IsActive"] != DBNull.Value ? Convert.ToBoolean(row["IsActive"]) : true,
            };

            return masters;
        }
    }
}