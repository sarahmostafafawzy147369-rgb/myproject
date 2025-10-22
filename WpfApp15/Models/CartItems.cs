using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp15.Models;

namespace WpfApp15.Models
{
    public class CartItems
    {
        [Key]
        public int CartItemsID { get; set; }
        public int CartId { get; set; }
        [ForeignKey("CartId")]
        public Cart _Cart { get; set; }
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product _Product { get; set; }
        public int amount { get; set; }


    }
}
