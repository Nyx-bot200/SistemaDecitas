using AutoMapper;   
using SistemaDecitas.DTOS;
using SistemaDecitas.Models;
namespace SistemaDecitas.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<Usuario, LoginResponseDTO>()
                .ForMember(dest => dest.AccessToken, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.ExpiresAt, opt => opt.Ignore());

            CreateMap<RegisterRequestDTO,Usuario>()
                    .ForMember(dest => dest.Password, opt => opt.Ignore())
                    .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false))
                    .ForMember(dest => dest.EmailConfirmationToken, opt => opt.Ignore())
                    .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                    .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                    .ForMember(dest => dest.PasswordResetToken, opt => opt.Ignore())
                    .ForMember(dest => dest.ResetTokenExpiryTime, opt => opt.Ignore())
                    .ForMember(dest => dest.Rol, opt => opt.Ignore());
        }
    }
}
