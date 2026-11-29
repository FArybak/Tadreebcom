using Application.Common.Constants;
using ErrorOr;
using Microsoft.EntityFrameworkCore;

namespace Application.Common
{
    public static class ExportExtensions
    {
        // Reads one row more than the limit, so "too large" is detected without counting the whole table.
        public static async Task<ErrorOr<List<T>>> ToExportListAsync<T>(
            this IQueryable<T> query, CancellationToken ct)
        {
            var rows = await query.Take(ApplicationRules.MaxExportRows + 1).ToListAsync(ct);

            if (rows.Count > ApplicationRules.MaxExportRows)
                return CommonErrors.ExportTooLarge;

            return rows;
        }
    }
}