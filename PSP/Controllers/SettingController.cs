using PSP.BusinessLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch.Marriage;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class SettingController : Controller
    {
        // GET: Setting
        public ActionResult Index()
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
       
        // GET: Setting/Details/5
        public ActionResult ViewSetting()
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
        public JsonResult GetFullSettingDetailsByID(string UserRole, string Id)
        {
            try
            {
                SettingsModel familyModelList = new SettingsModel();
                int idval = Convert.ToInt32(Id);
                familyModelList = SettingBl.GetSettingModelByID(UserRole, idval);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Getting the Setting Data" });
            }

        }

        // GET: Setting/Create
        public ActionResult AddSetting()
        {
            return View();
        }

        // POST: Setting/Create
        [HttpPost]
        public JsonResult SaveNewSetting(SettingsModel settingViewModel)
        {
           
            try
            {
                int i = SettingBl.AddSettingModelDetails(settingViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved USER Role Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the USER Role Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Setting Data" });
            }
        }

        // GET: Setting/Edit/5
        public ActionResult EditSetting(int id)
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

        // POST: Setting/Edit/5
        [HttpPost]
        public JsonResult UpdateSetting(SettingsModel UserInfo)
        {
            try
            {
                int i = SettingBl.UpdateSettingModelDetails(UserInfo);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Updated UserRole Data." });
                }
                else
                {
                    return Json(new { message = "Error in Updating the UserRole Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Updating the Setting Data" });
            }
        }

        [HttpPost]
        public JsonResult GetSettingByUserRole(string UserRole)
        {
            try
            {
                List<ViewSettingModel> familyModelList = new List<ViewSettingModel>();
                familyModelList = SettingBl.GetSettingByUserRole(UserRole);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Setting Data" });
            }

        }
        [HttpPost]
        public JsonResult DeleteMarriageById(string chruchName, string id)
        {
            try
            {
                int ID = Convert.ToInt32(id);
                List<ViewSettingModel> familyModelList = new List<ViewSettingModel>();
                familyModelList = SettingBl.DeleteSettingById(chruchName, ID);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Deleting the Marriage Data" });
            }

        }



        public ActionResult FullSettingsView()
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
        public JsonResult AddUpdateModule(int Id, string Module)
        {
            try
            {
                int result = SettingBl.AddUpdateModule(Id, Module);
                //if (result > 0)
                //{
                //    return Json(new { message = "Successfully Saved Module Data." });
                //}
                //else
                //{
                //    return Json(new { message = "Error in Saving the Module Data" });
                //}

                return Json(new { message = "Successfully Saved Module Data." });
            }
            catch (Exception ex)
            {
                // Log the error
                ErrorLogException.LogError(ex);
                return Json(new { message = "Exception in Saving the Setting Data" });
            }
        }

        [HttpGet]
        public JsonResult getAllUserRoles(int pageNumber, int pageSize, int userRole)
        {
            try
            {
                List<ViewSettingModel> familyModelList = SettingBl.getAllUserRoles();
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Fetching the User Roles Data" }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
