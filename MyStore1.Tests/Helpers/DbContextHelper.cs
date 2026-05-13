using Microsoft.EntityFrameworkCore;
using MyStore.Context;

namespace MyStore.Tests.Helpers
{
    public static class DbContextHelper
    {
        public static AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
    }
}