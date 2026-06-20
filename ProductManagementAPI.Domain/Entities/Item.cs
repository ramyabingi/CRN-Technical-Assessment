using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace ProductManagementAPI.Domain.Entities
{
    [Index(nameof(ProductId))]
    public class Item
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }

        public Product Product { get; set; }
    }
}
