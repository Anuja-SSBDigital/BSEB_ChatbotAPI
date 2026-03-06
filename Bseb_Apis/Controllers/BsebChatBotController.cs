using Bseb_Apis.Models;
using Bseb_Apis.ServiceContracts;
using Bseb_Apis.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bseb_Apis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BsebChatBotController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly IConfiguration _configuration;


        public BsebChatBotController(IStudentService studentService, IConfiguration configuration)
        {
            _studentService = studentService;
            _configuration = configuration;
        }
        [HttpPost("GetAdmitCardLinkTheory")]
        public async Task<IActionResult> GetTheoryAdmitCardLinkAsync([FromBody] AdmitCardRequestModel admitCardRequestModel)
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
                AdmitCardTheoryReturnModel admitCardDetails = await _studentService.GetStudentDetailsAdmitCardLinkTheoryAsync(admitCardRequestModel);

                if (admitCardDetails == null )
                {
                    return NotFound(new { message = "No record found for the given details." });
                }
                string encryptedStudentId = CryptoHelper.Encrypt(admitCardDetails.Pk_StudentId);
                string combinedData = string.Format("{0}|{1}|{2}|{3}",
                            encryptedStudentId,admitCardDetails.Fk_CollegeId, admitCardDetails.Fk_FacultyId,admitCardDetails.Fk_ExamtypeId
                              );
                // base URL from appsettings.json
                string baseUrl =
                    _configuration["ApplicationUrls:TheoryAdmitCardBaseUrl"];

                // Build final URL
                string TheoryAdmitCardUrl = $"{baseUrl}?encodedStudentData={combinedData}";
                return Ok(new
                {
                    url = TheoryAdmitCardUrl
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }

        [HttpPost("GetAdmitCardLinkPracticaL")]
        public async Task<IActionResult> GetPracticalAdmitCardLinkAsync([FromBody] AdmitCardRequestModel admitCardRequestModel)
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
                AdmitCardTheoryReturnModel admitCardDetails = await _studentService.GetStudentDetailsAdmitCardLinkPracticalAsync(admitCardRequestModel);

                if (admitCardDetails == null)
                {
                    return NotFound(new { message = "No record found for the given details." });
                }
                string encryptedStudentId = CryptoHelper.Encrypt(admitCardDetails.Pk_StudentId);
                string combinedData = string.Format("{0}|{1}|{2}|{3}",
                            encryptedStudentId, admitCardDetails.Fk_CollegeId, admitCardDetails.Fk_FacultyId, admitCardDetails.Fk_ExamtypeId
                              );
                // base URL from appsettings.json
                string baseUrl =
                    _configuration["ApplicationUrls:PracticalAdmitCardBaseUrl"];

                // Build final URL
                string TheoryAdmitCardUrl = $"{baseUrl}?encodedStudentData={combinedData}";
                return Ok(new
                {
                    url = TheoryAdmitCardUrl
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }



    }
}
