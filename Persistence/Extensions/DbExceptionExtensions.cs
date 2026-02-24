using Domain.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Extensions
{
    public static class DbExceptionExtensions
    {
        public static void HandleDbUpdateException(this DbUpdateException ex)
        {
            if (ex is DbUpdateConcurrencyException)
            {
                throw new DomainValidationException("The record was modified by another user. Please refresh and try again.");
            }
            if (ex.InnerException is SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    // 547: Foreign Key Violation (e.g., trying to add an Offer with a CategoryId that doesn't exist)
                    case 547:
                        throw new DomainValidationException("This operation could not be completed because the record is linked to other data in the system.");

                    // 2601 & 2627: Unique Constraint Violation (e.g., Duplicate Email or Code)
                    case 2601:
                    case 2627:
                        throw new DuplicateEntryException("A record with these details already exists.");

                    // 8152: String Truncation (e.g., Title is 300 chars but DB allows 200)
                    case 8152:
                        throw new DomainValidationException("One or more values are too long for the database.");
                }
            }

            // If it's not a known SQL error, we don't swallow it.
            // We rethrow the original generic DB exception.
            throw ex;
        }
    }
}
