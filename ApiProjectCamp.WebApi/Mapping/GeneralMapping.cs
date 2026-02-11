using ApiProjectCamp.WebApi.Dtos.FeatureDtos;
using ApiProjectCamp.WebApi.Dtos.MessageDtos;
using ApiProjectCamp.WebApi.Dtos.ProductDtos;
using ApiProjectCamp.WebApi.Entities;
using AutoMapper;

namespace ApiProjectCamp.WebApi.Mapping
{
    // Burada Entityler ile Dtos birbirine eşlenecek ama controllerda yaptığımız gibi
    // property bazında değil de class bazında olacak. Profile Automapperdan gelen sınıftır.
    // Automapperda mapplenecek ifadeler constructor class'ında yer alır
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            // Entities folder'ındaki Feature class'ı ıle Dtos'daki FeatureDtos maplenecek
            CreateMap<Feature, ResultFeatureDto>().ReverseMap();
            CreateMap<CreateFeatureDto, Feature>().ReverseMap();
            CreateMap<UpdateFeatureDto, Feature>().ReverseMap();
            CreateMap<Feature, GetByIdFeatureDto>().ReverseMap();

            CreateMap<Message, ResultMessageDtos>().ReverseMap();
            CreateMap<Message, UpdateFeatureDto>().ReverseMap();
            CreateMap<Message, GetByIdMessageDtos>().ReverseMap();
            CreateMap<Message, CreateMessageDtos>().ReverseMap();

            CreateMap<Product, CreateProductDtos>().ReverseMap();
            // "Hedefteki/GetProductsWithCategoryDtos (dest) CategoryName alanını,
            // kaynaktaki/Product (src) Category.CategoryName özelliğinden haritala."
            CreateMap<Product, GetProductsWithCategoryDtos>().ForMember(dest => dest.CategoryName,
                opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
        }
    }
}
