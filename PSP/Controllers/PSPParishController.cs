using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Parish;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPParishController : Controller
    {

        // GET: PSPParish
        public ActionResult AddParishDetails()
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
        public JsonResult SaveNewParish(AddParishViewModel parishViewModel)
        {
            try
            {
                if (parishViewModel != null)
                {
                    ParishBL.AddParishModelDetails(parishViewModel);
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


        // view or Details/
        public ActionResult ViewParishDetails()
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
        public JsonResult GetPasrishDetailsByContact( string Contact)
        {
            try
            {
                List<ViewParish> familyModelList = new List<ViewParish>();
                familyModelList = ParishBL.GetParishDetailsByContact( Contact);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Parish Data" });
            }

        }


        [HttpPost]
        public JsonResult GetParishDetailsByEmailId( string Email)
        {
            try
            {
                List<ViewParish> familyModelList = new List<ViewParish>();
                familyModelList = ParishBL.GetParishDetailsByEmailId( Email);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Parish Data" });
            }

        }

       

        [HttpPost]
        public JsonResult GetParishDetailsById( string Id)
        {
            try
            {
                AddParishViewModel familyModelList = new AddParishViewModel();
                int idval = Convert.ToInt32(Id);
                familyModelList = ParishBL.GetParishModelByID(idval);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Getting the Parish Data" });
            }

        }

      
        //edit
        public ActionResult EditParish()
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
        public JsonResult UpdateParish(AddParishViewModel parishViewModel)
        {
            try
            {
                int i = ParishBL.UpdateParishModelDetails(parishViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Updated Parish Data." });
                }
                else
                {
                    return Json(new { message = "Error in Updating the Parish Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Updating the Parish Data" });
            }
        }


     
        //delete
        public ActionResult Delete(int id)
        {
            return View();
        }

     
        [HttpPost]
        public JsonResult DeleteParishDetailsById(string id)
        {

            try
            {
                int Id = Convert.ToInt32(id);
                List<ViewParish> baptismModelList = new List<ViewParish>();
                baptismModelList =ParishBL.DeleteParishById( Id);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Parish Data" });
            }

        }
    }
}
