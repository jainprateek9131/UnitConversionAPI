using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseApp.Application.DTOs
{
    public class ConversionRequest
    {
        public string FromUnit { get; set; }

        public string ToUnit { get; set; }

        public double Value { get; set; }
    }
}
