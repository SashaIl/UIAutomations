using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace GenerateInterestDataFromInterestCalculator.SerializableClasses
{
    // OdsetkiRoot odsetkiRoot = JsonConvert.DeserializeObject<OdsetkiRoot>(myJsonResponse);
    public class OdsetkiResult
    {
        [JsonProperty("ID_RESULT")]
        public int IdResult { get; set; }

        [JsonProperty("ID_SLOWNIK_ODSETEK")]
        public int IdSlownikOdsetek { get; set; }

        [JsonProperty("DATA_POCZ")]
        public DateTime DataPocz { get; set; }

        [JsonProperty("DATA_KON")]
        public DateTime DataKon { get; set; }

        [JsonProperty("ZAOKROGLANIE_ODSETKI")]
        public double ZaokroglenieOdsetki { get; set; }

        [JsonProperty("KWOTA")]
        public decimal Kwota { get; set; }

        [JsonProperty("ODSETKI")]
        public decimal Odsetki { get; set; }
    }

    public class OdsetkiRoot
    {
        [JsonProperty("RESULTS")]
        public List<OdsetkiResult> Results { get; set; } = new List<OdsetkiResult>();

        //[JsonProperty("SLOWNIK_ODSETEK")]
        //public List<SlownikOdsetek> SlownikOdsetek { get; set; } = new List<SlownikOdsetek>();
    }
}
