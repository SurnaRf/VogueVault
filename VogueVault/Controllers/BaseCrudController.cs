using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Common;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Mvc;
using VogueVault.Infrastructure.RequestDTOs.Shared;
using VogueVault.Infrastructure.ResponseDTOs.Shared;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseCrudController<E, EService, ERequest, EGetRequest, EGetResponse> : ControllerBase
        where E : BaseEntity, new()
        where EService : BaseService<E>, new()
        where ERequest : class, new()
        where EGetRequest : BaseGetRequest, new()
        where EGetResponse : BaseGetResponse<E>, new()
    {
        protected EService service = new EService();

        protected virtual void PopulateEntity(E item, ERequest model, out string error)
        { error = null; }

        protected virtual Expression<Func<E, bool>> GetFilter(EGetRequest model)
        { return null; }

        protected virtual void PopulateGetResponse(EGetRequest request, EGetResponse response)
        { }

        [HttpGet]
        public IActionResult Get([FromQuery] EGetRequest model)
        {
            model.Pager ??= new PagerRequest();
            model.Pager.Page = model.Pager.Page <= 0 ? 1 : model.Pager.Page;
            model.Pager.PageSize = model.Pager.PageSize <= 0 ? 10 : model.Pager.PageSize;

            model.OrderBy ??= nameof(BaseEntity.Id);
            model.OrderBy = typeof(E).GetProperty(model.OrderBy) != null
                                ? model.OrderBy
                                : nameof(BaseEntity.Id);

            Expression<Func<E, bool>> filter = GetFilter(model);

            var response = new EGetResponse
            {
                Pager = new PagerResponse
                {
                    Page = model.Pager.Page,
                    PageSize = model.Pager.PageSize
                },
                OrderBy = model.OrderBy,
                SortAsc = model.SortAsc
            };

            PopulateGetResponse(model, response);

            response.Pager.Count = service.Count(filter);
            response.Items = service.GetAll(
                filter,
                model.OrderBy,
                model.SortAsc,
                model.Pager.Page,
                model.Pager.PageSize);

            return Ok(ServiceResult<EGetResponse>.Success(response));
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var item = service.GetById(id);
            return Ok(ServiceResult<E>.Success(item));
        }

        [HttpPost]
        public IActionResult Post([FromBody] ERequest model)
        {
            E item = new E();
            PopulateEntity(item, model, out string error);

            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(ServiceResult<ERequest>.Failure(model,
                    new List<Error>
                    {
                        new Error
                        {
                            Key = "Global",
                            Messages = new List<string> { error }
                        }
                    }));
            }

            service.Save(item);
            return Ok(ServiceResult<E>.Success(item));
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] ERequest model)
        {
            E forUpdate = service.GetById(id);
            if (forUpdate == null)
                throw new Exception($"{typeof(E).Name} not found");

            PopulateEntity(forUpdate, model, out string error);

            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(ServiceResult<ERequest>.Failure(model,
                    new List<Error>
                    {
                        new Error
                        {
                            Key = "Global",
                            Messages = new List<string> { error }
                        }
                    }));
            }

            service.Save(forUpdate);
            return Ok(ServiceResult<E>.Success(forUpdate));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            E forDelete = service.GetById(id);
            if (forDelete == null)
                throw new Exception($"{typeof(E).Name} not found");

            service.Delete(forDelete);
            return Ok(ServiceResult<E>.Success(forDelete));
        }
    }
}
