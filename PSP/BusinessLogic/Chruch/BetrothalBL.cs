using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Betrothal;
using System;
using System.Collections.Generic;
using System.Data;

using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class BetrothalBL
    {

        internal static int AddBetrothalDetails(AddBetrothalModel BetrothalViewModel)
        {

            string chruchName = "1";




            int result = ChruchServiceDBO.InsertBetrothalDetails(BetrothalViewModel, chruchName);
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


        public static int UpdateBetrothalDetails(AddBetrothalModel BetrothalViewModel)
            {
                try
                {

                    string chruchName = "";

                   /* switch (BetrothalViewModel.ChruchName)
                    {
                        case "ST.DOMINIC SAVIO":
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

                    }*/
                    int result = ChruchServiceDBO.UpdateBetrothalDetails(BetrothalViewModel, chruchName);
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
            public static List<ViewBetrothalModel> GetBetrothalListByBrideGroomBaptismName(string chruchName, string Name)
            {
                try
                {

                    List<ViewBetrothalModel> baptismList = new List<ViewBetrothalModel>();
                    DataTable resultDT = new DataTable();

                    resultDT = ChruchServiceDBO.GetBetrothalDetailsByBGBaptismName(chruchName, Name);

                    if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                    {

                        foreach (DataRow drow in resultDT.Rows)
                        {

                            baptismList.Add(MappingDBTOModelViewBetrothalDetailsDetails(drow));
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


            public static List<ViewBetrothalModel> GetBetrothalListByBrideBaptismName(string chruchName, string Name)
            {
                try
                {

                    List<ViewBetrothalModel> baptismList = new List<ViewBetrothalModel>();
                    DataTable resultDT = new DataTable();

                    resultDT = ChruchServiceDBO.GetBetrothalDetailsByBBaptismName(chruchName, Name);

                    if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                    {

                        foreach (DataRow drow in resultDT.Rows)
                        {

                            baptismList.Add(MappingDBTOModelViewBetrothalDetailsDetails(drow));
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

            public static ViewBetrothalModel MappingDBTOModelViewBetrothalDetailsDetails(DataRow row)
            {

                ViewBetrothalModel BetrothalViewModel = new ViewBetrothalModel();
                BetrothalViewModel.ID = Convert.ToInt16(row["ID"]);
                BetrothalViewModel.BGbaptismName = Convert.ToString(row["BGbaptismName"]);
                BetrothalViewModel.BBaptismName = Convert.ToString(row["BBaptismName"]);
                BetrothalViewModel.PlaceOfMarriage = Convert.ToString(row["PlaceOfMarriage"]);
            BetrothalViewModel.Remarks= Convert.ToString(row["Remarks"]);


            return BetrothalViewModel;

            }

            public static AddBetrothalModel GetBetrothalByID(string chruchName, int id)
            {
                try
                {

                    AddBetrothalModel BetrothalViewModel = new AddBetrothalModel();
                    DataTable resultDTHOF = new DataTable();
                   // resultDTHOF = ChruchServiceDBO.GetMarriageDetailsByID(chruchName, id);

                    if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                    {

                        foreach (DataRow drow in resultDTHOF.Rows)
                        {

                            BetrothalViewModel= MappingDBTOModelViewBetrothalDetailsByID(drow);
                        }

                    }

                    return BetrothalViewModel;

                }
                catch (Exception ex)
                {
                    ErrorLogException.LogError(ex);
                    return null;
                }

            }

            public static AddBetrothalModel MappingDBTOModelViewBetrothalDetailsByID(DataRow row)
            {
                AddBetrothalModel BetrothalViewModel = new AddBetrothalModel();
            
            var  date = Convert.ToDateTime(row["DateOfBetrothal"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                BetrothalViewModel.DateOfBetrothalStr = date;
            }

            BetrothalViewModel.BGbaptismName = Convert.ToString(row["BGbaptismName"]);
            BetrothalViewModel.BGSurname = Convert.ToString(row["BGSurname"]);
            BetrothalViewModel.BGAddress = Convert.ToString(row["BGAddress"]);
            BetrothalViewModel.BGParish = Convert.ToString(row["BGParish"]);
            BetrothalViewModel.BGSuiChurch = Convert.ToString(row["BGSuiChurch"]);
            BetrothalViewModel.BGFather = Convert.ToString(row["BGFather"]);
            BetrothalViewModel.BGMother = Convert.ToString(row["BGMother"]);
            BetrothalViewModel.BGParishDio = Convert.ToString(row["BGParishDio"]);
           
            var date1 = Convert.ToDateTime(row["BGDOBirth"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                BetrothalViewModel.BGDOBirthStr = date1;
            }



            var date2 = Convert.ToDateTime(row["BGDOBaptism"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                BetrothalViewModel.BGDOBaptismStr = date2;
            }


            BetrothalViewModel.BGPlaceOfBaptism = Convert.ToString(row["BGPlaceOfBaptism"]);
            BetrothalViewModel.BBaptismName = Convert.ToString(row["BBaptismName"]);
            BetrothalViewModel.BSurname = Convert.ToString(row["BSurname"]);
            BetrothalViewModel.BAddress = Convert.ToString(row["BAddress"]);
            BetrothalViewModel.BParish = Convert.ToString(row["BParish"]);
            BetrothalViewModel.BSuriChruch = Convert.ToString(row["BSuriChruch"]);
            BetrothalViewModel.BFather = Convert.ToString(row["BFather"]);
            BetrothalViewModel.BMother = Convert.ToString(row["BMother"]);
            BetrothalViewModel.BParishDio = Convert.ToString(row["BParishDio"]);
           
            var date3 = Convert.ToDateTime(row["BDOBrith"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                BetrothalViewModel.BDOBrithStr = date3;
            }


            var date4 = Convert.ToDateTime(row["BDOBaptism"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                BetrothalViewModel.BDOBaptismStr = date4;
            }



            BetrothalViewModel.BPlaceOfBaptism = Convert.ToString(row["BPlaceOfBaptism"]);
            BetrothalViewModel.SignOfBrideGroom = Convert.ToString(row["SignOfBrideGroom"]);
            BetrothalViewModel.SignOfBride = Convert.ToString(row["SignOfBride"]);
            BetrothalViewModel.Minister = Convert.ToString(row["Minister"]);

            BetrothalViewModel.W1Name = Convert.ToString(row["W1Name"]);
            BetrothalViewModel.W1Parish = Convert.ToString(row["W1Parish"]);

            BetrothalViewModel.W1Sign = Convert.ToString(row["W1Sign"]);
            BetrothalViewModel.W2Name = Convert.ToString(row["W2Name"]);

            BetrothalViewModel.W2Parish = Convert.ToString(row["W2Parish"]);
            BetrothalViewModel.W2Sign = Convert.ToString(row["W2Sign"]);

          
            var date5 = Convert.ToDateTime(row["DOBanns"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                BetrothalViewModel.DOBannsStr = date5;
            }


            
            var date6 = Convert.ToDateTime(row["DOMarriage"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                BetrothalViewModel.DOMarriageStr = date6;
            }



            BetrothalViewModel.PlaceOfMarriage = Convert.ToString(row["PlaceOfMarriage"]);

            BetrothalViewModel.PermissionObtined = Convert.ToString(row["PermissionObtined"]);

            BetrothalViewModel.NameAndSignOfPriest = Convert.ToString(row["NameAndSignOfPriest"]);
            BetrothalViewModel.Remarks = Convert.ToString(row["Remarks"]);

         



            return BetrothalViewModel;

            }

            public static List<ViewBetrothalModel> DeleteBetrothalById(string chruchName, int id)
            {
                try
                {

                    List<ViewBetrothalModel> baptismList = new List<ViewBetrothalModel>();
                    DataTable resultDT = new DataTable();

                    resultDT = ChruchServiceDBO.DeleteGetDataTableBetrothal(chruchName, id);

                    if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                    {

                        foreach (DataRow drow in resultDT.Rows)
                        {

                            baptismList.Add(MappingDBTOModelViewBetrothalDetailsDetails(drow));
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
        }
    }

