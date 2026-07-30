using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dawalens.Models;

namespace dawalens.Interfaces
{
    public interface ICacheInterface
    {
        Task<CachedDrugLabel?> GetFromCacheAsync(string drugName);

        Task<CachedDrugLabel> SaveToCacheAsync(CachedDrugLabel drugToCache);
    }
}