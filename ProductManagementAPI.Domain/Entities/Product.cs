using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace ProductManagementAPI.Domain.Entities
{
    [Index(nameof(ProductName))]
    public class Product
    {
        public int Id { get; set; }

        public string ProductName { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public ICollection<Item> Items { get; set; }
            = new List<Item>();
    }
}
