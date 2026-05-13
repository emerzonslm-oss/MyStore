using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using MyStore.Entities;
using MyStore.Models;
using MyStore.Repositories;
using System.Linq.Expressions;

namespace MyStore.Services
{
    public class UserService(GenericRepository<User> _userRepository)
    {

        public async Task<UserVM> Login(LoginVM loginVM)
        {
            var conditions = new List<Expression<Func<User, bool>>>()
            {
                x => x.Correo == loginVM.Correo,
                x => x.Contraseña == loginVM.Contraseña,
            };

            var found = await _userRepository.GetByFilter(conditions: conditions.ToArray());

            var userVM = new UserVM();
            if (found != null)
            {
                userVM.UserId = found.UserId;
                userVM.Nombre_Completo = found.Nombre_Completo;
                userVM.Correo = found.Correo;
                userVM.Type = found.Type;
            }

            return userVM;
        }


        public async Task Register(UserVM userVM)
        {
            if (userVM.Contraseña != userVM.RepetirContraseña)
                throw new InvalidOperationException("Las contraseñas no son las mismas");

            var conditions = new List<Expression<Func<User, bool>>>()
            {
                x => x.Correo == userVM.Correo
            };

            var foundEmail = await _userRepository.GetByFilter(conditions:conditions.ToArray());

            if (foundEmail != null)
                throw new InvalidOperationException("La dirección de correo electrónico ya está registrada");


            var entity = new User()
            {
                Nombre_Completo = userVM.Nombre_Completo,
                Correo = userVM.Correo,
                Type = userVM.Type,
                Contraseña = userVM.Contraseña,
            };

            await _userRepository.AddAsync(entity);
        }
    }
}
