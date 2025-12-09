using AutoMapper;
using Business.DTOs.ChatMessage;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.AutoMapper
{
    public class ChatMappingProfile : Profile
    {
        public ChatMappingProfile()
        {
            CreateMap<ChatMessage, ChatHistoryDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src =>
                    src.Role == "assistant"
                        ? "Chatbot"
                        : (src.User != null ? src.User.FullName : "Khách")))
                .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.Message))
                .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.CreatedAt.ToLocalTime().ToString("HH:mm:ss")));
        }
    }
}
