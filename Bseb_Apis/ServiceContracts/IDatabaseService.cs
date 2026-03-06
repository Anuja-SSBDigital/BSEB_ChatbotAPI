using Bseb_Apis.Models;
using System.Data;

namespace Bseb_Apis.ServiceContracts
{
    public interface IDatabaseService
    {
        Task<DataSet> ExecuteStoredProcedureAsync(DbRequest request);
    }
}
