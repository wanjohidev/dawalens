using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using dawalens.ErrorHandling;
using dawalens.Models.DTOs;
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
        private readonly pdfService _pdfService;
        private readonly IWebHostEnvironment _env;

        public DrugController(DrugService drugService, pdfService pdfService, IWebHostEnvironment env)
        {
            _drugService = drugService;
            _pdfService = pdfService;
            _env = env;
        }

        // Endpoints

        // 1. Search for a drug label
        [HttpGet("search")]
        public async Task<IActionResult> GetDrugLabel([FromQuery] string drugName)
        {
            // Parameter Validation Checks
            if (string.IsNullOrWhiteSpace(drugName))
            {
                return BadRequest(new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name is empty."
                });
            }
            if (drugName.Length > 20 || !Regex.IsMatch(drugName, "^[a-zA-Z]+$"))
            {
                return BadRequest(new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name must only contain letters (A-Z) and be no more than 50 characters long."
                });
            }

            var drug = await _drugService.GetDrugLabelAsync(drugName);
            if (drug == null)
                return NotFound($"No drug found for {drugName}.");

            return Ok(drug);
        }

        // 2. Create PDF
        [HttpPost("createpdf")]
        public async Task<IActionResult> CreatePdf([FromQuery] string drugName)
        {

            // Parameter Validation Checks
            if (string.IsNullOrWhiteSpace(drugName))
            {
                return BadRequest(new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name is empty."
                });
            }
            if (drugName.Length > 20 || !Regex.IsMatch(drugName, "^[a-zA-Z]+$"))
            {
                return BadRequest(new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name must only contain letters (A-Z) and be no more than 50 characters long."
                });
            }

            var drug = await _drugService.GetDrugLabelAsync(drugName);
            if (drug == null)
                return NotFound($"No drug found for {drugName}.");

            byte[] pdfBytes = _pdfService.GeneratePdf(drug);
            var fileName = $"{(drug.GenericName ?? "drug-label").Replace(" ", "-")}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // 3. Preview PDF in QuestPDF Companion
        [HttpPost("previewpdf")]
        public async Task<IActionResult> PreviewPdf([FromQuery] string drugName)
        {
            // not visible outside of a development environment
            if (!_env.IsDevelopment())
                return NotFound();

            var drug = await _drugService.GetDrugLabelAsync(drugName);
            if (drug == null)
                return NotFound();

            _pdfService.PreviewInCompanion(drug);
            return Ok("View in Companion");
        }


    }
}