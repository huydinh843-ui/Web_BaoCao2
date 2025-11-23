using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _24DH110167_MyStore.Models.ViewModel
{
    public class LoginVM
    {
        // Tên đăng nhập
        [Required]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; }

        // Mật khẩu
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }
    }

}