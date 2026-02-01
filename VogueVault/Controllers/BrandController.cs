using System;
using System.Linq.Expressions;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VogueVault.Infrastructure.RequestDTOs.Brand;
using VogueVault.Infrastructure.ResponseDTOs.Brands;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController
        : BaseCrudController<Brand, BrandService, BrandRequest, BrandGetRequest, BrandGetResponse>
    {


        protected override void PopulateEntity(Brand item, BrandRequest model, out string error)
        {
            error = null;

            item.Name = model.Name;
            item.Country = model.Country;
            item.EstablishedYear = model.EstablishedYear;
            item.IsLuxury = model.IsLuxury;
        }

        protected override Expression<Func<Brand, bool>> GetFilter(BrandGetRequest model)
        {
            if (model.Filter == null)
                return b => true;

            return b =>
                (string.IsNullOrEmpty(model.Filter.Name) || b.Name.Contains(model.Filter.Name)) &&
                (string.IsNullOrEmpty(model.Filter.Country) || b.Country.Contains(model.Filter.Country)) &&
                (model.Filter.EstablishedYear == null || b.EstablishedYear == model.Filter.EstablishedYear) &&
                (model.Filter.IsLuxury == null || b.IsLuxury == model.Filter.IsLuxury);
        }

        protected override void PopulateGetResponse(BrandGetRequest request, BrandGetResponse response)
        {
            response.Filter = request.Filter;
        }
    }
}

