using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseApp.Application.DTOs
{
    public class ConversionResponse
    {
        public double OriginalValue { get; set; }

        public string FromUnit { get; set; }

        public string ToUnit { get; set; }

        public double ConvertedValue { get; set; }
    }
}
