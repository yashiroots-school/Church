using PSP.BusinessLogic.Chruch;
using PSP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class RolePermissionsController : Controller
    {
        public ActionResult Index()
        {
            int RoleId = 1;
            List<RoleModulePermission> modulePermissions = SettingBl.getAllModulePermissionByRoleID(RoleId);
            return View(modulePermissions);
        }

        [HttpPost]
        public JsonResult SavePermissions(List<RoleModulePermission> permissions)
        {
            int RoleId = 1;
            // Process and save permissions to database
            bool result = SettingBl.UpdateModulePermissions(permissions, RoleId);

            if (result)
            {
                return Json(new { data = "Success" });
            }
            else
            {
                return Json(new { data = "Fail" });
            }
        }

        // GET: RolePermissions/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RolePermissions/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RolePermissions/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: RolePermissions/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: RolePermissions/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: RolePermissions/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: RolePermissions/Delete/5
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
