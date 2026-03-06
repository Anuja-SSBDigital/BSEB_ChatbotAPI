using Bseb_Apis.Models;
using System.Data;

namespace Bseb_Apis.ServiceContracts
{
    public interface IStudentService
    {
       
            Task<AdmitCardReturnModel> GetStudentDetailsAdmitCardTheoryAsync(AdmitCardRequestModel admitCardRequest);
        Task<AdmitCardReturnModel> GetStudentDetailsAdmitCardPracticalAsync(AdmitCardRequestModel admitCardRequest);
        Task<AdmitCardTheoryReturnModel> GetStudentDetailsAdmitCardLinkTheoryAsync(AdmitCardRequestModel admitCardRequest);
        Task<AdmitCardTheoryReturnModel> GetStudentDetailsAdmitCardLinkPracticalAsync(AdmitCardRequestModel admitCardRequest);

    }
}
