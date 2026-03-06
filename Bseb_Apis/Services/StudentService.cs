using Bseb_Apis.Models;
using Bseb_Apis.ServiceContracts;
using System.Data;

namespace Bseb_Apis.Services
{
    public class StudentService: IStudentService
    {
        private readonly IDatabaseService _databaseService;

        public StudentService(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<AdmitCardReturnModel> GetStudentDetailsAdmitCardTheoryAsync(AdmitCardRequestModel admitCardRequest)
        {
            try
            {
                var request = new DbRequest
                {
                    StoredProcedureName = "sp_GetStudentDetailsForAdmitCardTheory",
                    Parameters = new List<KeyValuePair<string, object>>
                {
                    new KeyValuePair<string, object>("@RegistrationNumber", admitCardRequest.RegistrationNumber),
                     new KeyValuePair<string, object>("@Rollcode", admitCardRequest.RollCode),
                      new KeyValuePair<string, object>("@RollNumber", admitCardRequest.RollNumber)
                }
                };

                DataSet ds = await _databaseService.ExecuteStoredProcedureAsync(request);
                AdmitCardReturnModel admitCard = new AdmitCardReturnModel();


                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    // --- Take student info from first row ---
                    DataRow dr = dt.Rows[0];
                    admitCard.StudentDetails = new StudentBasicDetails
                    {
                        StudentName = dr["StudentName"]?.ToString(),
                        FatherName = dr["FatherName"]?.ToString(),
                        MotherName = dr["MotherName"]?.ToString(),
                        DateOfBirth = dr["DateOfBirth"]?.ToString(),
                        ExamType = dr["ExamType"]?.ToString(),
                        casteCategory = dr["CasteCategory"]?.ToString(),
                        Religion = dr["Religion"]?.ToString(),
                        SchoolName = dr["SchoolName"]?.ToString(),
                        Rollcode = dr["Rollcode"]?.ToString(),
                        RollNumber = dr["RollNumber"]?.ToString(),
                        RegistrationNumber = dr["RegistrationNumber"]?.ToString(),
                        ExamCenterName = dr["ExamCenterName"]?.ToString(),
                        ExamCenterCode = dr["ExamCenterCode"]?.ToString(),
                        StudentPhotoPath = "/Images/Photos/photo.jpg"//, //+ dr["PhotoFileName"],
                        //StudentSignaturePath = "/assets/img/students/" + dr["SignatureFileName"]
                    };
                    // --- Extract all subjects ---
                    admitCard.SubjectDetails = dt.AsEnumerable().Select(row => new SubjectDetails
                    {
                        SubjectName = row["SubjectName"]?.ToString(),
                        SubjectCode = row["SubjectCode"]?.ToString(),
                        SubjectGroup = row["SubjectGroup"]?.ToString(),
                        ExamDate = row["ExamDate"]?.ToString(),
                        ExamTime = row["ExamTime"]?.ToString(),
                        ExamShift = row["ExamShift"]?.ToString()
                    }).ToList();
                }
                else
                {
                    admitCard.StudentDetails = null;
                    admitCard.SubjectDetails = new List<SubjectDetails>();
                }

                return admitCard;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                throw new ApplicationException("An error occurred while fetching admit card details.", ex);
            }
            

        }


