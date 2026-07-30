using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dawalens.Models
{
    public class CachedDrugLabel
    {
        public int Id { get; set; }
         // Names
        public string GenericName { get; set; }
        public string Manufacturer { get; set; }

        // Usage
        public string Purpose { get; set; }
        public string ActiveIngredient { get; set; }
        public string IndicationsAndUsage { get; set; }
        public string DosageAndAdministration { get; set; }
        public string StorageAndHandling { get; set; }

        // Check before prescribing
        public string WhenUsing { get; set; }
        public string AskDoctor { get; set; }
        public string Warnings { get; set; }

        // Danger zone
        public string PregnancyOrBreastFeeding { get; set; }
        public string DoNotUse { get; set; }
        public string StopUse { get; set; }

        public DateTime CachedAt { get; set; }
    }
}