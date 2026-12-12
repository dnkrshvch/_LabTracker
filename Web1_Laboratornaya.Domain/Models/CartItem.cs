using Web1_Laboratornaya.Domain.Entities;

namespace Web1_Laboratornaya.Domain.Models
{
    public class CartItem
    {
        public Dish Item { get; set; }
        public int Qty { get; set; }
    }
}