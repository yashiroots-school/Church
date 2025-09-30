using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Parish;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class ParishBL
    {
        /*public static int AddParishModelDetails(AddParishViewModel parishViewModel)
        {
            string chruchName = "1";




            int result = ChruchServiceDBO.InsertParishDetails(parishViewModel,chruchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }

           
        }*/

        internal static int AddParishModelDetails(AddParishViewModel parishViewModel)
        {

            string chruchName = "1";




            int result = ChruchServiceDBO.InsertParishDetails(parishViewModel, chruchName);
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

        internal static int UpdateParishModelDetails(AddParishViewModel parishViewModel)
        {

            string chruchName = "1";


            int result = ChruchServiceDBO.UpdateParishDetails(parishViewModel, chruchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }

            
        }
        public static List<ViewParish> GetParishDetailsByEmailId( string EmailId)
        {
            try
            {

                List<ViewParish> baptismList = new List<ViewParish>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetParishDetailsByEmailId(EmailId);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewParishDetails(drow));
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
        public static List<ViewParish> GetParishDetailsByContact( string Contact)
        {
            try
            {

                List<ViewParish> baptismList = new List<ViewParish>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetParishDetailsByContact( Contact);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewParishDetails(drow));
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

        public static ViewParish MappingDBTOModelViewParishDetails(DataRow row)
        {

            ViewParish familyViewDetails = new ViewParish();
            familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.ChurchName = Convert.ToString(row["ChurchName"]);
            familyViewDetails.Address = Convert.ToString(row["Address"]);
            familyViewDetails.Contact = Convert.ToString(row["Contact"]);
            familyViewDetails.EmailId = Convert.ToString(row["EmailId"]);
            familyViewDetails.Logo = Convert.ToString(row["Logo"]);
            familyViewDetails.CopyRight = Convert.ToString(row["CopyRight"]);
            familyViewDetails.Status = Convert.ToString(row["Status"]);
            return familyViewDetails;

        }

       
        public static List<ViewParish> DeleteParishById( int Id)
        {
            try
            {

                List<ViewParish> baptismList = new List<ViewParish>();
                DataTable resultDT = new DataTable();


                resultDT = ChruchServiceDBO.DeleteParishDetailsById( Id);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewParishDetails(drow));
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

        public static AddParishViewModel GetParishModelByID( int Id)
        {
            try
            {

               AddParishViewModel holyDetails = new AddParishViewModel();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetParishDetailsById( Id);

                if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDTHOF.Rows)
                    {

                        holyDetails = MappingDBTOModelViewParishDetailsByID(drow);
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

        public static AddParishViewModel MappingDBTOModelViewParishDetailsByID(DataRow row)
        {
            AddParishViewModel holyViewDetails = new AddParishViewModel();
            holyViewDetails.ID = Convert.ToInt16(row["ID"]);
            holyViewDetails.ChurchName = Convert.ToString(row["ChurchName"]);
            holyViewDetails.Address = Convert.ToString(row["Address"]);
            holyViewDetails.Contact = Convert.ToString(row["Contact"]);
            holyViewDetails.EmailId = Convert.ToString(row["EmailId"]);
            holyViewDetails.Logo = Convert.ToString(row["Logo"]);
            holyViewDetails.CopyRight = Convert.ToString(row["CopyRight"]);
            holyViewDetails.Status = Convert.ToString(row["Status"]);
            return holyViewDetails;

        }
    }
}


