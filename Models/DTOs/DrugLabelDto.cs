using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dawalens.Models.DTOs
{
    public class DrugLabelDto
    {
        // Names
        public string GenericName { get; set; }
        public string Manufacturer { get; set; }

        // On usage
        public string Purpose { get; set; }
        public string ActiveIngredient { get; set; }
        public string IndicationsAndUsage { get; set; }
        public string DosageAndAdministration { get; set; }
        public string StorageAndHandling { get; set; }

        // Check before prescribing
        public string WhenUsing { get; set; }
        public string AskDoctor { get; set; }
        

        // Danger zone
        public string Warnings { get; set; }
        public string PregnancyOrBreastFeeding { get; set; }
        public string DoNotUse { get; set; }
        public string StopUse { get; set; }

        

    }
}