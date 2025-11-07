using System;
using System.ComponentModel.DataAnnotations;

namespace LuyenTapLTW.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [Display(Name = "Họ tên")]
        public string Name { get; set; }

        [Display(Name = "Email"), EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [Display(Name = "Ngành")]
        public Branch Branch { get; set; }

        [Display(Name = "Giới tính")]
        public Gender Gender { get; set; }

        [Display(Name = "Chính quy?")]
        public bool IsRegular { get; set; }

        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }

        [Display(Name = "Ngày sinh"), DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
    }
}
