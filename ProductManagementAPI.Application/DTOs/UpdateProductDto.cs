using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagementAPI.Application.DTOs
{
    public class UpdateProductDto
    {
        public string ProductName { get; set; }

        public string CreatedBy { get; set; }
    }
}
