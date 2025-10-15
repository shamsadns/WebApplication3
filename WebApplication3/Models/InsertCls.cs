using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication3.Models
{
    public class stclass
    {
        public int stid { set; get; }
        public string stname { set; get; }
    }
    public class CheckBoxListHelper
    {
        public string value { set; get; }
        public string text { set; get; }
        public bool Ischecked { set; get; }
    }
    public class InsertCls
    {
        public int stid { set; get; }
        public string stname { set; get; }
        public List<CheckBoxListHelper> MyFavQual { set; get; }
        public string[] selectedqual { set; get; }
        [Required(ErrorMessage ="Enter your name")]
        public string name { set; get; }
        [Range(18,50,ErrorMessage ="Enter your age")]
        public int age { set; get; }
        [Required(ErrorMessage ="Enter your Address")]
        public string address { set; get; }
        [EmailAddress(ErrorMessage ="Enter you valid email id")]
        public string email { set; get; }
        public string photo { set; get; }
        public string gend { set; get; }
        public string state { set; get; }
        public string qual { set; get; }
        public string una { set; get; }
        public string pwd { set; get; }
        [Compare("pwd",ErrorMessage ="Incorrect password")]
        public string cpassword { set; get; }
        public string msg { set; get; }
    }
}