using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dawalens.Config
{
    public class ResendEmailSettings
    {
        public string ApiKey { get; set; } = "";
        public string FromEmail { get; set; } = "";
    }
}