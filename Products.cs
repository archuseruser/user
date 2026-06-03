using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace WpfApp4
{
    public partial class Products
    {
        public string DiscountColor
        {
            get
            {
                if (Discount >= 15) { return "#2E8B57"; }
                else { return "white"; }
            }
            set
            {
                DiscountColor = value;
            }
        }
        public double DiscountPrice
        {
            get
            {
                if (Discount >= 0) { return (double)(Price * (1 - Discount / 100)); }
                else { return (double)Price; }
            }
            set
            {
                DiscountPrice = value;
            }
        }
        public List<string> DiscountPriceStyler
        {
            get
            {
                if (Discount > 0) { return $"red Strikethrough {DiscountPrice}".Split().ToList(); }
                else
                {
                    return $"black None".Split().ToList(); ;
                }
            }
            set
            {
                DiscountPriceStyler = value;
            }
        }
    }
}
