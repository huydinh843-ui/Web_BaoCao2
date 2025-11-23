using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList.Mvc;
using System.ComponentModel.DataAnnotations;

namespace _24DH110167_MyStore.Models.ViewModel
{
    public class HomeProductVM
    {
        //Tiêu trí đễ search the tê, mô tả sản phẩm
        //hoặc loại sản phẩm
        public string SearchTerm { get; set; }

        //các thuộc tính hỗ trợ phân trang
        public int PageNumber { get; set; } // trang hiện tại   
        public int PageSize { get; set; } = 10;// số sản phẩm trên mỗi trang

        //danh sách sản phẩm nổi bật
        public PagedList.IPagedList<Product> FeaturedProducts { get; set; }
        //public List<Product> FeaturedProducts { get; set; }

        //danh sách sản phẩm mới đã phân trang
        //public PagedList.IPagedList<Product> NewProducts { get; set; }

    }
}