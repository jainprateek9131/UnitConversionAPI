using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseApp.Domain.Interfaces
{
    public interface IConversionRepository
    {
        double Convert(
            string fromUnit,
            string toUnit,
            double value);
    }
}
