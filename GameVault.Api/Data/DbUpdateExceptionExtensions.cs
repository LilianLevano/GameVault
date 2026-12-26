using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Data
{
    public static class DbUpdateExceptionExtensions
    {

        /// <summary>
        /// True when the save failed on a duplicate value in a unique index or key
        /// </summary>
        public static bool IsDuplicateKey(this DbUpdateException exception) =>
            exception.InnerException is SqlException { Number: 2601 or 2627 };
    }
}
