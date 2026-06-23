using BOBKOV.Domain.Entities;

namespace BOBKOV.Domain.Models
{
    public class CartItem
    {
        public Dish Item { get; set; }
        public int Qty { get; set; }
    }
}
