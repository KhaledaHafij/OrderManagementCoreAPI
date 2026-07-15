using System.ComponentModel.DataAnnotations;

namespace OrderManagementCoreAPI.Models
{
    public class OrderMaster
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;
        public bool IsDelivered { get; set; } = false;


        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}