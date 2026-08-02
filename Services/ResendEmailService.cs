using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dawalens.Config;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using Resend;

namespace dawalens.Services
{
    public class ResendEmailService
    {
        // DI
        private readonly IResend _resend;

        public ResendEmailService(IResend resend)
        {
            _resend = resend;
        }

        // Job
        public async Task SendPdfAsync(string recepientEmail, string getPdfUrl, string drugName)
        {
            var email = new EmailMessage
            {
                From = "DawaLens <noreply@dawalens.site>",
                To = recepientEmail,
                Subject = $"From XYZ Pharmacy: Drug Label for {drugName}",
                HtmlBody = $"""

                        <p>Here is the drug label for the <strong>{drugName}</strong> you just purchased!</p>

                        <p>
                            <a href="{getPdfUrl}">
                                Download PDF
                            </a>
                        </p>

                        <p><strong><i>Powered by DawaLens</i></strong></p>

                 """
            };

            await _resend.EmailSendAsync(email);
        }
    }
}