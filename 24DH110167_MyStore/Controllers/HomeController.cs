using _24DH110167_MyStore.Models;
using _24DH110167_MyStore.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using System.Data.Entity;

namespace _24DH110167_MyStore.Controllers
{
    public class HomeController : Controller
    {
        private VFsStoreEntities db = new VFsStoreEntities();
        public ActionResult Index(string SearchTerm, int? page)
        {
            db.Database.CommandTimeout = 180;
            var model = new HomeProductVM();
            var products = db.Products.AsQueryable();
            if (!string.IsNullOrEmpty(SearchTerm))
            {//Search dựa theo từ khóa
                model.SearchTerm = SearchTerm;
                products = products.Where(p =>
                p.ProductName.Contains(SearchTerm) ||
                p.ProductDecription.Contains(SearchTerm) ||
                p.Category.CategoryName.Contains(SearchTerm));
            }

            //Đoạn code liên quan đến phân trang
            //Lấy số trang hiện tại (mặc định là trang 1 nếu không có giá trị)
            int PageNumber = page ?? 1;
            int PageSize = 6;//số sản phẩm trên mỗi trang   

            //Lấy top 10, sản phẩm bán chạy nhất
            model.FeaturedProducts = products.OrderBy(p => p.OrderDetails.Count()).Take(10).ToPagedList(PageNumber, PageSize);
            ////Lấy 20 sản phẩm bán ế nhất
            //model.NewProducts = products.OrderBy(p => p.OrderDetails.Count()).Take(20).ToPagedList(PageNumber, PageSize);
            return View(model);
        }      

        // GET: Home/ProductDetails/5
        public ActionResult ProductDetails(int? id, int? quantity, int? page)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            Product pro = db.Products.Find(id);
            if (pro == null)
            {
                return HttpNotFound();
            }

            //lấy tất cả các sản phẩm cùng danh mục
            var products = db.Products.Where(p => p.CategoryID == pro.CategoryID && p.ProductID != pro.ProductID).AsQueryable();
            ProductDetailsVM model = new ProductDetailsVM();

            //Đoạn code liên quân đến phân trang
            //Lấy số trang hiện tại (Mặc định là trang 1 nếu không có giá trị )
            int PageNumber = page ?? 1;
            int PageSize = model.PageSize;//số sản phẩm mỗi trang
            model.product = pro;
            model.RelatedProducts = products.OrderBy(p => p.ProductID).Take(8).ToPagedList(PageNumber, PageSize);
            model.TopProducts = products.OrderByDescending(p => p.OrderDetails.Count()).Take(8).ToPagedList(PageNumber, PageSize);

            if (quantity.HasValue)
            {
                model.quantity = quantity.Value;
            }
            return View(model);

        }

         public ActionResult About()
        {
            

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

    }
}