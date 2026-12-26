using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace indivProject.Models
{
    public class WindInfo
    {
        [JsonProperty("direction")]
        public string Direction { get; set; }

        [JsonProperty("speed")]
        public int Speed { get; set; }
    }
}
