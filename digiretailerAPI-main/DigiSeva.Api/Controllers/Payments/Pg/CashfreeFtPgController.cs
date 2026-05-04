using DigiSeva.Api.Common;
using DigiSeva.Application.Interface.Pg;
using DigiSeva.Domain.Models.Pg.Cashfree;
using DigiSeva.Shared.Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DigiSeva.Api.Controllers.Payments.Pg
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CashfreeFtPgController : ControllerBase
    {
        private readonly ICashfreeFtPgService _cashfreePgService;
        private string strUserTrackforLog = "";

        public CashfreeFtPgController(ICashfreeFtPgService cashfreePgService)
        {
            _cashfreePgService = cashfreePgService;
        }

        [HttpPost]
        [Route("InitiatePayment")]
        public async Task<IActionResult> InitiatePayment([FromHeader] string? token, [FromBody] CashfreeInitiatePaymentRequest model)
        {
            try
            {
                if (Convert.ToInt64(HttpContext.Items["UserId"]) != model.PartnerId)
                {
                    throw new Exception("Invalid Partner. Please re-login");
                }
                model.TranVia = HttpContext.Items["LoginMode"].ToString();
                model.UserBy = HttpContext.Items["UserCode"].ToString();
                strUserTrackforLog = GlobalsAccess.GetUserTrackforLog(HttpContext);
                Globals.LogError(JsonConvert.SerializeObject(model), "CashfreePgController:InitiatePayment-REQ", strUserTrackforLog, GlobalsAccess.APILogFileName);

                var res = await _cashfreePgService.InitiatePayment(model);

                Globals.LogError(JsonConvert.SerializeObject(res), "CashfreePgController:InitiatePayment-RES", strUserTrackforLog, GlobalsAccess.APILogFileName);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message,
                    error = "An error occurred"
                });
            }
        }
    }
}