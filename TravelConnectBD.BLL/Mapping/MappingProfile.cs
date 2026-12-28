using AutoMapper;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Entities;

namespace TravelConnectBD.BLL.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<TourGuide, TourGuideProfileDto>();
        CreateMap<User, UserSummaryDto>();
    }
}
