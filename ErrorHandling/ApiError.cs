using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dawalens.ErrorHandling
{
    public class ApiError
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}