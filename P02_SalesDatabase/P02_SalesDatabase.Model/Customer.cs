using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.P02_SalesDatabase.Model
{
    internal class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Unicode(true)]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        public List<Sale> sales { get; set; }

    }
}
