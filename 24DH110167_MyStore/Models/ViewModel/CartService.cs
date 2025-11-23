using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH110167_MyStore.Models.ViewModel
{
    public class CartService
    {
        private readonly HttpSessionStateBase session;

        public CartService(HttpSessionStateBase session)
        {
            this.session = session;
        }

        // Lấy giỏ hàng hiện tại (Đảm bảo luôn trả về một Cart)
        public Cart GetCart()
        {
            var cart = (Cart)session["Cart"];

            if (cart == null)
            {
                cart = new Cart();
                session["Cart"] = cart;
            }

            return cart;
        }


        // Xóa toàn bộ giỏ hàng khỏi Session
        public void ClearCart()
        {
            session["Cart"] = null;
        }
    }
}