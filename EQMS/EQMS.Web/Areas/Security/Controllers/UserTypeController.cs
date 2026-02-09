using EQMS.Domain.Entities;
using EQMS.Service.Interface;
using EQMS.Utility;
using EQMS.Utility.Static;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Web.Areas.Security.Controllers
{
    [Area("Security")]
    [Authorize]
    public class UserTypeController : Controller
    {
        private readonly IBaseService<USER_TYPE> _service;
        private readonly ILogError _log;

        public UserTypeController(IBaseService<USER_TYPE> baseService, ILogError logError)
        {
            _service = baseService;
            _log = logError;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IEnumerable<USER_TYPE>> LoadData()
        {
            return await _service.Get().OrderBy(e => e.ID).ToListAsync();
        }

        public async Task<Result<USER_TYPE>> AddOrUpdate([FromBody] USER_TYPE model)
        {
            var result = new Result<USER_TYPE>();
            try
            {
                if(model.ID == 0)
                {
                    var lastId = _service.GetLastId("USER_TYPE", "ID");
                    model.ID = ++lastId;
                    await _service.InsertAsync(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    await _service.UpdateAsync(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                }
                result.Data = model;
                result.Success = true;
            }
            catch(Exception exp)
            {
                _log.Error(exp);
                result.Success = false;
                result.Message = ResponseMessage.Get(exp);
            }
            return result;
        }

        [HttpDelete]
        public async Task<Result> Delete(int id)
        {
            Result result = new();
            try
            {
                await _service.DeleteAsync(id);
                result.Success = true;
                result.Message = ResponseMessage.SUCCESSFULLY_DELETED;
            }
            catch(Exception exp)
            {
                _log.Error(exp);
                result.Success = false;
                result.Message = exp.Message;
            }
            return result;
        }
    }
}
