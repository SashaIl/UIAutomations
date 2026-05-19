using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList.SerializableClasses
{
    public class OverdueDeserializer
    {
        [JsonProperty("Data nal. ods.")]
        public List<string> Dates { get; set; }

        [JsonProperty("Rata")]
        public List<int> Installments { get; set; }

        [JsonProperty("Kwota zaległości")]
        public List<double> OverdueAmounts { get; set; }

        [JsonProperty("Odsetki")]
        public List<double> Interests { get; set; }

        [JsonProperty("Razem")]
        public List<double> OverdueAmountInterests { get; set; }
    }
}
