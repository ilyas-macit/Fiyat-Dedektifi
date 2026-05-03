using AutoMapper;
using Business.Dtos;
using Entities.Concretes;

namespace Business.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductListDto>()
            .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Platform.ToString()));

        CreateMap<Product, ProductDetailDto>()
            .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Platform.ToString()))
            .ForMember(dest => dest.PriceHistory, opt => opt.MapFrom(src => src.PriceLogs.OrderByDescending(p => p.CreatedAt)));

        CreateMap<PriceLog, PriceLogDto>();

        CreateMap<AddProductDto, Product>();

        CreateMap<ProductRule, RuleDto>();
        CreateMap<CreateRuleDto, ProductRule>();
        CreateMap<UpdateRuleDto, ProductRule>();
    }
}
