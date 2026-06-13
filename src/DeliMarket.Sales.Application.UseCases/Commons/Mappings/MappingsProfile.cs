using AutoMapper;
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
using DeliMarket.Sales.Domain.Entities;

namespace DeliMarket.Sales.Application.UseCases.Commons.Mappings
{
    public class MappingsProfile : Profile
    {
        public MappingsProfile()
        {
            CreateMap<CreateProductCommand, Product>().ReverseMap();
            CreateMap<UpdateProductCommand, Product>().ReverseMap();
            CreateMap<GetProductResponseDto, Product>().ReverseMap();
            CreateMap<GetAllProductResponseDto, Product>().ReverseMap();

            CreateMap<CreateSaleCommand, Sale>().ReverseMap();
            CreateMap<UpdateSaleCommand, Sale>().ReverseMap();
            CreateMap<GetSaleResponseDto, Sale>().ReverseMap();
            CreateMap<GetAllSaleResponseDto, Sale>().ReverseMap();

            CreateMap<CreateSupplierCommand, Supplier>().ReverseMap();
            CreateMap<UpdateSupplierCommand, Supplier>().ReverseMap();
            CreateMap<GetSupplierResponseDto, Supplier>().ReverseMap();
            CreateMap<GetAllSupplierResponseDto, Supplier>().ReverseMap();
        }
    }
}