        public async Task<AdmitCardReturnModel> GetStudentDetailsAdmitCardPracticalAsync(AdmitCardRequestModel admitCardRequest)
        {
            try
            {
                var request = new DbRequest
                {
                    StoredProcedureName = "sp_GetStudentDetailsForAdmitCardPractical",
                    Parameters = new List<KeyValuePair<string, object>>
                {
                    new KeyValuePair<string, object>("@RegistrationNumber", admitCardRequest.RegistrationNumber),
                     new KeyValuePair<string, object>("@Rollcode", admitCardRequest.RollCode),
                      new KeyValuePair<string, object>("@RollNumber", admitCardRequest.RollNumber)
                }
                };

                DataSet ds = await _databaseService.ExecuteStoredProcedureAsync(request);
                AdmitCardReturnModel admitCard = new AdmitCardReturnModel();


                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    // --- Take student info from first row ---
                    DataRow dr = dt.Rows[0];
                    admitCard.StudentDetails = new StudentBasicDetails
                    {
                        StudentName = dr["StudentName"]?.ToString(),
                        FatherName = dr["FatherName"]?.ToString(),
                        MotherName = dr["MotherName"]?.ToString(),
                        DateOfBirth = dr["DateOfBirth"]?.ToString(),
                        casteCategory = dr["CasteCategory"]?.ToString(),
                        ExamType = dr["ExamType"]?.ToString(),
                        Religion = dr["Religion"]?.ToString(),
                        Gender = dr["GenderName"]?.ToString(),
                        Aadhar = dr["AadharCardNo"]?.ToString(),
                        MaritalStatus = dr["MaritalStatus"]?.ToString(),
                        VocationalAdditionalCollege = dr["VocationalAdditionalCollege"]?.ToString(),
                        faculty =dr["FacultyName"]?.ToString(),
                        StudentUniqueId = dr["StudentUniqueId"]?.ToString(),
                        SchoolName = dr["SchoolName"]?.ToString(),
                        Rollcode = dr["Rollcode"]?.ToString(),
                        RollNumber = dr["RollNumber"]?.ToString(),
                        RegistrationNumber = dr["RegistrationNumber"]?.ToString(),
                        ExamCenterName = dr["ExamCenterName"]?.ToString(),
                        ExamCenterCode = dr["ExamCenterCode"]?.ToString(),
                        StudentPhotoPath = "/Images/Photos/photo.jpg"//, //+ dr["PhotoFileName"],
                        //StudentSignaturePath = "/assets/img/students/" + dr["SignatureFileName"]
                    };

                    // --- Extract all subjects ---
                    admitCard.SubjectDetails = dt.AsEnumerable().Select(row => new SubjectDetails
                    {
                        SubjectName = row["SubjectName"]?.ToString(),
                        SubjectCode = row["SubjectCode"]?.ToString(),
                        SubjectGroup = row["SubjectGroup"]?.ToString(),
                        ExamDate = row["ExamDate"]?.ToString(),
                        ExamTime = row["ExamTime"]?.ToString(),
                        ExamShift = row["ExamShift"]?.ToString()
                    }).ToList();
                }
                else
                {
                    admitCard.StudentDetails = null;
                    admitCard.SubjectDetails = new List<SubjectDetails>();
                }

                return admitCard;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                throw new ApplicationException("An error occurred while fetching admit card details.", ex);
            }
            

        }




        public async Task<AdmitCardTheoryReturnModel> GetStudentDetailsAdmitCardLinkTheoryAsync(AdmitCardRequestModel admitCardRequest)
        {
            try
            {
                var request = new DbRequest
                {
                    StoredProcedureName = "sp_GetStudentDetailsLinkForAdmitCardTheory",
                    Parameters = new List<KeyValuePair<string, object>>
                {
                    new KeyValuePair<string, object>("@RegistrationNumber", admitCardRequest.RegistrationNumber),
                     new KeyValuePair<string, object>("@Rollcode", admitCardRequest.RollCode),
                      new KeyValuePair<string, object>("@RollNumber", admitCardRequest.RollNumber)
                }
                };

                DataSet ds = await _databaseService.ExecuteStoredProcedureAsync(request);
                AdmitCardTheoryReturnModel admitCard = new AdmitCardTheoryReturnModel();


                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    // --- Take student info from first row ---
                    DataRow dr = dt.Rows[0];
                    admitCard.Pk_StudentId = dr["Pk_StudentId"]?.ToString();
                    admitCard.Fk_FacultyId = dr["Fk_FacultyId"]?.ToString();
                    admitCard.Fk_ExamtypeId = dr["Fk_ExamtypeId"]?.ToString();
                    admitCard.Fk_CollegeId = dr["Fk_CollegeId"]?.ToString();



                  }
                else
                {
                    admitCard = null;
                   
                }

                return admitCard;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                throw new ApplicationException("An error occurred while fetching admit card details.", ex);
            }


        }


        public async Task<AdmitCardTheoryReturnModel> GetStudentDetailsAdmitCardLinkPracticalAsync(AdmitCardRequestModel admitCardRequest)
        {
            try
            {
                var request = new DbRequest
                {
                    StoredProcedureName = "sp_GetStudentDetailsLinkForPracticalCard",
                    Parameters = new List<KeyValuePair<string, object>>
                {
                    new KeyValuePair<string, object>("@RegistrationNumber", admitCardRequest.RegistrationNumber),
                     new KeyValuePair<string, object>("@Rollcode", admitCardRequest.RollCode),
                      new KeyValuePair<string, object>("@RollNumber", admitCardRequest.RollNumber)
                }
                };

                DataSet ds = await _databaseService.ExecuteStoredProcedureAsync(request);
                AdmitCardTheoryReturnModel admitCard = new AdmitCardTheoryReturnModel();


                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    // --- Take student info from first row ---
                    DataRow dr = dt.Rows[0];
                    admitCard.Pk_StudentId = dr["Pk_StudentId"]?.ToString();
                    admitCard.Fk_FacultyId = dr["Fk_FacultyId"]?.ToString();
                    admitCard.Fk_ExamtypeId = dr["Fk_ExamtypeId"]?.ToString();
                    admitCard.Fk_CollegeId = dr["Fk_CollegeId"]?.ToString();
                }
                else
                {
                    admitCard = null;

                }

                return admitCard;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                throw new ApplicationException("An error occurred while fetching admit card details.", ex);
            }


        }




    }

}
