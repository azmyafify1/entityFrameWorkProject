using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.P02_SalesDatabase.Model
{
    internal class Product
    {
        public int ProductId { get; set; }

        [Unicode(true)]
        [MaxLength(50)]
        public string Name { get; set; }
        public double Quantity { get; set; }
        public decimal Price { get; set; }
        public List<Sale> sales { get; set; }
    }
}
