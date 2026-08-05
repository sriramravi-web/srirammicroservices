using Identity.DTOs;
using Identity.Models;

namespace Identity.Mappers
{
    public static class IdentityMapper
    {
        public static ApplicationUser ToApplicationUser(this RegisterDTO registerDTO)
        {
            return new ApplicationUser
            {
                UserName = registerDTO.Email,
                Email = registerDTO.Email,
                FirstName = registerDTO.FirstName,
                LastName = registerDTO.LastName
            };
        }
    }
}