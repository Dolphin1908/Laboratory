using Chemistry.Features.PeriodicTable.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.PeriodicTable.Interfaces
{
    public interface IPeriodicTableProvider
    {
        public Task<IEnumerable<ElementModel>> GetAllElementsAsync();
        public Task<ElementModel?> GetElementByAtomicNumberAsync(int atomicNumber);
    }
}
