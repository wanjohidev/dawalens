using dawalens.Interfaces;
using dawalens.Mapper;
using dawalens.Models;
using dawalens.Models.DTOs;

namespace dawalens.Services
{
    public class DrugService
    {
        // DI for HttpClient (How internal API communicates with external API)
        private readonly HttpClient _client;
        private readonly ICacheInterface _cacheRepo;

        public DrugService(IHttpClientFactory factory, ICacheInterface cacheRepo)
        {
            _client = factory.CreateClient();
            _cacheRepo = cacheRepo;
        }

        // Urls
        private const string DrugLabelUrl =  "https://api.fda.gov/drug/label.json";

        // Cache Expiration Logic
        private bool IsExpiredFromCache(DateTime cachedAt)
        {
            if ((DateTime.Now - cachedAt) > TimeSpan.FromDays(7))
                return true;
            return false;
        }

        // Jobs

        public async Task<DrugLabelDto?> GetDrugLabelAsync(string drugName)
        {
            // Cache Check Logic
            // 1. If hit - retrieve from cache
            var drugFromCache = await _cacheRepo.GetFromCacheAsync(drugName);

            if (drugFromCache != null && !IsExpiredFromCache(drugFromCache.CachedAt))
            {
                var mappedDrugLabel = DrugMapper.MapToDrugLabelDto(drugFromCache);
                return mappedDrugLabel;
            }
            
            // 2. If miss - retrieve from OpenFDA API
            var encodedDrugName = Uri.EscapeDataString(drugName);
            var url = $"{DrugLabelUrl}?search=openfda.generic_name:{encodedDrugName}+OR+openfda.brand_name:{encodedDrugName}+OR+openfda.substance_name:{encodedDrugName}&limit=1";

            var response = await _client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;
            
            var openFdaResponse = await response.Content.ReadFromJsonAsync<OpenFdaResponse>();

            var drugLabelResult = openFdaResponse?.Results?.FirstOrDefault();
            if (drugLabelResult == null)
                return null;

            // 3. After retrieving from OpenFDA API, map & save to cache

            var drugToCache = DrugMapper.MapToCachedDrugLabel(drugLabelResult);
            await _cacheRepo.SaveToCacheAsync(drugToCache);

            var drugLabelDto = DrugMapper.MapToDrugLabelDto(drugToCache);
            return drugLabelDto;
        }
    }
}