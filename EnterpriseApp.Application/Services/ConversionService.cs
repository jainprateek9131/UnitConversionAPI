using EnterpriseApp.Application.DTOs;
using EnterpriseApp.Application.Interfaces;
using EnterpriseApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseApp.Application.Services
{
    public class ConversionService
        : IConversionService
    {
        private readonly IConversionRepository _repository;

        public ConversionService(
            IConversionRepository repository)
        {
            _repository = repository;
        }

        public async Task<ConversionResponse> ConvertAsync(
            ConversionRequest request)
        {
            var result = _repository.Convert(
                request.FromUnit,
                request.ToUnit,
                request.Value);

            return await Task.FromResult(
                new ConversionResponse
                {
                    OriginalValue = request.Value,
                    FromUnit = request.FromUnit,
                    ToUnit = request.ToUnit,
                    ConvertedValue = Math.Round(result, 2)
                });
        }
    }
}
