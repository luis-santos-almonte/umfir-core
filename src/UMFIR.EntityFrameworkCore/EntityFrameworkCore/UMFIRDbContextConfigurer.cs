using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace UMFIR.EntityFrameworkCore
{
    public static class UMFIRDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<UMFIRDbContext> builder, string connectionString)
        {
            builder.UseNpgsql(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<UMFIRDbContext> builder, DbConnection connection)
        {
            builder.UseNpgsql(connection);
        }
    }
}
