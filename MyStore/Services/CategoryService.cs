using Microsoft.EntityFrameworkCore;
using MyStore.Entities;
using MyStore.Models;
using MyStore.Repositories;

namespace MyStore.Services
{
    public class CategoryService(GenericRepository<Category> _categoryRepository)
    {
        public async Task<IEnumerable<CategoryVM>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            var categoriesVM = categories.Select(item =>
            new CategoryVM
            {
                CategoryId = item.CategoryId,
                Nombre = item.Nombre,
            }
            ).ToList();

            return categoriesVM;
        }

        public async Task AddAsync(CategoryVM viewModel)
        {
            var entity = new Category
            {
                Nombre = viewModel.Nombre,
            };
            await _categoryRepository.AddAsync(entity);
        }

        public async Task<CategoryVM?> GetByIdAsync(int id)
        {

            var category = await _categoryRepository.GetByIdAsync(id);
            var categoryVM = new CategoryVM();

            if (category != null)
            {
                categoryVM.Nombre = category.Nombre;
                categoryVM.CategoryId = category.CategoryId;
            }

            return categoryVM;
        }

        public async Task EditAsync(CategoryVM viewModel)
        {
            var entity = new Category
            {
                CategoryId = viewModel.CategoryId,
                Nombre = viewModel.Nombre,
            };
            await _categoryRepository.EditAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            await _categoryRepository.DeleteAsync(category!);
        }

    }
}
