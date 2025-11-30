using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList.Mvc;

namespace _24DH110167_MyStore.Models.ViewModel
{
    public class ProductSearchVM
    {
        //Tiêu trí đễ search the tê, mô tả sản phẩm
        //hoặc loại sản phẩm
        public string SearchTerm { get; set; }

        //Các tiêu chí để search theo giá
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // thứ tự sắp xếp
        public string SortOrder { get; set; }   

        //các thuộc tính hỗ trợ phân trang
        public int PageNumber { get; set; } // trang hiện tại   
        public int PageSize { get; set; } = 10;// số sản phẩm trên mỗi trang

        //danh sách sản phẩm đã phân trang
        public PagedList.IPagedList<Product> Products { get; set; }

        //danh sách sản phẩm thỏa đều kiện tìm kiếm
        // public List<Product> Products { get; set; }
    }
}