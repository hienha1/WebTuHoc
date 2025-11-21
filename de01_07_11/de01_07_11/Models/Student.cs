using System.ComponentModel.DataAnnotations;

namespace de01_07_11.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Yêu cầu nhập đầy đủ họ tên")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Tên phải có độ dài từ {2} đến {1} ký tự")]
        public string? Name { get; set; }
        [Required(ErrorMessage ="Email bắt buộc phải được nhập!")]
        [RegularExpression(@"^[\w\.-]+@gmail\.com$",
        ErrorMessage = "Địa chỉ Email phải có đuôi @gmail.com.")]
        public string? Email { get; set; }
        [Required(ErrorMessage ="Yêu cầu phải nhập mật khẩu")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$", ErrorMessage = "Mật khẩu phải từ {1} ký tự trở lên")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        [Required(ErrorMessage ="Yêu càu chọn ngành học")]
        public Branch? Branch { get; set; }
        [Required(ErrorMessage ="Yêu cầu chọn giới tính")]
        public Gender? Gender { get; set; }
        public bool IsRegular { get; set; }
        [DataType(DataType.MultilineText)]
        [Required(ErrorMessage ="Yêu cầu nhập địa chỉ")]
        public string? Address { get; set; }
        [Range(typeof(DateTime), "1/1/1990", "12/31/2005", ErrorMessage = "Ngày tháng năm sinh phải từ 01/01/1990 đến 12/31/2005")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage ="Yêu cầu nhập ngày tháng năm sinh")]
        public DateTime DateOfBirth { get; set; }
        [Required]
        [Range(0.0, 10.0, ErrorMessage ="Điểm phải từ {1} đến {2}")]
        public float grade { get; set; }
    }
}
