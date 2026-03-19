using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tuan_3.Models
{
    // Model sản phẩm
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Giá chỉ được nhập số")]
        public decimal Price { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        // Navigation property đến Category
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        // Ảnh đại diện sản phẩm
        [Display(Name = "Ảnh đại diện")]
        public string? ImageUrl { get; set; }

        // Danh sách ảnh phụ (quan hệ 1-N với ProductImage)
        public List<ProductImage>? ProductImages { get; set; }
    }
}
