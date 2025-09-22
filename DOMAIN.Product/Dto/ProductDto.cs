using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCT.Domain.Dto
{
    public class ProductDto
    {
        public string ProductName { get; set; }
        public decimal ProductPrize { get; set; }
        public int ProductQuantity { get; set; }
    }
}
