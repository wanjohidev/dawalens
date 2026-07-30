using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dawalens.Data;
using dawalens.Interfaces;
using dawalens.Models;
using Microsoft.EntityFrameworkCore;

namespace dawalens.Repositories
{
    public class CacheRepository : ICacheInterface
    {
        // DI
        private readonly AppDbContext _context;
        public CacheRepository(AppDbContext context)
        {
            _context = context;
        }

        // Implementing Interface
        public async Task<CachedDrugLabel?> GetFromCacheAsync(string drugName)
        {
            return await _context.CachedDrugLabels
                                    .FirstOrDefaultAsync(d => d.GenericName.ToLower() == drugName.ToLower());
        }

        public async Task<CachedDrugLabel> SaveToCacheAsync(CachedDrugLabel drugToCache)
        {
            // preventing dupllicate entries
            var existing = await GetFromCacheAsync(drugToCache.GenericName);

            if (existing == null)
            {
                await _context.CachedDrugLabels.AddAsync(drugToCache);
            }
            else
            {
                existing.GenericName = drugToCache.GenericName;
                existing.Manufacturer = drugToCache.Manufacturer;

                existing.Purpose = drugToCache.Purpose;
                existing.ActiveIngredient = drugToCache.ActiveIngredient;
                existing.IndicationsAndUsage = drugToCache.IndicationsAndUsage;
                existing.DosageAndAdministration = drugToCache.DosageAndAdministration;
                existing.StorageAndHandling = drugToCache.StorageAndHandling;

                existing.WhenUsing = drugToCache.WhenUsing;
                existing.AskDoctor = drugToCache.AskDoctor;
                existing.Warnings = drugToCache.Warnings;

                existing.PregnancyOrBreastFeeding = drugToCache.PregnancyOrBreastFeeding;
                existing.DoNotUse = drugToCache.DoNotUse;
                existing.StopUse = drugToCache.StopUse;
            }
            
            await _context.SaveChangesAsync();

           return drugToCache;
        }
    }
}