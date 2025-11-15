using Microsoft.EntityFrameworkCore;
using SmartBook.Infrastructure.Persistence;

namespace SmartBook.Infrastructure.Utils
{
    public static class LoteCodeGenerator
    {
        public static async Task<string> GenerateAsync(SmartBookDbContext db)
        {
            var now = DateTime.Now;
            int year = now.Year;
            int semestre = (now.Month <= 6) ? 1 : 2;
            string prefix = $"{year}-S{semestre}";

            var lastLote = await db.Lotes
                .Where(l => l.Codigo.StartsWith(prefix))
                .OrderByDescending(l => l.Id)
                .FirstOrDefaultAsync();

            int next = 1;
            if (lastLote != null)
            {
                var parts = lastLote.Codigo.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int num))
                    next = num + 1;
            }

            return $"{prefix}-{next}";
        }
    }
}
