using _24DH110167_MyStore.Models;
using _24DH110167_MyStore.Models.ViewModel;
using Antlr.Runtime.Misc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using static System.Collections.Specialized.BitVector32;

namespace _24DH110167_MyStore.Controllers
{
    public class OrderssController : Controller
    {
        private VFsStoreEntities db = new VFsStoreEntities();

        // GET: Orderss
        public ActionResult Index()
        {
            var orders = db.Orders.Include(o => o.Customer);
            return View(orders.ToList());
        }

        public ActionResult ReOrder(int id)
        {
            // 1. Lấy order theo ID
            var order = db.Orders
                            .Include("OrderDetails")
                            .Include("OrderDetails.Product")
                            .Include("OrderDetails.Product.Category")
                            .FirstOrDefault(o => o.OrderID == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            // 2. Lấy CartService từ Session
            CartService cartService = new CartService(Session);
            var cart = cartService.GetCart();

            // 3. Thêm từng sản phẩm vào giỏ hàng
            foreach (var item in order.OrderDetails)
            {
                string categoryName = item.Product.Category != null
                    ? item.Product.Category.CategoryName
                    : "Khác";

                // ⭐ Theo format AddToCart của bạn ⭐
                cart.AddItem(
                    item.ProductID,
                    item.Product.ProductImage,
                    item.Product.ProductName,
                    item.UnitPrice,      // GIÁ
                    item.Quantity,       // SỐ LƯỢNG
                    categoryName         // DANH MỤC
                );
            }

            // 4. Chuyển tới trang giỏ hàng
            return RedirectToAction("Index2", "Cart");
        }

        // GET: Orderss/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            
            return View(order);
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
