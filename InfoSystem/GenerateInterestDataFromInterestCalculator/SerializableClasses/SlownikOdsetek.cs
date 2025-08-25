using System.Collections.Generic;
using System;
using Newtonsoft.Json;

namespace GenerateInterestDataFromInterestCalculator.SerializableClasses
{
    public class SlownikOdsetek
    {
        [JsonProperty("KOD")]
        public int Kod { get; set; }

        [JsonProperty("NAZWA")]
        public string Nazwa { get; set; }

        [JsonProperty("SKALA")]
        public string Skala { get; set; }

        [JsonProperty("WYSOKOSCI")]
        public IReadOnlyList<WysokosciOdsetek> Wysokosci { get; set; }
    }

    public class WysokosciOdsetek
    {
        [JsonProperty("DATA")]
        public DateTime Data { get; set; }

        [JsonProperty("PROCENT")]
        public decimal Procent { get; set; }

        [JsonProperty("SKALA")]
        public string Skala { get; set; }
    }
}
