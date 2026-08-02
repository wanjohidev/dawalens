using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using dawalens.ErrorHandling;
using dawalens.Helpers;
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
        private readonly ResendEmailService _resendEmailService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public DrugController
        (
            DrugService drugService, 
            pdfService pdfService,
            ResendEmailService resendEmailService,
            IConfiguration config, 
            IWebHostEnvironment env
        )
        {
            _drugService = drugService;
            _pdfService = pdfService;
            _resendEmailService = resendEmailService;
            _config = config;
            _env = env;
        }

        // Endpoints

        // 1. Search for a drug label
        [HttpGet("search")]
        public async Task<IActionResult> GetDrugLabel([FromQuery] string drugName)
        {
           var validationError = InputValidator.ValidateControllerInput(drugName);
           if (validationError != null)
                return BadRequest(validationError);

            var drug = await _drugService.GetDrugLabelAsync(drugName);
            if (drug == null)
                return NotFound($"No drug found for {drugName}.");

            return Ok(drug);
        }

        // 2. Create PDF
        [HttpPost("createpdf")]
        public async Task<IActionResult> CreatePdf([FromQuery] string drugName)
        {
            var validationError = InputValidator.ValidateControllerInput(drugName);
            if (validationError != null)
                return BadRequest(validationError);

            var drug = await _drugService.GetDrugLabelAsync(drugName);
            if (drug == null)
                return NotFound($"No drug found for {drugName}.");

            byte[] pdfBytes = _pdfService.GeneratePdf(drug);
            var fileName = $"{(drug.GenericName ?? "drug-label").Replace(" ", "-")}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // 3. Get PDF
        [HttpGet("getpdf")]
        public async Task<IActionResult> GetPdf([FromQuery] string drugName)
        {
            var validationError = InputValidator.ValidateControllerInput(drugName);
            if (validationError != null)
                return BadRequest(validationError);

            var drug = await _drugService.GetDrugLabelAsync(drugName);
            if (drug == null)
                return NotFound($"No drug found for {drugName}.");

            byte[] pdfBytes = _pdfService.GeneratePdf(drug);
            var fileName = $"{(drug.GenericName ?? "drug-label").Replace(" ", "-")}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }


        // 4. Send Email Endpoint
        [HttpPost("sendemail")]
        public async Task<IActionResult> SendEmail([FromQuery]string drugName, [FromQuery]string email)
        {
            var validationError = InputValidator.ValidateControllerInput(drugName);
            if (validationError != null)
                return BadRequest(validationError);

            if (!InputValidator.IsEmailVaild(email))
                return BadRequest("Check your email spelling format & try again.");

            var drug = await _drugService.GetDrugLabelAsync(drugName);
            if (drug == null)
                return NotFound($"No drug found for {drugName}.");

            // baseUrl for reaching this API - set to ngrok during dev
            // pdfUrl - path to GET Pdf Endpoint
            var baseUrl = _config["InDevelopmentUrl"];
            var pdfUrl = $"{baseUrl}/api/Drug/getpdf?drugName={Uri.EscapeDataString(drugName)}";

            await _resendEmailService.SendPdfAsync(email, pdfUrl, drug.GenericName);

            return Ok(new
            {
                Mesaage = "Email sent successfully!"
            });   
        }

        // 5. MISC - During Dev - Preview PDF in QuestPDF Companion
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
            return Ok("Viewing in Companion");
        }
    }
}