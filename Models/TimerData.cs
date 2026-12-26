using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace indivProject.Models
{
    public class TimerData
    {
        [JsonProperty("temp2m")]
        public int Temp2m { get; set; }

        [JsonProperty("rh2m")]
        public string Rh2m { get; set; }

        [JsonProperty("wind10m")]
        public WindInfo Wind10m { get; set; }

        [JsonProperty("weather")]
        public string Weather { get; set; }
    }
}
