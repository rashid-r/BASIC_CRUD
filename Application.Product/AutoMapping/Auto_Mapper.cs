using AutoMapper;
using PRODUCT.Domain.Dto;
using PRODUCT.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCT.Application.AutoMapping
{
    public class Auto_Mapper : Profile
    {
        public Auto_Mapper()
        {
            CreateMap<Products,ProductDto>().ReverseMap();
        }
    }
}
