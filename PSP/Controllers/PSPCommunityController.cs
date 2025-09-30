using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Community;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPCommunityController : Controller
    {
        // GET: PSPCommunity
        public ActionResult AddCommunity()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login","PSP");
            }
        }
        [HttpPost]
        public JsonResult SaveNewCommunity(AddComunityViewModel holyCommunionmViewModel)
        {
            try
            {
                int i = CommunityBL.AddCommunityDetails(holyCommunionmViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Community Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Community Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Holy Communion Data" });
            }
        }

        public ActionResult ViewCommunity()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login","PSP");
            }
        }

        [HttpPost]
        public JsonResult GetCommunityDetailsByName(string chruchName, string Name)
        {
            try
            {
                List<ViewCommunityModel> familyModelList = new List<ViewCommunityModel>();
                familyModelList = BusinessLogic.Chruch.CommunityBL.GetCommunityDetailsListByDesignation(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        public ActionResult EditCommunity()
        {

            return View();
        }
       
        [HttpPost]
        public JsonResult GetCommunityDetails(string chruchName, string id)
        {

            try
            {
                int idval = Convert.ToInt32(id);
                AddComunityViewModel fds = new AddComunityViewModel();
                fds = BusinessLogic.Chruch.CommunityBL.GetCommunityByID(chruchName, idval);
                return Json(new { message = fds });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Fetch the Burial Data" });
            }

        }


        [HttpPost]
        public JsonResult UpdateCommunity(AddComunityViewModel holyCommunionmViewModel)
        {
            try
            {
                int i = CommunityBL.UpdateCommunityDetails(holyCommunionmViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Community Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Community Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Holy Communion Data" });
            }
        }

        public ActionResult FullViewDetails()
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