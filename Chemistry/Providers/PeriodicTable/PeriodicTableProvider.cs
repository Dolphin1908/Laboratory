using Chemistry.Features.PeriodicTable.Interfaces;
using Chemistry.Features.PeriodicTable.Models;
using Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Providers.PeriodicTable
{
    public class PeriodicTableProvider : IPeriodicTableProvider
    {
        private readonly IDataRepository<ElementModel> _repo;

        public PeriodicTableProvider([FromKeyedServices("ChemDb")] IDataRepository<ElementModel> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ElementModel>> GetAllElementsAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<ElementModel?> GetElementByAtomicNumberAsync(int atomicNumber)
        {
            return await _repo.FindOneAsync(e => e.AtomicNumber == atomicNumber);
        }
    }
}
