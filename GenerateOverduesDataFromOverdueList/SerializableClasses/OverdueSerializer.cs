using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList.SerializableClasses
{
    public class OverdueSerializer
    {
        [JsonProperty("USER_ID")]
        public string UserId { get; set; }
        [JsonProperty("RESULTS")]
        public List<OverdueResult> Results { get; set; }
    }

    public class OverdueResult
    {
        [JsonProperty("ID_RESULT")]
        public int IdResult { get; set; }

        [JsonProperty("DATA")]
        public DateTime Date { get; set; }

        [JsonProperty("KWOTA_ZALEGLOSCI")]
        public decimal OverdueAmount { get; set; }

        [JsonProperty("ODSETKI")]
        public decimal Interest { get; set; }

        [JsonProperty("RAZEM")]
        public decimal OverdueAmountInterest { get; set; }
    }
}
