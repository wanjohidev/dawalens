using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using dawalens.ErrorHandling;
using dawalens.Services;
using Microsoft.AspNetCore.Mvc;

namespace dawalens.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DrugController : ControllerBase
    {
        // DI
        private readonly DrugService _drugService;

        public DrugController(DrugService drugService)
        {
            _drugService = drugService;
        }

        // Endpoints
        [HttpGet]
        public async Task<IActionResult> GetDrugLabel([FromQuery] string name)
        {
            // Parameter Validation Checks
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name is empty."
                });
            }
            if (name.Length > 20 || !Regex.IsMatch(name, "^[a-zA-Z]+$"))
            {
                return BadRequest(new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name must only contain letters (A-Z) and be no more than 50 characters long."
                });
            }

            var drug = await _drugService.GetDrugLabelAsync(name);

            if (drug == null)
                return NotFound($"No drug found for {name}");

            return Ok(drug);
        }
    }
}