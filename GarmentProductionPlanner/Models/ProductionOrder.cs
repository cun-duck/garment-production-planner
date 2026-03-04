using System.ComponentModel.DataAnnotations;

namespace GarmentProductionPlanner.Models
{
    public class ProductionOrder
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nomor Order")]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nama Klien")]
        public string ClientName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Jenis Produk")]
        public string ProductType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Jenis Kain")]
        public string FabricType { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Jumlah harus lebih besar dari 0")]
        [Display(Name = "Jumlah (Qty)")]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Tenggat Waktu")]
        public DateTime Deadline { get; set; }

        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Pending";

        // AI Estimation Fields (Recommendation Only)
        [Display(Name = "Estimasi Durasi (Hari)")]
        public int? EstimatedProductionDays { get; set; }

        [Display(Name = "Level Risiko")]
        public string? RiskLevel { get; set; }

        [Display(Name = "Catatan AI")]
        public string? AiNotes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
