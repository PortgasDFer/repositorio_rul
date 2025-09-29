using SegCobranzaLTE.Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using SegCobranzaLTE.Models;

namespace SegCobranzaLTE.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            try
            {
                return View();
            }
            catch (Exception exc)
            {
                throw;
            }
            
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
        
        public ActionResult Consultas()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        
        [HttpGet]
        public JsonResult obtenerConsulta()
        {
            try
            {
                List < resp_SP_SEL_CONSULTASCOBRANZA >  result = clsSegCobranza.SP_SEL_CONSULTASCOBRANZA(
                    Convert.ToDateTime("01/01/2025"),
                    Convert.ToDateTime("31/12/2025")
                ) ?? throw new Exception("Sin información para mostrar.");

                // Si quieres regresar JSON:
                return Json(result, JsonRequestBehavior.AllowGet);

               
            }
            catch (Exception ex)
            {
                Response.StatusCode = 400; // BadRequest manual
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



    }
}