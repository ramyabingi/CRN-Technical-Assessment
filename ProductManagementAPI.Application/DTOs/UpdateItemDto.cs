using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagementAPI.Application.DTOs
{
    public class UpdateItemDto
    {
        public string ItemName { get; set; }

        public int Quantity { get; set; }
    }
}
