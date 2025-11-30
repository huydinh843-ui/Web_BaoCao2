using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH110167_MyStore.Models.ViewModel
{ 
    public class ProfileVM
        {
        public string Username { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }
        public string Gender { get; set; }
        public string AvatarUrl { get; set; }
        public string CoverUrl { get; set; }
    }   
}