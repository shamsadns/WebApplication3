using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class InsertDBController : Controller
    {
        DemoMvcEntities dobj = new DemoMvcEntities();
        // GET: InsertDB
        public ActionResult Insert_Load()
        {
            //Dropdown
            List<stclass> selst = new List<stclass>
            {
                new stclass{stid=1,stname="Kerala"},
                new stclass{stid=2,stname="Goa"},
                new stclass{stid=3,stname="Tamil Nadu"}
            };
            ViewBag.Selstates = new SelectList(selst, "stid", "stname");
            return View();
        }
    }
}