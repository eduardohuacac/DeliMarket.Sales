using AutoMapper;
using Delimarket.Sales.Services.gRPC.Protos;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.CreateProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.UpdateProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetAllProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CreateSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.UpdateSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetAllSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetSale;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.CreateSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.UpdateSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetAllSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetSupplier;
using Google.Protobuf.WellKnownTypes;

namespace Delimarket.Sales.Services.gRPC.Mappings
{
    public class MappingsProfile : Profile
    {
        public MappingsProfile()
        {
            CreateMap<DateTime, Timestamp>()
                .ConvertUsing(x => Timestamp.FromDateTime(DateTime.SpecifyKind(x, DateTimeKind.Utc)));

            CreateMap<Timestamp, DateTime>()
                .ConvertUsing(x => x.ToDateTime());

            CreateMap<CreateProductRequest, CreateProductCommand>().ReverseMap();
            CreateMap<UpdateProductRequest, UpdateProductCommand>().ReverseMap();
            CreateMap<ProductResponse, GetProductResponseDto>().ReverseMap();
            CreateMap<ProductResponse, GetAllProductResponseDto>().ReverseMap();

            CreateMap<CreateSaleRequest, CreateSaleCommand>()
                .ForMember(dest => dest.FechaVenta,
                    opt => opt.MapFrom(src => src.FechaVenta.ToDateTime()));

            CreateMap<CreateSaleCommand, CreateSaleRequest>()
                .ForMember(dest => dest.FechaVenta,
                    opt => opt.MapFrom(src => Timestamp.FromDateTime(DateTime.SpecifyKind(src.FechaVenta, DateTimeKind.Utc))));

            CreateMap<UpdateSaleRequest, UpdateSaleCommand>()
                .ForMember(dest => dest.FechaVenta,
                    opt => opt.MapFrom(src => src.FechaVenta.ToDateTime()));

            CreateMap<SaleResponse, GetSaleResponseDto>().ReverseMap();
            CreateMap<SaleResponse, GetAllSaleResponseDto>().ReverseMap();

            CreateMap<CreateSupplierRequest, CreateSupplierCommand>().ReverseMap();
            CreateMap<UpdateSupplierRequest, UpdateSupplierCommand>().ReverseMap();
            CreateMap<SupplierResponse, GetSupplierResponseDto>().ReverseMap();
            CreateMap<SupplierResponse, GetAllSupplierResponseDto>().ReverseMap();
        }
    }
}