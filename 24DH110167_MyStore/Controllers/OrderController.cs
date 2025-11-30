using _24DH110167_MyStore.Models;
using _24DH110167_MyStore.Models.ViewModel;
using Antlr.Runtime.Misc;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static System.Collections.Specialized.BitVector32;

namespace _24DH110167_MyStore.Controllers
{
    public class OrderController : Controller
    {
       private VFsStoreEntities db = new VFsStoreEntities();

        public ActionResult Index()
        {
            return View();
        }
            // GET: Order/Checkout
            [Authorize]
        public ActionResult Checkout()
        {

            // Kiểm tra giỏ hàng trong session.
            // Nếu giỏ hàng không có sản phẩm thì chuyển hướng về trang chủ
            var cart = Session["Cart"] as Cart;
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            // Bắt buộc người dùng đăng nhập, nếu chưa chuyển hướng tới trang đăng nhập
            var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }



            // Lấy thông tin khách hàng từ CSDL, nếu chưa chuyển hướng tới trang đăng nhập
            // Nếu có rồi thì lấy địa chỉ của khách hàng và gán vào ShippingAddress của CheckoutVM
            var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);
            if(customer == null) { return RedirectToAction("Login", "Account"); } 

            var model = new CheckoutVM /*Tạo dữ liệu hiển thị cho Checkout*/
            {
                CartItems = cart.Items.ToList(), // Danh sách các sản phẩm trong giỏ hàng
                TotalAmount = cart.Items.Sum(item => item.TotalPrice), // Tổng giá trị các mặt hàng trong giỏ
                OrderDate = DateTime.Now, // Ngày đặt hàng là ngày hiện tại
                ShippingAddress = customer.CustomerAddress, // Lấy địa chỉ mặc định từ bảng Customer
                CustomerID = customer.CustomerID, // Lấy mã khách hàng từ bảng Customer
                Username = customer.Username, // Lấy tên đăng nhập từ bảng Customer
            };
            return View(model);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Checkout(CheckoutVM model)
        {
            if (ModelState.IsValid)
            {
                var cart = Session["Cart"] as Cart;
                //Nếu giỏ hàng rồng sẽ điều hướng tới Home
                if (cart == null || !cart.Items.Any()) { return RedirectToAction("Index", "Home"); }

                //Nếu người dùng chưa đăng nhập sẽ hướng tới Login
                var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
                if (user == null) { return RedirectToAction("Login", "Account"); }

                //Nếu khách hàng không khớp với tên đăng nhập sẽ điều hướng tới trang Login
                var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);
                if (customer == null) { return RedirectToAction("Login", "Account"); }

                //Nếu người dùng chọn thanh toán bằng PayPal, điều hướng tới trang PaymentWithPaypal
               // if (model.PaymentMethod == "Paypal") { return RedirectToAction("PaymentWithPaypal", "PayPal", model); }

                //Thiết lập PaymentStatus dựa trên PaymentMethod
                string paymentStatus = "Chưa thanh toán";
                switch (model.PaymentMethod)
                {
                    case "Tiền mặt": paymentStatus = "Tiền mặt"; break;
                    case "Paypal": paymentStatus = "Thanh toán paypal!"; break;
                    case "Mua trước trả sau": paymentStatus = "Trả góp"; break;
                    default: paymentStatus = "Chưa thanh toán!"; break;
                }

                //Tạo đơn hàng và chi tiết đơn hàng liên quan
                var order = new Order
                {
                    CustomerID = customer.CustomerID,
                    OrderDate = model.OrderDate,
                    TotalAmount = cart.Items.Sum(item => item.TotalPrice),
                    PaymentStatus = paymentStatus,
                    PaymentMethod = model.PaymentMethod,
                    ShippingMethod = model.ShippingMethod,
                    ShippingAddress = model.ShippingAddress,
                    AddressDelivery = model.ShippingAddress,
                    OrderDetails = cart.Items.Select(item => new OrderDetail
                    {
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    }).ToList()
                };

                //Lưu đơn hàng vào CSDL
                db.Orders.Add(order);
                db.SaveChanges();

                //Xóa giỏ hàng sau khi đặt hàng thành công
                Session["Cart"] = null;

                //Điều hướng tới trang xác nhận đơn hàng
                return RedirectToAction("OrderSuccess", new { id = order.OrderID });
            }
            return View(model);
        }

        public ActionResult OrderSuccess(int? id)// để tránh lỗi null
        {

            if (id == null || id == 0)
                return RedirectToAction("Index", "Home"); // hoặc trang lỗi

            // Lấy đơn hàng và chi tiết
            var order = db.Orders.Include("OrderDetails.Product") // load luôn Product
                                 .SingleOrDefault(o => o.OrderID == id);
            if (order == null)
                return HttpNotFound();

            return View(order); // truyền Order sang View
        }
    }
}