using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace indivProject.Models
{
    public class TimerResponse
    {
        [JsonProperty("dataseries")]
        public TimerData[] Dataseries { get; set; }
    }
}
