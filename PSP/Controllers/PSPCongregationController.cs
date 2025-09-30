using System;
using PSP.Models.Chruch.Congregation;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PSP.BusinessLogic.Chruch;

namespace PSP.Controllers
{
    public class PSPCongregationController : Controller
    {
        // GET: PSPCongregation
        public ActionResult AddCongregation()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        public ActionResult ViewCongregation()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        public ActionResult EditCongregation()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }

        }


        [HttpPost]
        public JsonResult SaveNewCogregation(CongregationModule vocatonViewModel)
        {
            try
            {
                int i = CongregationBL.AddCongregationModuleModelDetails(vocatonViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Congregation Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Congregation Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Congregation Data" });
            }
        }


        [HttpPost]
        public JsonResult GetCongregationModuleByCommunity(string chruchName, string Name)
        {
            try
            {
                List<CongregationModule> familyModelList = new List<CongregationModule>();
                familyModelList = CongregationBL.GetCongregationModuleByCommunity(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        [HttpPost]
        public JsonResult GetCongregationModuleByName(string chruchName, string Name)
        {
            try
            {
                List<CongregationModule> familyModelList = new List<CongregationModule>();
                familyModelList = CongregationBL.GetCongregationModuleByName(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        //[HttpPost]
        //public JsonResult GetVocationByName(string chruchName, string Name)
        //{
        //    try
        //    {
        //        List<VocationModel> familyModelList = new List<VocationModel>();
        //        familyModelList = VocationBL.GetVocationByName(chruchName, Name);
        //        return Json(new { message = familyModelList });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { message = "Error in Saving the Baptism Data" });
        //    }

        //}

        [HttpPost]
        public JsonResult GetCongregationDetailsByID(string chruchName, string Id)
        {
            try
            {
                CongregationModule familyModelList = new CongregationModule();
                int idval = Convert.ToInt32(Id);
                familyModelList = CongregationBL.GetCongregationModelByID(chruchName, idval);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Getting the Village Data" });
            }

        }


        public ActionResult EditVocation()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }

        }


        [HttpPost]
        public JsonResult UpdateVocation(CongregationModule villageInfo)
        {
            try
            {
                int i = CongregationBL.UpdateCongregationModuleModelDetails(villageInfo);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Updated Village Data." });
                }
                else
                {
                    return Json(new { message = "Error in Updating the Village Data" });
                }

            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Updating the Village Data" });
            }
        }
    }
}