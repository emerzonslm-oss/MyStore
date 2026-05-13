using FluentAssertions;
using MyStore.Entities;
using MyStore.Repositories;
using MyStore.Tests.Helpers;

namespace MyStore.Tests.Repositories
{
    public class GenericRepositoryTests
    {
        [Fact]
        public async Task AddAsync_Should_Insert_Category()
        {
            var context = DbContextHelper.GetDbContext();

            var repository = new GenericRepository<Category>(context);

            var category = new Category
            {
                Nombre = "Laptops"
            };
            await repository.AddAsync(category);

            var result = await repository.GetAllAsync();

            
            result.Count().Should().Be(1);
        }
    }
}