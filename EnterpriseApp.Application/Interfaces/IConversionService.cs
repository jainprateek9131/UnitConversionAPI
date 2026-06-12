using EnterpriseApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseApp.Application.Interfaces
{
    public interface IConversionService
    {
        Task<ConversionResponse> ConvertAsync(
            ConversionRequest request);
    }
}
