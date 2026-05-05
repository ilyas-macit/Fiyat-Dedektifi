using AutoMapper;
using Business.Dtos;
using Entities.Concretes;

namespace Business.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductListDto>();

        CreateMap<Product, ProductDetailDto>();

        CreateMap<ProductSource, SourceDto>()
            .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Platform));

        CreateMap<AddSourceDto, ProductSource>();

        CreateMap<PriceLog, PriceLogDto>();

        CreateMap<AddProductDto, Product>();

        CreateMap<ProductRule, RuleDto>();
        CreateMap<CreateRuleDto, ProductRule>();
        CreateMap<UpdateRuleDto, ProductRule>();
    }
}
