using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Betrothal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPBetrothalController : Controller
    {
        // GET: PSPBetrothal

        public ActionResult AddBetrothal()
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
        public JsonResult SaveNewBetrothal(AddBetrothalModel BetrothalViewModel)
        {
            try
            {
                if (BetrothalViewModel != null)
                {
                    BetrothalBL.AddBetrothalDetails(BetrothalViewModel);
                    return Json(new { message = "Successfully Saved Parish Data." });
                }


                else
                {
                    return Json(new { message = "Error in Saving the Parish Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Parish Data" });
            }


        }

        public ActionResult ViewBetrothal()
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
        public JsonResult GetBetrothalDetailsByBGBaptismName(string chruchName, string Name)
        {
            try
            {
                List<ViewBetrothalModel> familyModelList = new List<ViewBetrothalModel>();
                familyModelList = BetrothalBL.GetBetrothalListByBrideGroomBaptismName(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        [HttpPost]
        public JsonResult GetBetrothalDetailsByBBaptismName(string chruchName, string Name)
        {
            try
            {
                List<ViewBetrothalModel> familyModelList = new List<ViewBetrothalModel>();
                familyModelList = BetrothalBL.GetBetrothalListByBrideBaptismName(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        public ActionResult EditBetrothal()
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
        public JsonResult GetBetrothalDetails(string chruchName, string id)
        {

            try
            {
                int idval = Convert.ToInt32(id);
                AddBetrothalModel fds = new AddBetrothalModel();
                fds = BetrothalBL.GetBetrothalByID(chruchName, idval);
                return Json(new { message = fds });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Fetch the betrothal Data" });
            }

        }
        

        [HttpPost]
        public JsonResult UpdateMarriage(AddBetrothalModel BetrothalViewModel)
        {
            try
            {
                int i = BetrothalBL.UpdateBetrothalDetails(BetrothalViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved betrothal Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Betrothal Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Holy Communion Data" });
            }
        }
        

        public ActionResult ViewCertificates()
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


        public ActionResult FullViewBetrothal()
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
        public JsonResult DeleteBetrothalById(string chruchName, string id)
        {
            try
            {
                int ID = Convert.ToInt32(id);
                List<ViewBetrothalModel> BetrothalViewModel = new List<ViewBetrothalModel>();
                BetrothalViewModel = BetrothalBL.DeleteBetrothalById(chruchName, ID);
                return Json(new { message = BetrothalViewModel });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Deleting the Marriage Data" });
            }

        }

    }
}
