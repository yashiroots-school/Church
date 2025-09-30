using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Vocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPVocationController : Controller
    {
        // GET: PSPVocation
        public ActionResult AddVocation()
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
        public JsonResult SaveNewVocation(VocationModel vocatonViewModel)
        {
            try
            {
                int i = VocationBL.AddVocationModelDetails(vocatonViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Vocation Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Vocation Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Village Data" });
            }
        }


        public ActionResult ViewVocation()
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
        public JsonResult GetVocationDetailsByCongregation(string chruchName, string Name)
        {
            try
            {
                List<VocationModel> familyModelList = new List<VocationModel>();
                familyModelList = VocationBL.GetVocationByCongregation(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }


        [HttpPost]
        public JsonResult GetVocationDetailsByDiocese(string chruchName, string Name)
        {
            try
            {
                List<VocationModel> familyModelList = new List<VocationModel>();
                familyModelList = VocationBL.GetVocationByDiocese(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        [HttpPost]
        public JsonResult GetVocationByName(string chruchName, string Name)
        {
            try
            {
                List<VocationModel> familyModelList = new List<VocationModel>();
                familyModelList = VocationBL.GetVocationByName(chruchName, Name);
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
                VocationModel familyModelList = new VocationModel();
                int idval = Convert.ToInt32(Id);
                familyModelList = VocationBL.GetVocationModelByID(chruchName, idval);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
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
        public JsonResult UpdateVocation(VocationModel villageInfo)
        {
            try
            {
                int i = VocationBL.UpdateVocationModelDetails(villageInfo);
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


        public ActionResult FullViewVocation()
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