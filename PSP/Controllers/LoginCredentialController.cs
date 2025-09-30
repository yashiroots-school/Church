using PSP.BusinessLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch.Family;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class LoginCredentialController : Controller
    {
        // GET: LoginCredential
        public ActionResult Index()
        {
            return View();
        }

        // GET: LoginCredential/Details/5
        public ActionResult ViewLoginCredential()
        {
           
            return View();
        }

        public JsonResult GetCredentail( string UserName, string Password, string NameOfTheMember, string Role, int PageNo, int Size, int ID = 0)
        {
            try
            {
                List<LoginCredential> loginCredentials = CredentialBL.GetCredentialDetails(ID, UserName, Password, NameOfTheMember, Role, PageNo, Size);
                return Json(new { message = loginCredentials }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<LoginCredential>() }, JsonRequestBehavior.AllowGet);
            }
            
        }
        // GET: LoginCredential/Create
        public ActionResult AddLoginCredential(int id = 0)
        {
            LoginCredential loginCredential = new LoginCredential();
            List<Roles> roles = new List<Roles>();
            roles = CredentialBL.GetAllRoles();
            ViewBag.Roles = roles;
            ViewBag.ButtonText = "Save";
            if (id != 0)
            {
                ViewBag.ButtonText = "Update";
                loginCredential = CredentialBL.GetCredentailByID(id);
                loginCredential.RoleId = 1;
                loginCredential.StatusId = 1;
            }
            return View(loginCredential);
        }

        // POST: LoginCredential/Create

        [HttpPost]
        public JsonResult SaveNewCredentail(LoginCredential credentialViewModel)
        {
            try
            {
                if (credentialViewModel != null)
                {
                    CredentialBL.AddCredentialDetails(credentialViewModel);
                    return Json(new { message = "Successfully Saved Credentail Data." });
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


        [HttpPost]
        public JsonResult  SaveNewPermission(RolePermissionModel PermissionViewModel)
        {
            try
            {
                if (PermissionViewModel != null)
                {
                    CredentialBL.AddPermissionDetails(PermissionViewModel);
                    return Json(new { message = "Successfully Saved permission Data." });
                }


                else
                {
                    return Json(new { message = "Error in Saving the permission Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Parish Data" });
            }

        }
        // GET: LoginCredential/Edit/5
        public ActionResult EditCredential(int id)
        {
            return View();
        }

        // POST: LoginCredential/Edit/5
        [HttpPost]
        public ActionResult EditCredential(LoginCredential credentialViewModel)
        {
            try
            {
                if (credentialViewModel != null)
                {
                    if (credentialViewModel.ID == 0)
                    {
                        CredentialBL.AddCredentialDetails(credentialViewModel);
                        //return Json(new { message = "Successfully Saved Credentail Data." });
                        return RedirectToAction("ViewLoginCredential");
                    }
                    else 
                    {
                        CredentialBL.UpdateCredentialDetails(credentialViewModel);
                        return RedirectToAction("ViewLoginCredential");
                    }
                   
                }
                else
                {
                    return View(credentialViewModel);
                }
               
            }
            catch
            {
                return View(credentialViewModel);
            }
        }

        [HttpPost]
        public JsonResult GetCredentialDetailsByID(string ID)
        {
            try
            {
                LoginCredential familyModelList = new LoginCredential();
                int idval = Convert.ToInt32(ID);
                familyModelList = CredentialBL.GetCredentailByID(idval);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Getting the Parish Data" });
            }

        }

        [HttpPost]
        public JsonResult UpdateCredential(LoginCredential credentialViewModel)
        {
            try
            {
                if (credentialViewModel != null)
                {
                    CredentialBL.UpdateCredentialDetails(credentialViewModel);
                    return Json(new { message = "Successfully Saved Credentail Data." });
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
        [HttpPost]
        public JsonResult GetCredentialDetailsByMember(string NameOfTheMember)
        {
            try
            {
                List<ViewCredentail> familyModelList = new List<ViewCredentail>();
                familyModelList = CredentialBL.GetCredentailDetailsByMemberName(NameOfTheMember);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Credentail Data" });
            }

        }


        [HttpPost]
        public JsonResult GetCrdentialByStatus(string Status)
        {
            try
            {
                List<ViewCredentail> familyModelList = new List<ViewCredentail>();
                familyModelList = CredentialBL.GetCredentailDetailsByStatus(Status);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Credentiail Data" });
            }

        }




        // GET: LoginCredential/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: LoginCredential/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
