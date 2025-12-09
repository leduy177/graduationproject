using AutoMapper;
using Business.DTOs.Club;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.AutoMapper
{
    public class ClubMapperProfile : Profile
    {
        public ClubMapperProfile()
        {
            CreateMap<Club, ClubMemberDTO>()
                .ForMember(dest => dest.ClubId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ClubName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.FileImage, opt => opt.MapFrom(src => src.FileImage))
                .ForMember(dest => dest.StyleName, opt => opt.MapFrom(src => src.Style != null ? src.Style.Name : null))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive == 1))
                .ForMember(dest => dest.RoleInClub, opt => opt.Ignore()); 
        }
    }
}
