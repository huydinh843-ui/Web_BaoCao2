using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24DH110167_MyStore.Areas.Admin.Controllers
{
    public class HomeeController : Controller
    {
        // GET: Admin/Home
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult _AdminLayout()
        {
            return View();
        }
    }
}