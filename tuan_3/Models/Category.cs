using System.ComponentModel.DataAnnotations;

namespace tuan_3.Models
{
    // Model danh mục sản phẩm
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên danh mục không được vượt quá 50 ký tự")]
        public string Name { get; set; } = string.Empty;

        // Navigation property: danh sách sản phẩm thuộc danh mục này
        public List<Product>? Products { get; set; }
    }
}
