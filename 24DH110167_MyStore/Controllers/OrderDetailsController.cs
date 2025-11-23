using _24DH110167_MyStore.Models;
using _24DH110167_MyStore.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace _24DH110167_MyStore.Controllers
{
    public class OrderDetailsController : Controller
    {
        private VFsStoreEntities db = new VFsStoreEntities();

        // GET: OrderDetails
        public ActionResult OrderHistory()
        {
            // Kiểm tra đăng nhập
            var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tìm khách hàng tương ứng
            var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy danh sách OrderDetails theo Order của chính khách hàng đó
            var orderDetails = db.OrderDetails
                                 .Include(o => o.Order)
                                 .Include(o => o.Product)
                                 .Where(o => o.Order.CustomerID == customer.CustomerID) // 🔥 quan trọng
                                 .ToList();

            return View(orderDetails);
        }
        // GET: OrderDetails/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            OrderDetail orderDetail = db.OrderDetails.Find(id);
            if (orderDetail == null)
            {
                return HttpNotFound();
            }
            return View(orderDetail);
        }

       
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
