using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dawalens.Models;
using dawalens.Models.DTOs;

namespace dawalens.Mapper
{
    public class DrugMapper
    {
        public static DrugLabelDto MapToDrugLabelDto(CachedDrugLabel cachedDrug)
        {
            return new DrugLabelDto
            {
                GenericName = cachedDrug.GenericName,
                Manufacturer = cachedDrug.Manufacturer,

                Purpose = cachedDrug.Purpose,
                ActiveIngredient = cachedDrug.ActiveIngredient,
                IndicationsAndUsage = cachedDrug.IndicationsAndUsage,
                DosageAndAdministration = cachedDrug.DosageAndAdministration,
                StorageAndHandling = cachedDrug.StorageAndHandling,

                WhenUsing = cachedDrug.WhenUsing,
                AskDoctor = cachedDrug.AskDoctor,
                Warnings = cachedDrug.Warnings,

                PregnancyOrBreastFeeding = cachedDrug.PregnancyOrBreastFeeding,
                DoNotUse = cachedDrug.DoNotUse,
                StopUse = cachedDrug.StopUse
            };
        }

        public static CachedDrugLabel MapToCachedDrugLabel(DrugLabelResults label)
        {
            return new CachedDrugLabel
            {
                GenericName = label.OpenFda?.GenericName?.FirstOrDefault() 
                    ?? label.OpenFda?.BrandName?.FirstOrDefault()
                    ?? label.OpenFda?.SubstanceName?.FirstOrDefault()
                    ?? "N/A",

                Manufacturer = label.OpenFda?.ManufacturerName?.FirstOrDefault() ?? "N/A",

                Purpose = label.Purpose?.FirstOrDefault() ?? "N/A",

                ActiveIngredient = label.ActiveIngredient?.FirstOrDefault() 
                    ?? label.Description?.FirstOrDefault()
                    ?? "N/A",

                IndicationsAndUsage = label.IndicationsAndUsage?.FirstOrDefault() ?? "N/A",

                DosageAndAdministration = label.DosageAndAdministration?.FirstOrDefault() ?? "N/A",

                StorageAndHandling = label.StorageAndHandling?.FirstOrDefault() ?? "N/A",

                WhenUsing = label.WhenUsing?.FirstOrDefault() 
                    ?? label.InformationForPatients?.FirstOrDefault()
                    ?? "N/A",

                AskDoctor = label.AskDoctor?.FirstOrDefault() 
                    ?? "N/A",

                Warnings = label.Warnings?.FirstOrDefault()
                    ?? label.BoxedWarning?.FirstOrDefault()
                    ?? label.WarningsAndCautions?.FirstOrDefault() 
                    ?? "N/A",

                PregnancyOrBreastFeeding = label.PregnancyOrBreastFeeding?.FirstOrDefault() 
                    ?? label.Pregnancy?.FirstOrDefault()
                    ?? label.NursingMothers?.FirstOrDefault()
                    ?? "N/A",

                DoNotUse = label.DoNotUse?.FirstOrDefault() 
                    ?? label.Contraindications?.FirstOrDefault()
                    ?? "N/A",
                    
                StopUse = label.StopUse?.FirstOrDefault() 
                    ?? label.AdverseReactions?.FirstOrDefault()
                    ?? "N/A",

                CachedAt = DateTime.Now
 
            };
        }
    }
}