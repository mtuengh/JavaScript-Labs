using System.ComponentModel.DataAnnotations;

namespace MSSV_HoVaTen.Models;

public class ShippingDetail
{
    public int ID { get; set; }

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    public string Name { get; set; }

    [Display(Name = "Địa chỉ")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
    public string Address { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; }

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string Mobile { get; set; }

    [Display(Name = "Ngày giao")]
    [DataType(DataType.Date)]
    [DisplayFormat(
        DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }
}