using _24DH110167_MyStore.Models.ViewModel;
using _24DH110167_MyStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;


namespace _24DH110167_MyStore.Controllers
{
    public class CartController : Controller
    {
        //private readonly ApplicationDbContext db = new ApplicationDbContext();
        private VFsStoreEntities db = new VFsStoreEntities(); // Ví dụ nếu dùng MyStoreEntities

        // Hàm lấy dịch vụ giỏ hàng (CartService)
        private CartService GetCartService()
        {
            return new CartService(Session);
        }

        // Hiển thị giỏ hàng
        public ActionResult Index()
        {
            var cart = GetCartService().GetCart();
            return View(cart);
        }

        //Hiển thị giỏ hàng đã được gom nhóm sản phẩm theo danh mục
        public ActionResult Index2(int? page)
        {

            var cart = GetCartService().GetCart();
            var productst = db.Products.ToList();
            var similarProducts = new List<Product>();

            if (cart.Items != null && cart.Items.Any())
            {
                similarProducts = productst.Where(p => cart.Items.Any(ci => ci.Category == p.Category.CategoryName) && !cart.Items.Any(ci => ci.ProductID == p.ProductID)).ToList();
            }
            //Đoạn code liên quan đến phân trang 
            //Lấy số trang hiện tại (Mặc định là trang 1 nếu không có giá trị)
            int pageNumber = page ?? 1;
            int pageSize = cart.PageSize; //Số sản phẩm mỗi trang 
            

            cart.SimilarProducts = similarProducts.OrderBy(p => p.ProductID).ToPagedList(pageNumber, pageSize);
            return View(cart);
        }

       
        // Thêm sản phẩm vào giỏ

        public ActionResult AddToCart(int productId, int quantity, string action)
        {
            var product = db.Products.Find(productId);

            if (product != null)
            {
                var cart = GetCartService().GetCart();
                var category = product.Category?.CategoryName ?? "Khác";

                cart.AddItem(productId, product.ProductImage, product.ProductName, product.ProductPrice, quantity, category);
            }
            // 2. Nếu nhấn "Mua hàng" → redirect Checkout
            if (action == "add")
            {
                return RedirectToAction("Checkout", "Order");
            }
            if (action == "buy")
                return RedirectToAction("Index2", "Cart");

            return RedirectToAction("ProductDetails", new { id = productId });
        }

        // Xóa sản phẩm khỏi giỏ
        public ActionResult RemoveFromCart(int id)
        {
            var cartService = GetCartService();
            cartService.GetCart().RemoveItem(id);

            return RedirectToAction("Index2");
        }

        // Làm trống giỏ hàng
        public ActionResult ClearCart()
        {
            GetCartService().ClearCart();
            return RedirectToAction("Index2");
        }

        // Cập nhật số lượng sản phẩm
       
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cartService = GetCartService();
            cartService.GetCart().UpdateQuantity(id, quantity);

            return RedirectToAction("Index2");
        }
        // Lấy số lượng sản phẩm trong giỏ hàng (dưới dạng JSON)
        public ActionResult CartCount()
        {
            var cart = Session["Cart"] as Cart;

            int count = 0;
            if (cart != null)
            {
                count = cart.Items.Sum(x => x.Quantity);
            }

            return Json(new { count = count }, JsonRequestBehavior.AllowGet);
        }
    }
}