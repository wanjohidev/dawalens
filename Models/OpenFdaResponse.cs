using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace dawalens.Models
{
    public class OpenFdaResponse
    {  
        [JsonPropertyName("meta")]
        public Meta Meta { get; set; }

        [JsonPropertyName("results")]
        public List<DrugLabelResults> Results { get; set; }
    }


    public class Meta
    {
        [JsonPropertyName("disclaimer")]
        public string Disclaimer { get; set; }

        [JsonPropertyName("terms")]
        public string Terms { get; set; }

        [JsonPropertyName("license")]
        public string License { get; set; }

        [JsonPropertyName("last_updated")]
        public string LastUpdated { get; set; }

        [JsonPropertyName("results")]
        public MetaResults Results { get; set; }
    }


    public partial class MetaResults
    {
        [JsonPropertyName("skip")]
        public int Skip { get; set; }

        [JsonPropertyName("limit")]
        public int Limit { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }
    }

    public partial class DrugLabelResults
    {
        [JsonPropertyName("spl_product_data_elements")]
        public List<string> SplProductDataElements { get; set; }

        [JsonPropertyName("active_ingredient")]
        public List<string> ActiveIngredient { get; set; }

        [JsonPropertyName("purpose")]
        public List<string> Purpose { get; set; }

        [JsonPropertyName("indications_and_usage")]
        public List<string> IndicationsAndUsage { get; set; }

        [JsonPropertyName("warnings")]
        public List<string> Warnings { get; set; }

        [JsonPropertyName("do_not_use")]
        public List<string> DoNotUse { get; set; }

        [JsonPropertyName("ask_doctor")]
        public List<string> AskDoctor { get; set; }

        [JsonPropertyName("ask_doctor_or_pharmacist")]
        public List<string> AskDoctorOrPharmacist { get; set; }

        [JsonPropertyName("when_using")]
        public List<string> WhenUsing { get; set; }

        [JsonPropertyName("stop_use")]
        public List<string> StopUse { get; set; }

        [JsonPropertyName("pregnancy_or_breast_feeding")]
        public List<string> PregnancyOrBreastFeeding { get; set; }

        [JsonPropertyName("keep_out_of_reach_of_children")]
        public List<string> KeepOutOfReachOfChildren { get; set; }

        [JsonPropertyName("dosage_and_administration")]
        public List<string> DosageAndAdministration { get; set; }

        [JsonPropertyName("storage_and_handling")]
        public List<string> StorageAndHandling { get; set; }

        [JsonPropertyName("inactive_ingredient")]
        public List<string> InactiveIngredient { get; set; }

        [JsonPropertyName("questions")]
        public List<string> Questions { get; set; }

        [JsonPropertyName("package_label_principal_display_panel")]
        public List<string> PackageLabelPrincipalDisplayPanel { get; set; }

        [JsonPropertyName("set_id")]
        public string SetId { get; set; }

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("effective_time")]
        public string EffectiveTime { get; set; }

        [JsonPropertyName("version")]
        public string Version { get; set; }

        [JsonPropertyName("openfda")]
        public OpenFda OpenFda { get; set; }

        // EXTRA PROPERTIES - Fallbacks when above Properties have no content (e.g. in the case of different OTC vs Prescription Labelling)
        [JsonPropertyName("warnings_and_cautions")]
        public List<string> WarningsAndCautions { get; set; } 

        [JsonPropertyName("boxed_warning")]
        public List<string> BoxedWarning { get; set; }
        
        [JsonPropertyName("contraindications")]
        public List<string> Contraindications { get; set; }
        
        [JsonPropertyName("drug_interactions")]
        public List<string> DrugInteractions { get; set; }
        
        [JsonPropertyName("pregnancy")]
        public List<string> Pregnancy { get; set; }
        
        [JsonPropertyName("nursing_mothers")]
        public List<string> NursingMothers { get; set; }
        
        [JsonPropertyName("adverse_reactions")]
        public List<string> AdverseReactions { get; set; }
        
        [JsonPropertyName("information_for_patients")]
        public List<string> InformationForPatients { get; set; }
        
        [JsonPropertyName("description")]
        public List<string> Description { get; set; }

    }

    public partial class OpenFda
    {
        [JsonPropertyName("application_number")]
        public List<string> ApplicationNumber { get; set; }

        [JsonPropertyName("brand_name")]
        public List<string> BrandName { get; set; }

        [JsonPropertyName("generic_name")]
        public List<string> GenericName { get; set; }

        [JsonPropertyName("manufacturer_name")]
        public List<string> ManufacturerName { get; set; }

        [JsonPropertyName("product_ndc")]
        public List<string> ProductNdc { get; set; }

        [JsonPropertyName("product_type")]
        public List<string> ProductType { get; set; }

        [JsonPropertyName("route")]
        public List<string> Route { get; set; }

        [JsonPropertyName("substance_name")]
        public List<string> SubstanceName { get; set; }

        [JsonPropertyName("rxcui")]
        public List<string> Rxcui { get; set; }

        [JsonPropertyName("spl_id")]
        public List<string> SplId { get; set; }

        [JsonPropertyName("spl_set_id")]
        public List<string> SplSetId { get; set; }

        [JsonPropertyName("package_ndc")]
        public List<string> PackageNdc { get; set; }

        [JsonPropertyName("is_original_packager")]
        public List<bool> IsOriginalPackager { get; set; }

        [JsonPropertyName("nui")]
        public List<string> Nui { get; set; }

        [JsonPropertyName("pharm_class_moa")]
        public List<string> PharmClassMoa { get; set; }

        [JsonPropertyName("pharm_class_cs")]
        public List<string> PharmClassCs { get; set; }

        [JsonPropertyName("pharm_class_epc")]
        public List<string> PharmClassEpc { get; set; }

        [JsonPropertyName("unii")]
        public List<string> Unii { get; set; }
    }

}
