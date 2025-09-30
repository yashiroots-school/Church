using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Village;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPVillageController : Controller
    {
        // GET: PSPVillage
        public ActionResult AddVillage()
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
        public JsonResult SaveNewVillage(VillageModule villageInfo)
        {
            try
            {
                int i = VillageBL.AddVillageDetails(villageInfo);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Village Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Village Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Village Data" });
            }
        }


        public ActionResult ViewVillage()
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
        public JsonResult GetVillageDetailsByName(string chruchName, string Name)
        {
            try
            {
                List<VillageModule> familyModelList = new List<VillageModule>();
                familyModelList = VillageBL.GetPSPVillageByName(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }


        [HttpPost]
        public JsonResult GetVillageDetailsByIdNo(string chruchName, string Name)
        {
            try
            {
                List<VillageModule> familyModelList = new List<VillageModule>();
                familyModelList = VillageBL.GetPSPVillageByIDNO(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }


        [HttpPost]
        public JsonResult GetFullVillageDetailsByID(string chruchName, string Id)
        {
            try
            {
                VillageModule familyModelList = new VillageModule();
                int idval = Convert.ToInt32(Id);
                familyModelList = VillageBL.GetVillageByID(chruchName, idval);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Getting the Village Data" });
            }

        }


        public ActionResult EditVillage()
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
        public JsonResult UpdateVillage(VillageModule villageInfo)
        {
            try
            {
                int i = VillageBL.UpdateVillageDetails(villageInfo);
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
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Updating the Village Data" });
            }
        }


        public ActionResult FullViewVillage()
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

    }
}