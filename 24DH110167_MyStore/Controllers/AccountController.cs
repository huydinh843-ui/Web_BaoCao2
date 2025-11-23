using _24DH110167_MyStore.Models;
using _24DH110167_MyStore.Models.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace _24DH112135_MyStore.Controllers
{
    public class AccountController : Controller
    {
        private VFsStoreEntities db = new VFsStoreEntities();

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }
        //POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                //kiểm tra tên đăng nhập đã tồn tại chưa
                var existingUser = db.Users.SingleOrDefault(u => u.Username == model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại:");
                    return View(model);
                }

                //Nếu chưa tồn tại thì tạo bản ghi thông tin tài khoản trong bảng User
                var user = new _24DH110167_MyStore.Models.User
                {
                    Username = model.Username,
                    Password = model.Password,//nên mã hóa mật khẩu trước khi lưu
                    UserRole = "C"
                };
                db.Users.Add(user);
                //và tạo bản ghi thông tin khách hàng trong Customer
                var customer = new _24DH110167_MyStore.Models.Customer
                {
                    CustomerName = model.CustomerName,
                    CustomerEmail = model.CustomerEmail,
                    CustomerPhone = model.CustomerPhone,
                    CustomerAddress = model.CustomerAddress,
                    Username = model.Username,
                };
                db.Customers.Add(customer);
                //lưu thông tin tài khoản và thông tin khách hàng vào CSDL
                db.SaveChanges();
                


                return RedirectToAction("Login", "Account");
            }
            return View(model);
        }

        //GET: Account/Login
        public ActionResult Login()
        { return View(); }
        //POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.SingleOrDefault(u => u.Username == model.Username
                    && u.Password == model.Password
                    && u.UserRole == "C");
                if (user != null)
                {
                    //Lưu trạng thái đăng nhập vào session
                    Session["Username"] = user.Username;
                    Session["UserRole"] = user.UserRole;

                    //Lưu thông tin xác thực người dùng vào cookie
                    FormsAuthentication.SetAuthCookie(user.Username, false);

                    return RedirectToAction("Index", "Home");
                }
                else { ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng."); }
            }
            return View(model);
        }

        public ActionResult Profile()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            string username = Session["Username"].ToString();

            var customer = db.Customers.SingleOrDefault(c => c.Username == username);

            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(customer);
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}