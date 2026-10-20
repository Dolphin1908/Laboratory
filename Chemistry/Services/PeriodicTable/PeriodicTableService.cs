using Chemistry.Features.PeriodicTable.Models;
using Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Services.PeriodicTable
{
    public class PeriodicTableService : IPeriodicTableService
    {
        private readonly IDataRepository<ElementModel> _repository;

        public PeriodicTableService(
            [FromKeyedServices("ChemDb")] IDataRepository<ElementModel> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ElementModel>> GetPeriodicTableAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
