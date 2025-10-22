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
    public class Cart
    {
        [Key]
        public int Cart_ID { get; set; }
        public int Customer_Id { get; set; }
        [ForeignKey("Customer_Id")]
        public My_User? _My_User { get; set; }

    }
}
