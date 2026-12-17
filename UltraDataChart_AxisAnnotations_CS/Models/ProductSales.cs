using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UltraDataChart_AxisAnnotations_CS.Models
{
    public class ProductSales : List<Field>
    {
        public ProductSales()
        {
            this.Add(new Field { Month = "1月", Value = 340 });
            this.Add(new Field { Month = "2月", Value = 200 });
            this.Add(new Field { Month = "3月", Value = 570 });
            this.Add(new Field { Month = "4月", Value = 410 });
            this.Add(new Field { Month = "5月", Value = 670 });
            this.Add(new Field { Month = "6月", Value = 290 });
            this.Add(new Field { Month = "7月", Value = 310 });
        }
    }
}
