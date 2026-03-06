using Azure.Core;
using Bseb_Apis.Models;
using Bseb_Apis.ServiceContracts;
using Bseb_Apis.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using System.Reflection;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;
using System.Runtime.InteropServices;

namespace Bseb_Apis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BsebInterController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly PdfService _pdfService;

        public BsebInterController(IStudentService studentService, PdfService pdfService)
        {
            _studentService = studentService;
            _pdfService = pdfService;
        }
        [HttpPost("GetAdmitCardTheory")]
        public async Task<IActionResult> GetStudentDetailsAdmitCardTheoryAsync([FromBody]AdmitCardRequestModel admitCardRequestModel)
        {
            try
            {
                bool hasRegistrationNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RegistrationNumber);
                bool hasRollCodeAndNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollCode) &&
                                            !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollNumber);

                if (!hasRegistrationNumber && !hasRollCodeAndNumber)
                {
                    return BadRequest(new { message = "Invalid parameters: Provide either RegistrationNumber or both RollCode and RollNumber." });
                }
                AdmitCardReturnModel admitCardDetails = await _studentService.GetStudentDetailsAdmitCardTheoryAsync(admitCardRequestModel);

                if (admitCardDetails?.StudentDetails == null ||
    admitCardDetails?.SubjectDetails?.Any() != true)
                {
                    return NotFound(new { message = "No record found for the given details." });
                }

                // Convert to JSON
                string jsonResult = JsonConvert.SerializeObject(admitCardDetails, Formatting.Indented);

                // Return JSON explicitly
                return Ok(jsonResult);

            }
            catch (Exception ex)
            {
                               return StatusCode(500, $"Internal server error: {ex.Message}");
            }
          
        }

        [HttpPost("GetAdmitCardPractical")]
        public async Task<IActionResult> GetStudentDetailsAdmitCardPracticalAsync([FromBody] AdmitCardRequestModel admitCardRequestModel)
        {
            try
            {
                bool hasRegistrationNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RegistrationNumber);
                bool hasRollCodeAndNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollCode) &&
                                            !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollNumber);

                if (!hasRegistrationNumber && !hasRollCodeAndNumber)
                {
                    return BadRequest(new { message = "Invalid parameters: Provide either RegistrationNumber or both RollCode and RollNumber." });
                }
                AdmitCardReturnModel admitCardDetails = await _studentService.GetStudentDetailsAdmitCardPracticalAsync(admitCardRequestModel);

                if (admitCardDetails?.StudentDetails == null ||
    admitCardDetails?.SubjectDetails?.Any() != true)
                {
                    return NotFound(new { message = "No record found for the given details." });
                }

                // Convert to JSON
                string jsonResult = JsonConvert.SerializeObject(admitCardDetails, Formatting.Indented);

                // Return JSON explicitly
                return Ok(jsonResult);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }

        [HttpPost("GetAdmitCardTheoryPdf")]
        public async Task<IActionResult> GetStudentDetailsAdmitCardPdfTheoryAsync([FromBody] AdmitCardRequestModel admitCardRequestModel)
        {
            try
            {
                bool hasRegistrationNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RegistrationNumber);
                bool hasRollCodeAndNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollCode) &&
                                            !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollNumber);

                if (!hasRegistrationNumber && !hasRollCodeAndNumber)
                {
                    return BadRequest(new { message = "Invalid parameters: Provide either RegistrationNumber or both RollCode and RollNumber." });
                }
                AdmitCardReturnModel admitCardDetails = await _studentService.GetStudentDetailsAdmitCardTheoryAsync(admitCardRequestModel);

                if (admitCardDetails?.StudentDetails == null ||
    admitCardDetails?.SubjectDetails?.Any() != true)
                {
                    return NotFound(new { message = "No record found for the given details." });
                }
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                admitCardDetails.StudentDetails.StudentPhotoPath =
                 baseUrl + admitCardDetails.StudentDetails.StudentPhotoPath;
                var viewModelList = new List<AdmitCardViewModel>
                {
                   new AdmitCardViewModel
                   {
                       Student = admitCardDetails.StudentDetails,
                       Subjects = admitCardDetails.SubjectDetails,
                       BaseUrl= baseUrl
                   }
               }; 
                
                //           string arc= 
                //($"Is64BitProcess: {Environment.Is64BitProcess}, " +
                //$"Architecture: {RuntimeInformation.ProcessArchitecture}");
                var html = _pdfService.RenderViewToString("Pdf/TheoryAdmitCard", viewModelList);

                var pdf = await _pdfService.GeneratePdfAsync(html);

                return File(pdf, "application/pdf",
                    $"AdmitCard.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
    
     [HttpPost("GetAdmitCardPracticalPdf")]
        public async Task<IActionResult> GetStudentDetailsAdmitCardPdfPracticalAsync([FromBody] AdmitCardRequestModel admitCardRequestModel)
        {
            try
            {
                bool hasRegistrationNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RegistrationNumber);
                bool hasRollCodeAndNumber = !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollCode) &&
                                            !string.IsNullOrWhiteSpace(admitCardRequestModel?.RollNumber);

                if (!hasRegistrationNumber && !hasRollCodeAndNumber)
                {
                    return BadRequest(new { message = "Invalid parameters: Provide either RegistrationNumber or both RollCode and RollNumber." });
                }
                AdmitCardReturnModel admitCardDetails = await _studentService.GetStudentDetailsAdmitCardPracticalAsync(admitCardRequestModel);

                if (admitCardDetails?.StudentDetails == null ||
                    admitCardDetails?.SubjectDetails?.Any() != true)
                {
                    return NotFound(new { message = "No record found for the given details." });
                }
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                admitCardDetails.StudentDetails.StudentPhotoPath =
                baseUrl + admitCardDetails.StudentDetails.StudentPhotoPath;
                

                if (admitCardDetails.StudentDetails?.faculty == "VOCATIONAL")
                {
                    var htmlVocc = _pdfService.RenderViewToString("Pdf/PracticalAdmitCard_Voccational", admitCardDetails);
                    var pdfVocc = await _pdfService.GeneratePdfAsync(htmlVocc);
                    return File(pdfVocc, "application/pdf",
                   $"c.pdf");

                }

                if (admitCardDetails.StudentDetails?.VocationalAdditionalCollege == "Yes")
                {
                    var htmlVoccAdd = _pdfService.RenderViewToString("Pdf/PracticalAdmitCard_VocAdd", admitCardDetails);
                    var pdfVoccAdd = await _pdfService.GeneratePdfAsync(htmlVoccAdd);
                    return File(pdfVoccAdd, "application/pdf",
                   $"PracticalAdmitCard.pdf");

                }
                

                var htmlComm = _pdfService.RenderViewToString("Pdf/PracticalAdmitCard_Common", admitCardDetails);
                var pdfComm = await _pdfService.GeneratePdfAsync(htmlComm);
                return File(pdfComm, "application/pdf",
               $"PracticalAdmitCard.pdf");


            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }


    }

}
