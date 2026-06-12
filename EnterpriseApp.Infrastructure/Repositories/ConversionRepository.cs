using EnterpriseApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseApp.Infrastructure.Repositories
{
    public class ConversionRepository
        : IConversionRepository
    {
        public double Convert(
            string fromUnit,
            string toUnit,
            double value)
        {
            fromUnit = fromUnit.ToLower();
            toUnit = toUnit.ToLower();

            // Length

            if (fromUnit == "meter" && toUnit == "feet")
                return value * 3.28084;

            if (fromUnit == "feet" && toUnit == "meter")
                return value / 3.28084;

            // Temperature

            if (fromUnit == "celsius" && toUnit == "fahrenheit")
                return (value * 9 / 5) + 32;

            if (fromUnit == "fahrenheit" && toUnit == "celsius")
                return (value - 32) * 5 / 9;

            // Weight

            if (fromUnit == "kilogram" && toUnit == "pound")
                return value * 2.20462;

            if (fromUnit == "pound" && toUnit == "kilogram")
                return value / 2.20462;

            throw new Exception(
                "Conversion not supported");
        }
    }
}
