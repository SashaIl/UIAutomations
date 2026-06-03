using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList.SerializableClasses
{

    public class OverdueList
    {
        [JsonProperty("OVERDUE_LIST")]
        public List<OverdueOnly> OverdueOnly { get; set; } = new List<OverdueOnly>();
    }

    public class OverdueOnly
    {
        [JsonProperty("ACCOUNT_ID")]
        public int UserId { get; set; }

        [JsonProperty("IS_SUCCESS")]
        public bool IsSuccess { get; set; } = true;

        [JsonProperty("IS_FULL_AMOUNT_VALID")]
        public bool IsFullAmountValid { get; set; }

        [JsonProperty("FULL_AMOUNT")]
        public double FullAmount { get; set; }

        [JsonProperty("ERROR_MESSAGE")]
        public string ErrorMessage { get; set; }

        [JsonProperty("RESULTS")]
        public List<OverdueResult> Results { get; set; }

    }

    public class OverdueResult
    {
        [JsonProperty("ID_RESULT")]
        public int IdResult { get; set; }

        [JsonProperty("DATA")]
        public string Date { get; set; }

        [JsonProperty("RATA")]
        public int Installment { get; set; }

        [JsonProperty("KWOTA_ZALEGLOSCI")]
        public double OverdueAmount { get; set; }

        [JsonProperty("ODSETKI")]
        public double Interest { get; set; }

        [JsonProperty("RAZEM")]
        public double OverdueAmountInterest { get; set; }
    }
}

