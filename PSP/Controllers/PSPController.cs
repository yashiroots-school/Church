using PSP.BusinessLogic.Chruch;
using PSP.Controllers;
using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch.DashBoard;
using PSP.Models.Chruch.Family;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPController : Controller
    {
        public ActionResult Dashboard()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
               
        }
        public ActionResult ParishClergy()
        {
            return View();
        }
        public ActionResult CreateParishClergy(int Id = 0, string churchName = null)
        {
            ParishClergy parishClergy = new ParishClergy();
            if (Id == 0)
            {
                parishClergy = new ParishClergy();
            }
            else
            {
                List<ParishClergy> parishClergies = new List<ParishClergy>();
                parishClergies = GetParishClergy(churchName, "", "", "", "", Id.ToString());
                parishClergy = parishClergies.FirstOrDefault();
            }
            return View(parishClergy);
        }
        [HttpPost]
        public JsonResult GetParishPriests(string churchName, string PriestName, string OrdinationDate,string DOB ,string contact, string Id=null)
        {
            try
            {
                List<ParishClergy> familyModelList = GetParishClergy(churchName,  PriestName, OrdinationDate, DOB, contact);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ParishMember>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<ParishClergy> GetParishClergy(string churchName, string PriestName, string OrdinationDate, string DOB, string contact, string Id = null)
        {

            List<ParishClergy> familyModelList = DashBoardPages.GetParishClargyRecords(churchName, PriestName, OrdinationDate, DOB, contact,  Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<ParishClergy>();
        }
        [HttpPost]
        public ActionResult ParishClergy(ParishClergy parishClergy)
        {
            try
            {
                int result = DashBoardPages.AddParishClargy(parishClergy);
                if (result != 0)
                {
                    //ViewBag.Message = "Successfully Saved Parish data";
                    TempData["Message"] = "Successfully Saved Parish Clergy data";
                    return RedirectToAction("ParishClergy");
                    //  return Json(new { message = "Successfully added Parish data" });
                }
                else
                    ViewBag.Message = "Error in Saving Data";
                return View("ParishClergy", parishClergy);
                //return Json(new { message = "Error in Saving Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Error in Saving Data";
                return View("ParishClergy", parishClergy);
                // return Json(new { message = "Error in Saving Data" });
            }
        }
        public ActionResult DeleteParishClergy(int Id)
        {

            try
            {
                int result = DashBoardPages.DeleteParishClargy(Id);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Deleted";
                    TempData["Message"] = "Parish Clergy successfully deleted!";
                    return Json(new { message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    ViewBag.Message = "Something Went Wrong!";
                    TempData["Message"] = "Something went wrong!";
                    return Json(new { message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Something Went Wrong!";
                TempData["Message"] = "Error occurred!";
            }
            return RedirectToAction("ParishClergy");
        }
        public ActionResult CreateParishPastoral(int Id=0,string churchName=null)
        {
            ParishMember parishMember = new ParishMember();
            if (Id==0)
            {
                parishMember = new ParishMember();
            }
           else
           {
                List<ParishMember> parishMembers = new List<ParishMember>();
                parishMembers = GetParishMembers(churchName, "", "", "", "","", Id.ToString());
                parishMember = parishMembers.FirstOrDefault();
           }
            return View(parishMember);
        }
        [HttpPost]
        public ActionResult AddParishPastoral(ParishMember parishMember)
        {
            try
            {
                int result = DashBoardPages.AddParishMember(parishMember);
                if (result != 0)
                {
                    //ViewBag.Message = "Successfully Saved Parish data";
                    TempData["Message"] = "Successfully Saved Parish data";
                    return RedirectToAction("ViewParishPastoral");
                  //  return Json(new { message = "Successfully added Parish data" });
                }
                else
                    ViewBag.Message = "Error in Saving Data";
                return View("CreateParishPastoral", parishMember);
                //return Json(new { message = "Error in Saving Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Error in Saving Data";
                return View("CreateParishPastoral", parishMember);
                // return Json(new { message = "Error in Saving Data" });
            }
        }
        public ActionResult ViewParishPastoral()
        {
            ViewBag.Message = TempData["Message"];
            return View();
        }
        public ActionResult ViewZones()
        {
            List<Zone> zones = new List<Zone>();
            DashBoardPages dashboard = new DashBoardPages();
            zones = dashboard.GetZoneDetails("1");
            return View(zones);
        }
        public ActionResult CreateZone(int Id = 0, string churchName = null)
        {
            Zone zone = new Zone();
            if (Id == 0)
            {
                zone = new Zone();
                zone.id = 0;
            }
            else
            {
            List<Zone> zones = new List<Zone>();
            DashBoardPages dashboard = new DashBoardPages();
            zones = dashboard.GetZoneDetails("1", Id.ToString());
            zone = zones.FirstOrDefault();
             }
            return View(zone);
        }
        [HttpPost]
        public ActionResult CreateZone(Zone zone)
        {

            try
            {
                int result = DashBoardPages.AddUpdateZone(zone);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Parish data";
                    return RedirectToAction("ViewZones");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    return View("CreateZone", zone);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Error in Saving Data";
                return View("CreateZone", zone);
                // return Json(new { message = "Error in Saving Data" });
            }
        }
        public ActionResult DeleteZone(int Id)
        {

            try
            {
                int result = DashBoardPages.DeleteZone(Id);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Deleted";
                    TempData["Message"] = "Zone successfully deleted!";
                    return Json(new { message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    ViewBag.Message = "Something Went Wrong!";
                    TempData["Message"] = "Something went wrong!";
                    return Json(new { message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Something Went Wrong!";
                TempData["Message"] = "Error occurred!";
            }
            return RedirectToAction("ViewZones");
        }
        public JsonResult CheckDublicateZoneCode(string Code)
        {
            try
            {
                DashBoardPages dashboard = new DashBoardPages();
                //List<Zone> zones = new List<Zone>();
                List<string> zones = dashboard.GetZoneDetails("1").Select(x => x.ZoneCode).ToList();
                List<string> filteredZones = zones.Where(z => z == Code).ToList();
                if(filteredZones.Count()!=0)
                return Json(new { filteredZones = filteredZones.Count }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { filteredZones = "0"}, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new {Success=false, message =ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetAllRecordsBy(string churchName, string Zone, string PersonName, string Membership, string contact,string OfficeBearer)
        {
            try
            {
                List<ParishMember> familyModelList = GetParishMembers(churchName, Zone, PersonName, Membership, contact, OfficeBearer);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ParishMember>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<ParishMember> GetParishMembers(string churchName, string Zone, string PersonName, string Membership, string contact,string OfficeBearer, string Id = null)
        {

            List<ParishMember> familyModelList = DashBoardPages.GetAllRecordsDeatils(churchName, Zone, PersonName, Membership, contact, OfficeBearer, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<ParishMember>();
        }
        public ActionResult CreateParishFinance(int Id=0,string churchName=null)
        {
            ParishFinance parishFinance = new ParishFinance();
            if (Id == 0)
            {
                parishFinance = new ParishFinance();
            }
            else
            {
                List<ParishFinance> parishFinances = new List<ParishFinance>();
                parishFinances = GetParishFinance(churchName, "", "", "", "","", Id.ToString());
                parishFinance = parishFinances.FirstOrDefault();
            }
            return View(parishFinance);
        }
        [HttpPost]
        public ActionResult AddParishFinance(ParishFinance parishFinance)
        {
            try
            {
                int result = DashBoardPages.AddParishFinance(parishFinance);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Parish data";
                    return RedirectToAction("ViewParishFinance");
                    //  return Json(new { message = "Successfully added Parish data" });
                }
                else
                    ViewBag.Message = "Error in Saving Data";
                return View("CreateParishFinance", parishFinance);
                //return Json(new { message = "Error in Saving Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Error in Saving Data";
                return View("CreateParishFinance", parishFinance);
                // return Json(new { message = "Error in Saving Data" });
            }
        }
        public ActionResult ViewParishFinance()
        {
            return View();
        }
        public ActionResult DeleteParishFinance(int Id)
        {

            try
            {
                int result = DashBoardPages.DeleteParishFinance(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false,message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success=false,message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
            
        }
        [HttpPost]
        public JsonResult GetAllFinRecordsBy(string churchName, string Zone, string PersonName, string Membership, string contact,string OfficeBearer, string Id=null)
        {
            try
            {
                List<ParishFinance> familyModelList = DashBoardPages.GetAllRecordsDetails(churchName, Zone, PersonName, Membership, contact, OfficeBearer, Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ParishFinance>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<ParishFinance> GetParishFinance(string churchName, string Zone, string PersonName, string Membership, string contact,string OfficeBearer, string Id = null)
        {

            List<ParishFinance> familyModelList = DashBoardPages.GetAllRecordsDetails(churchName, Zone, PersonName, Membership, contact, OfficeBearer, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<ParishFinance>();
        }
        public ActionResult BasicChristianCommunitiesZones()
        {
            return View();
        }
    
        public ActionResult CreateSocialization(int Id=0,string churchName=null)
        {
            Socialization socialization = new Socialization();
            if (Id == 0)
            {
                socialization = new Socialization();
            }
            else
            {
                List<Socialization> socializations = new List<Socialization>();
                socializations = GetSocialization(churchName, "", "", "", "", Id.ToString());
                socialization = socializations.FirstOrDefault();
            }
            return View(socialization);
        }
        public ActionResult AddSocialization(Socialization socialization)
        {
            try
            {
                int result = DashBoardPages.AddSocialization(socialization);
                if (result != 0)
                {
                    TempData["Message"] = "Successfully Saved Socialization data";
                    ViewBag.Message = "Successfully Saved Socialization data";
                    return RedirectToAction("ShowSocialization");
                    //  return Json(new { message = "Successfully added Parish data" });
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    return View("CreateSocialization", socialization);
                    //return Json(new { message = "Error in Saving Data" });
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Error in Saving Data";
                return View("CreateSocialization", socialization);
                // return Json(new { message = "Error in Saving Data" });
            }
        }
        public ActionResult ShowSocialization()
        {
            return View();
        }
        public ActionResult DeleteSocialization(int Id)
        {

            try
            {
                int result = DashBoardPages.DeleteSocialization(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
            //return RedirectToAction("ViewZones");
        }
        [HttpPost]
        public JsonResult GetAllSocRecordsBy(string churchName, string Sodality, string PersonName, string Designation, string contact)
        {
            try
            {
                List<Socialization> familyModelList = GetSocialization(churchName, Sodality, PersonName, Designation, contact);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<Socialization>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<Socialization> GetSocialization(string churchName, string Sodality, string PersonName, string Designation, string contact, string Id = null)
        {

            List<Socialization> familyModelList = DashBoardPages.GetAllRecordsDetails1(churchName, Sodality, PersonName, Designation, contact, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<Socialization>();
        }
        public ActionResult CreateLegionOfMaryCuria(int Id = 0, string churchName = null)
        {
            LegionOfMaryCuria legionOfMaryCuria = new LegionOfMaryCuria();
            if (Id == 0)
            {
                legionOfMaryCuria = new LegionOfMaryCuria();
            }
            else
            {
                List<LegionOfMaryCuria> legionOfMaryCurias = new List<LegionOfMaryCuria>();
                legionOfMaryCurias = GetLegionOfMaryCuria(churchName, "", "", "", "", "", Id.ToString());
                legionOfMaryCuria = legionOfMaryCurias.FirstOrDefault();
            }
            return View(legionOfMaryCuria);
        }
        public List<LegionOfMaryCuria> GetLegionOfMaryCuria(string churchName, string Zone, string PersonName, string Presidium, string Designation, string contact, string Id = null)
        {

            List<LegionOfMaryCuria> familyModelList = DashBoardPages.GetAllRecordsDetails2(churchName, Zone, PersonName, Presidium, Designation, contact, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<LegionOfMaryCuria>();
        }
        public ActionResult AddLegionOfMaryCuria(LegionOfMaryCuria legionOfMaryCuria)
        {
            try
            {
                int result = DashBoardPages.AddLegionOfMaryCuria(legionOfMaryCuria);
                if (result != 0)
                {
                    TempData["Message"] = "Successfully Saved Legion Of Mary data";
                    ViewBag.Message = "Successfully Saved Legion Of Mary data";
                    return RedirectToAction("ShowLegionOfMaryCuria");
                    //  return Json(new { message = "Successfully added Parish data" });
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    return View("CreateLegionOfMaryCuria", legionOfMaryCuria);
                    //return Json(new { message = "Error in Saving Data" });
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Data" });
            }
        }
        public ActionResult ShowLegionOfMaryCuria()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetAllLegionOfMaryCuriaRecordsBy(string churchName, string Zone, string PersonName,string Presidium, string Designation, string contact,string Id=null)
        {
            try
            {
                List<LegionOfMaryCuria> familyModelList = GetLegionOfMaryCuria(churchName, Zone, PersonName,Presidium, Designation, contact,Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<LegionOfMaryCuria>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult CreateAltarServers(int Id = 0, string churchName = null)
        {
            AltarServer altarServer = new AltarServer();
            if (Id == 0)
            {
                altarServer = new AltarServer();
            }
            else
            {
                List<AltarServer> altarServers = new List<AltarServer>();
                altarServers = GetAltarServer(churchName, "", "", "", "", Id.ToString());
                altarServer = altarServers.FirstOrDefault();
            }
            return View(altarServer);
        }
        [HttpPost]
        public ActionResult AddAltarServer(AltarServer altarServer)
        {
            try
            {
                int result = DashBoardPages.AddAltarServer(altarServer);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Alter Server data";
                    TempData["Message"] = "Successfully Saved Alter Server data";
                    return RedirectToAction("ShowAltarServers");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    TempData["Message"] = "Error in Saving Data";
                    return View("CreateAltarServers", altarServer);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = ex.Message;
                TempData["Message"] = ex.Message;
                return View("CreateAltarServers", altarServer);
            }
        }
        public ActionResult DeleteAltarServer(int Id)
        {

            try
            {
                int result = DashBoardPages.DeleteAlterServer(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ShowAltarServers()
        {
            return View(); 
        }
        [HttpPost]
        public JsonResult GetAllAltarServerRecordsBy(string churchName, string Zone, string Name, string Designation, string contact, string Id=null)
        {
            try
            {
                List<AltarServer> familyModelList = GetAltarServer(churchName, Zone, Name, Designation, contact ,Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<AltarServer>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<AltarServer> GetAltarServer(string churchName, string Zone, string Name, string Designation, string contact, string Id = null)
        {

            List<AltarServer> familyModelList = DashBoardPages.GetAllRecordsDetails3( churchName,  Zone,  Name,  Designation,  contact, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<AltarServer>();
        }
        public ActionResult CreateCatechismClass(int Id = 0, string churchName = null)
        {
            CatechismClass catechismClass = new CatechismClass();
            if (Id == 0)
            {
                catechismClass = new CatechismClass();
            }
            else
            {
                List<CatechismClass> catechismClasses = new List<CatechismClass>();
                catechismClasses = GetCatechismClass(churchName, "", "", "", "","","","","" ,Id.ToString());
                catechismClass = catechismClasses.FirstOrDefault();
            }
            return View(catechismClass);
        }
        public ActionResult CreateStudents(int Id = 0, string churchName = null)
        {
            Students students = new Students();
            if (Id == 0)
            {
                students = new Students();
            }
            else
            {
                List<Students> students1 = new List<Students>();
                students1 = GetCatechismStudents(churchName, "", "", "", "", "", "", Id.ToString());
                students = students1.FirstOrDefault();  
            }
            return View(students);
        }
        public ActionResult AddCatechismClass(CatechismClass catechismClass)
        {
            try
            {
                int result = DashBoardPages.AddCatechismClass(catechismClass);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Catechism Class data";
                    TempData["Message"] = "Successfully Saved Catechism Class data";
                    return RedirectToAction("ShowCatechismClass");
                }
                else
                    ViewBag.Message = "Error in Saving Data";
                TempData["Message"] = "Error in Saving Data";
                return View("CreateCatechismClass", catechismClass);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = ex.Message;
                TempData["Message"] = ex.Message;
                return View("CreateCatechismClass", catechismClass);
            }
        }
        public ActionResult AddCatechismStudents(Students students)
        {
            try
            {
                int result = DashBoardPages.AddCatechismStudents(students);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Catechism Students data";
                    TempData["Message"] = "Successfully Saved Catechism Class data";
                    return RedirectToAction("ShowCatechismClass");
                }
                else
                    ViewBag.Message = "Error in Saving Data";
                TempData["Message"] = "Error in Saving Data";
                return View("CreateStudents", students);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = ex.Message;
                TempData["Message"] = ex.Message;
                return View("CreateStudents", students);
            }
        }
        public ActionResult ShowCatechismClass()
        {
            return View();
        }
        public ActionResult ShowCatechismStudents()
        {
            return View();
        }
        public ActionResult DeleteCatechismClass(int Id)
        {

            try
            {
                int result = DashBoardPages.DeleteCatechismClass(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult DeleteCatechismStudents(int Id)
        {

            try
            {
                int result = DashBoardPages.DeleteCatechismStudents(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult GetAllCatechismClassRecordsBy(string churchName, string Zone, string PersonName, string Designation, string contact, string MaritalStatus, string DIY, string Working, string Office)
        {
            try
            {
                List<CatechismClass> familyModelList = GetCatechismClass(churchName, Zone, PersonName, Designation, contact, MaritalStatus, DIY, Working,Office);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<CatechismClass>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<CatechismClass> GetCatechismClass(string churchName, string Zone, string PersonName, string Designation, string contact,string MaritalStatus,string DIY,string Working,string Office, string Id=null)
        {
            List<CatechismClass> familyModelList = DashBoardPages.GetAllRecordsDetails4(churchName, Zone, PersonName,  Designation, contact ,MaritalStatus, DIY, Working, Office, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<CatechismClass>();
        }
        [HttpPost]
        public JsonResult GetAllCatechismStudentsRecordsBy(string churchName, string Zone, string StudentName, string School, string contact, string Class, string Talent)
        {
            try
            {
                List<Students> familyModelList = GetCatechismStudents(churchName, Zone, StudentName, School, contact, Class, Talent);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<Students>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<Students> GetCatechismStudents(string churchName, string Zone, string StudentName, string School, string contact, string Class, string Talent, string Id = null)
        {
            List<Students> familyModelList = DashBoardPages.GetAllStudentsRecords(churchName, Zone, StudentName, School, contact, Class, Talent, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<Students>();
        }
        public ActionResult CreateParishYouth(int Id = 0, string churchName = null)
        {
            ParishYouth parishYouth = new ParishYouth();
            if (Id == 0)
            {
                parishYouth = new ParishYouth();
            }
            else
            {
                List<ParishYouth> parishYouths = new List<ParishYouth>();
                parishYouths = GetParishYouth(churchName, "", "", "", "","","", Id.ToString());
                parishYouth = parishYouths.FirstOrDefault();
            }
            return View(parishYouth);
        }
        public ActionResult AddParishYouth(ParishYouth parishYouth)
        {
            try
            {
                int result = DashBoardPages.AddParishYouth(parishYouth);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Parish Youth data";
                    TempData["Message"] = "Successfully Saved Parish Youth data";
                    return RedirectToAction("ShowParishYouth");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    TempData["Message"] = "Error in Saving Data";
                    return View("CreateParishYouth", parishYouth);
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = ex.Message;
                TempData["Message"] = ex.Message;
                return View("CreateParishYouth", parishYouth);
            }
        }
        public ActionResult DeleteParishYouth(int Id)
        {
            try
            {
                int result = DashBoardPages.DeleteParishYouth(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ShowParishYouth()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetAllParishYouthRecordsBy(string churchName, string Zone, string PersonName, string Designation, string contactDetails, string Category, string Office, string Id = null)
        {
            try
            {
                List<ParishYouth> familyModelList = GetParishYouth(churchName, Zone, PersonName, Designation, contactDetails, Category, Office, Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ParishYouth>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<ParishYouth> GetParishYouth(string churchName, string Zone, string PersonName, string Designation, string contactDetails, string Category, string Office, string Id = null)
        {
            List<ParishYouth> familyModelList = DashBoardPages.GetAllRecordsDetails5(churchName, Zone, PersonName, Designation, contactDetails, Category, Office, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<ParishYouth>();
        }
        public ActionResult DeleteStVincentDePaulSociety(int Id)
        {
            try
            {
                int result = DashBoardPages.DeleteStVincentDePaulSociety(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult CreateStVincentDePaulSociety(int Id = 0, string churchName = null)
        {
            StVincentDePaulSociety stVincentDePaulSociety = new StVincentDePaulSociety();
            if (Id == 0)
            {
                stVincentDePaulSociety = new StVincentDePaulSociety();
            }
            else
            {
                List<StVincentDePaulSociety> stVincentDePaulSocietys = new List<StVincentDePaulSociety>();
                stVincentDePaulSocietys = GetStVincentDePaulSociety(churchName, "", "", "", "", "", "", "", "", Id.ToString());
                stVincentDePaulSociety = stVincentDePaulSocietys.FirstOrDefault();
            }
            return View(stVincentDePaulSociety);
        }
        public ActionResult AddStVincentDePaulSociety(StVincentDePaulSociety stVincentDePaulSociety)
        {
            try
            {
                int result = DashBoardPages.AddStVincentDePaulSociety(stVincentDePaulSociety);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved St Vincent De Paul Society data";
                    TempData["Message"] = "Successfully Saved St Vincent De Paul Society data";
                    return RedirectToAction("ShowStVincentDePaulSociety");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    TempData["Message"] = "Error in Saving Data";
                    return View("CreateStVincentDePaulSociety", stVincentDePaulSociety);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = ex.Message;
                TempData["Message"] = ex.Message;
                return View("CreateStVincentDePaulSociety", stVincentDePaulSociety);
            }
        }
        public ActionResult ShowStVincentDePaulSociety()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetAllStVincentDePaulSocietyRecordsBy(string churchName, string Zone, string PersonName, string Designation, string contact,string MaritalStatus,string DIY,string Working,string NatureOfBusiness,string Id=null)
        {
            try
            {
                List<StVincentDePaulSociety> familyModelList = GetStVincentDePaulSociety(churchName, Zone, PersonName, Designation, contact, MaritalStatus, DIY, Working, NatureOfBusiness, Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<StVincentDePaulSociety>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<StVincentDePaulSociety> GetStVincentDePaulSociety(string churchName, string Zone, string PersonName, string Designation, string contact, string MaritalStatus, string DIY, string Working, string NatureOfBusiness, string Id = null)
        {
            List<StVincentDePaulSociety> familyModelList = DashBoardPages.GetAllRecordsDetails6(churchName, Zone, PersonName, Designation, contact, MaritalStatus, DIY, Working, NatureOfBusiness, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<StVincentDePaulSociety>();
        }
        public ActionResult CreateLiturgyandLectorsInCharges(int Id = 0, string churchName = null)
        {
            LiturgyandLectorsIncharge lectorsIncharge = new LiturgyandLectorsIncharge();
            if (Id == 0)
            {
                lectorsIncharge = new LiturgyandLectorsIncharge();
            }
            else
            {
                List<LiturgyandLectorsIncharge> legionOfMaryCurias = new List<LiturgyandLectorsIncharge>();
                legionOfMaryCurias = GetAllLiturgyandLectorsInChargesRecords(churchName, "", "", "", "", "", Id.ToString());
                lectorsIncharge = legionOfMaryCurias.FirstOrDefault();
            }
            return View(lectorsIncharge);
        }
        public ActionResult AddLiturgyandLectorsIncharge(LiturgyandLectorsIncharge liturgyandLectorsIncharge)
        {
            try
            {
                int result = DashBoardPages.AddLiturgyandLectorsIncharge(liturgyandLectorsIncharge);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Liturgy and Lectors data";
                    TempData["Message"] = "Successfully Saved Liturgy and Lectors data";
                    return RedirectToAction("ShowLiturgyandLectorsInCharges");
                    //return Json(new { message = "Successfully added LiturgyandLectors" });
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    TempData["Message"] = "Error in Saving Data";
                    return View("CreateLiturgyandLectorsInCharges", liturgyandLectorsIncharge);
                    //return Json(new { message = "Error in Saving Data" });
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Data" });
            }
        }
        
        public ActionResult ShowLiturgyandLectorsInCharges()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllLiturgyandLectorsInChargesRecordsBy(string churchName, string Language, string Zone, string PersonName, string Designation, string ContactNo, string Id = null)
        {
            try
            {
                List<LiturgyandLectorsIncharge> familyModelList = GetAllLiturgyandLectorsInChargesRecords(churchName, Language, Zone, PersonName, Designation, ContactNo, Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<LiturgyandLectorsIncharge>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<LiturgyandLectorsIncharge> GetAllLiturgyandLectorsInChargesRecords(string churchName, string Language, string Zone, string PersonName, string Designation, string ContactNo,string Id = null)
        {
            List<LiturgyandLectorsIncharge> familyModelList = DashBoardPages.GetAllRecordsDetails7(churchName, Language, Zone, PersonName, Designation, ContactNo, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<LiturgyandLectorsIncharge>();
        }

        public ActionResult CreateChoirInCharges(int Id=0,string churchName=null)
        {
            ChoirInCharges choirInCharges = new ChoirInCharges();
            if (Id == 0)
            {
                choirInCharges = new ChoirInCharges();
            }
            else
            {
                List<ChoirInCharges> choirIns = new List<ChoirInCharges>();
                choirIns = GetChoirInCharges(churchName, "", "", "", "", "", "","", Id.ToString());
                choirInCharges = choirIns.FirstOrDefault();
            }
            return View(choirInCharges);
        }
        public ActionResult AddChoirIncharges(ChoirInCharges choirInCharges)
        {
            try
            {
                int result = DashBoardPages.AddChoirIncharges(choirInCharges);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Choir In charges data";
                    TempData["Message"] = "Successfully Saved Choir In charges data";
                    return RedirectToAction("ShowChoirInCharges");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    TempData["Message"] = "Error in Saving Data";
                    return View("CreateChoirInCharges", choirInCharges);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Data" });
            }
        }
        public ActionResult ShowChoirInCharges()
        {
            return View();
        }
        public ActionResult DeleteChoirInCharges(int Id)
        {
            try
            {
                int result = DashBoardPages.DeleteChoirInCharges(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult DeleteLiturgyandLectorsInCharges(int Id)
        {
            try
            {
                int result = DashBoardPages.DeleteLiturgyandLectorsInCharges(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult GetAllChoirInchargesRecordsBy(string churchName, string Language, string Zone, string PersonName, string Designation, string ContactNo, string MaritalStatus, string DIY, string Id = null)
        {
            try
            {
                List<ChoirInCharges> familyModelList = GetChoirInCharges(churchName, Language, Zone, PersonName, Designation, ContactNo, MaritalStatus, DIY,Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ChoirInCharges>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<ChoirInCharges> GetChoirInCharges(string churchName, string Language, string Zone, string PersonName, string Designation, string ContactNo, string MaritalStatus, string DIY, string Id = null)
        {
            List<ChoirInCharges> familyModelList = DashBoardPages.GetAllRecordsDetails8(churchName, Language, Zone, PersonName, Designation, ContactNo, MaritalStatus, DIY, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<ChoirInCharges>();
        }
        public ActionResult CreateLadiesOfCharity(int Id = 0, string churchName = null)
        {
            LadiesOfCharity ladiesOfCharity = new LadiesOfCharity();
            if (Id == 0)
            {
                ladiesOfCharity = new LadiesOfCharity();
            }
            else
            {
                List<LadiesOfCharity> ladiesOfCharities = new List<LadiesOfCharity>();
                ladiesOfCharities = GetLadiesOfCharity(churchName, "", "", "", "", "", "", "", Id.ToString());
                ladiesOfCharity = ladiesOfCharities.FirstOrDefault();
            }
            return View(ladiesOfCharity);
        }
        public ActionResult AddLadiesOfCharity(LadiesOfCharity ladiesOfCharity)
        {
            try
            {
                int result = DashBoardPages.AddLadiesOfCharity(ladiesOfCharity);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Ladies Of Charity data";
                    TempData["Message"] = "Successfully Saved Ladies Of Charity data";
                    return RedirectToAction("ShowLadiesOfCharity");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    TempData["Message"] = "Error in Saving Data";
                    return View("CreateLadiesOfCharity", ladiesOfCharity);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = ex.Message;
                TempData["Message"] = ex.Message;
                return View("CreateLadiesOfCharity", ladiesOfCharity);
            }
        }
        public ActionResult ShowLadiesOfCharity()
        {
            return View();
        }
        public ActionResult DeleteLadiesOfCharity(int Id)
        {
            try
            {
                int result = DashBoardPages.DeleteLadiesOfCharity(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult GetAllLadiesOfCharityRecordsBy(string churchName, string Zone, string PersonName, string Designation, string Contact, string Category, string Working, string Office, string Id = null)
        {
            try
            {
                List<LadiesOfCharity> familyModelList = GetLadiesOfCharity(churchName, Zone, PersonName, Designation, Contact, Category, Working, Office, Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<LadiesOfCharity>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<LadiesOfCharity> GetLadiesOfCharity(string churchName, string Zone, string PersonName, string Designation, string Contact, string Category, string Working, string Office, string Id = null)
        {
            List<LadiesOfCharity> familyModelList = DashBoardPages.GetAllRecordsDetails9(churchName, Zone, PersonName, Designation, Contact, Category, Working, Office, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<LadiesOfCharity>();
        }

        public ActionResult CreateEmployment()
        {
            return View();
        }
        public ActionResult AddEmployment(Employment employment)
        {
            try
            {
                int result = DashBoardPages.AddEmployment(employment);
                if (result == 1)
                {
                    return Json(new { message = "Successfully added Employment" });
                }
                else
                    return Json(new { message = "Error in Saving Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Data" });
            }
        }
        public ActionResult createMatrimonialBureau()
        {
            return View();
        }
        public ActionResult AddMatrimonialBureau(MatrimonialBureau matrimonialBureau)
        {
            try
            {
                int result = DashBoardPages.AddMatrimonialBureau(matrimonialBureau);
                if (result == 1)
                {
                    return Json(new { message = "Successfully added Marriage" });
                }
                else
                    return Json(new { message = "Error in Saving Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Data" });
            }
        }
        public ActionResult ShowEmploymentMatrimonialBureau()
        {
            return View();
        }
        public ActionResult ShowEmployment()
        {
            return View();
        }
       
        [HttpPost]
        public JsonResult GetEmploymentRecordsBy(string churchName, string PersonName, string Gender, string RegistrationDate, string DateOfBirth, string Status,string Address)
        {
            try
            {
                List<Employment> familyModelList = DashBoardPages.GetAllRecordsDetails11(churchName, PersonName, Gender, RegistrationDate, DateOfBirth, Status, Address);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<Employment>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ShowMatrimonialBureau()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetMatrimonialBureauRecordsBy(string churchName, string PersonName, string Gender, string RegistrationDate, string DateOfBirth, string Status, string Address)
        {
            try
            {
                List<MatrimonialBureau> familyModelList = DashBoardPages.GetAllRecordsDetails12(churchName, PersonName, Gender, RegistrationDate, DateOfBirth, Status, Address);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<MatrimonialBureau>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult CreateKolpingSociety(int Id = 0, string churchName = null)
        {
            KolpingSociety kolpingSociety = new KolpingSociety();
            if (Id == 0)
            {
                kolpingSociety = new KolpingSociety();
            }
            else
            {
                List<KolpingSociety> kolpingSocieties = new List<KolpingSociety>();
                kolpingSocieties = GettKolpingSociety(churchName,"" ,"" ,"" ,"" ,"" ,"" ,"" ,"" , Id.ToString());
                kolpingSociety = kolpingSocieties.FirstOrDefault();
            }
            return View(kolpingSociety);
        }
        public ActionResult AddKolpingSociety(KolpingSociety KolpingSociety)
        {
            try
            {
                int result = DashBoardPages.AddKolpingSociety(KolpingSociety);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Kolping Society data";
                    TempData["Message"] = "Successfully Saved Kolping Society data";
                    return RedirectToAction("ShowKolpingSociety");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    TempData["Message"] = "Error in Saving Data";
                    return View("CreateKolpingSociety", KolpingSociety);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = ex.Message;
                TempData["Message"] = ex.Message;
                return View("CreateKolpingSociety", KolpingSociety);
            }
        }
        public ActionResult DeleteKolpingSociety(int Id)
        {
            try
            {
                int result = DashBoardPages.DeleteKolpingSociety(Id);
                if (result != 0)
                {
                    return Json(new { Success = true, message = "Successfully Deleted" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Success = false, message = "Something Went Wrong!" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ShowKolpingSociety()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetKolpingSocietyRecordsBy(string churchName, string PersonName, string Zone, string Designation, string GroupName, string Contact, string Category, string Working, string Office, string Id = null)
        {
            try
            {
                List<KolpingSociety> familyModelList = GettKolpingSociety(churchName, PersonName, Zone, Designation ,GroupName,Contact,Category,Working,Office,Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<KolpingSociety>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<KolpingSociety> GettKolpingSociety(string churchName, string PersonName, string Zone, string Designation, string GroupName, string Contact, string Category, string Working, string Office, string Id = null)
        {
            List<KolpingSociety> familyModelList = DashBoardPages.GetAllRecordsDetails10(churchName, PersonName, GroupName, Zone, Contact, Designation, Category, Working, Office, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<KolpingSociety>();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ValdiateUser(string userName, string password, string chruchName)
        {
            try
            {
                HttpCookie cookieName = new HttpCookie("Userid");
                cookieName.Value = userName;
                Response.Cookies.Add(cookieName);
                int result = LoginBL.ValidateUser(userName, password, chruchName);

                return Json(new { message = result });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Login Data" });
            }
        }

        [HttpGet]
        public ActionResult Logout()
        {
            if (Request.Cookies["Userid"] != null)
            {
                var cookie = new HttpCookie("Userid")
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(cookie);
            }
            return RedirectToAction("Login", "PSP");
        }
        [HttpPost]
        public JsonResult GetFamilyAndZoneDeatils(string churchName, string nameOfTheFamilyHead, string registrationNumber, string phoneNo, int pageNumber, int pageSize, string ZoneCode, string ZoneName, string ZonalLeader, string ContactNo, string FeastDate)
        {
            try
            {
                List<ViewFamilyAndZonalDetailsModel> familyModelList = DashBoardPages.GetFamilyAndZoneDeatils(churchName, nameOfTheFamilyHead, registrationNumber, phoneNo, Convert.ToInt32(pageNumber), Convert.ToInt32(pageSize), ZoneCode, ZoneName, ZonalLeader, ContactNo, FeastDate);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ViewFamilyAndZonalDetailsModel>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ViewCalendar()
        {
            ViewBag.Message = TempData["Message"];
            return View();
        }

        // AJAX: Get all events
        [HttpPost]

        public JsonResult GetAllCalendarEvents()
       {
            try
            {
                List<CalendarEvent> events = DashBoardPages.GetAllCalendarEvents() ?? new List<CalendarEvent>();

                var safeEvents = events.Select(e => new {
                    ID = e?.ID ?? 0,
                    CalendarName = e?.CalendarName ?? "",
                    CalendarDate = e?.CalendarDate.ToString("yyyy-MM-dd") ?? "",
                    CalendarType = e?.CalendarType ?? ""
                }).ToList();

                return Json(new { message = safeEvents }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = new List<CalendarEvent>() }, JsonRequestBehavior.AllowGet);
            }
        }


        // AJAX: Save or Update Calendar Event
        [HttpPost]
        public JsonResult SaveCalendarEvent(int ID, string CalendarName, DateTime CalendarDate, string CalendarType)
        {
            try
            {
                CalendarEvent calendar = new CalendarEvent
                {
                    ID = ID,
                    CalendarName = CalendarName,
                    CalendarDate = CalendarDate,
                    CalendarType = CalendarType
                };

                int result = calendar.ID == 0
                    ? DashBoardPages.AddCalendarEvent(calendar)
                    : DashBoardPages.UpdateCalendarEvent(calendar);

                if (result > 0)
                    return Json(new { Success = true, message = "Saved Successfully" });
                else
                    return Json(new { Success = false, message = "Error Saving" });
            }
            catch
            {
                return Json(new { Success = false, message = "Something Went Wrong!" });
            }
        }

        // AJAX: Get Event by ID
        [HttpPost]
        public JsonResult GetCalendarEventByID(int Id)
        {
            try
            {
                CalendarEvent calendar = DashBoardPages.GetCalendarEventByID(Id);
                return Json(new { message = calendar });
            }
            catch
            {
                return Json(new { message = new CalendarEvent() });
            }
        }

        // AJAX: Delete Calendar Event
        [HttpPost]
        public JsonResult DeleteCalendarEvent(int Id)
        {
            try
            {
                int result = DashBoardPages.DeleteCalendarEvent(Id);
                if (result > 0)
                    return Json(new { Success = true, message = "Successfully Deleted" });
                else
                    return Json(new { Success = false, message = "Error Deleting" });
            }
            catch
            {
                return Json(new { Success = false, message = "Something Went Wrong!" });
            }
        }
        public ActionResult CalendarVisual()
        {
            return View();
        }
        public ActionResult AddHistory()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllHistory()
        {
            var list = DashBoardPages.GetAllHistory();
            return Json(new { message = list });
        }

        [HttpPost]
        public JsonResult GetHistoryByID(int Id)
        {
            var data = DashBoardPages.GetHistoryByID(Id);
            return Json(new { message = data });
        }

        [HttpPost]
        public JsonResult SaveHistory(HistoryModel model)
        {
            try
            {
                // IMAGE UPLOAD
                if (Request.Files["ImageFile"] != null && Request.Files["ImageFile"].ContentLength > 0)
                {
                    var file = Request.Files["ImageFile"];
                    string fileName = Path.GetFileName(file.FileName);
                    string path = Server.MapPath("~/img/" + fileName);

                    if (System.IO.File.Exists(path))
                        fileName = Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.Now.Ticks + Path.GetExtension(file.FileName);

                    file.SaveAs(Server.MapPath("~/img/" + fileName));
                    model.Image = fileName;
                }
                else
                {
                    model.Image = model.OldImage; // keep old
                }

                // DOCUMENT UPLOAD
                if (Request.Files["DocumentFile"] != null && Request.Files["DocumentFile"].ContentLength > 0)
                {
                    var file = Request.Files["DocumentFile"];
                    string fileName = Path.GetFileName(file.FileName);
                    string path = Server.MapPath("~/Upload/" + fileName);

                    if (System.IO.File.Exists(path))
                        fileName = Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.Now.Ticks + Path.GetExtension(file.FileName);

                    file.SaveAs(Server.MapPath("~/Upload/" + fileName));
                    model.Document = fileName;
                }
                else
                {
                    model.Document = model.OldDocument;
                }

                int res = model.ID == 0 ? DashBoardPages.AddHistory(model) : DashBoardPages.UpdateHistory(model);
                return Json(new { Success = res > 0, message = res > 0 ? "Saved Successfully" : "Error Saving" });
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteHistory(int Id)
        {
            int res = DashBoardPages.DeleteHistory(Id);
            return Json(new { Success = res > 0, message = res > 0 ? "Deleted Successfully" : "Error Deleting" });
        }
    }
}