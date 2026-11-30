using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.OvulationCalculator
{
    /// <summary>
    /// Query options for the Ovulation Calculator API
    /// </summary>
    public class OvulationCalculatorQueryOptions
    {
        /// <summary>
        /// First day of last menstrual period (YYYY-MM-DD; DD.MM.YYYY and MM/DD/YYYY also work)
        /// </summary>
        [JsonProperty("last_period")]
        public string Last_period { get; set; }

        /// <summary>
        /// Average menstrual cycle length in days (18-60; decimals such as 29.5 are rounded to the nearest whole day)
        /// </summary>
        [JsonProperty("cycle_length")]
        public double? Cycle_length { get; set; }
    }
}
