using Application.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<CreateUserDto, User>();

        CreateMap<UpdateUserDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()); // ID نباید تغییر کند

        CreateMap<User, UserResponseDto>();
    }
}