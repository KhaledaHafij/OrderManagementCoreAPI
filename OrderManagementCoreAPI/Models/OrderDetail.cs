using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OrderManagementCoreAPI.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        public string? ProductName { get; set; }

        public int Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public string? ImageUrl { get; set; }

        [ForeignKey("OrderMaster")]
        public int OrderId { get; set; }

        [JsonIgnore]
        public OrderMaster? OrderMaster { get; set; }
    }
}