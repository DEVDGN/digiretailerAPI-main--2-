using DigiSeva.Eduseva.WebAPI.Filters;
using DigiSeva.Payment.Api.Models.PG;
using DigiSeva.Payment.Api.Models.PG.Cashfree;
using DigiSeva.Payment.Api.Services.Interfaces.PG;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Nexus.Helpers;
using Nexus.Models;
using Nexus.Models.Settings;

namespace DigiSeva.Eduseva.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CashfreePgController(ILogger<CashfreePgController> logger,
        ICashfreePgService cashfreeFtPgService,
        AppSettings appSettings) : BaseController(appSettings)
    {
        private readonly ILogger<CashfreePgController> _logger = logger;
        private readonly ICashfreePgService _cashfreeFtPgService = cashfreeFtPgService;

        [HttpPost]
        [Route("InitiatePayment")]
        [ServiceFilter(typeof(ValidateApiKeyActionFilter))]
        public async Task<IActionResult> InitiatePayment([FromBody] CashfreeInitiatePaymentRequest model)
        {
            try
            {
                WriteLogToFile("CashfreePgController-InitiatePayment-Start", model.SerializeWithSystemText());
                logger.LogInformation($"CashfreePgController-InitiatePayment-Start{model}", model.SerializeWithSystemText());
                var result = await _cashfreeFtPgService.InitiatePayment(model);
                WriteLogToFile("CashfreePgController-InitiatePayment-End", result.SerializeWithSystemText());

                var response = new ResponseModel<InitiatePaymentBaseResponse>(result is not null, data: result, message: result is null ? "Not found" : result?.OrderId ?? result?.OrderId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("TxnNotify")]
        public async Task<IActionResult> TxnNotify([FromBody] CashfreeWebhookVM request)
        {
            try
            {
                WriteLogToFile("CashfreePgController-TxnNotify-Start", JsonConvert.SerializeObject(request));
                var result = await _cashfreeFtPgService.TxnNotify(request);
                WriteLogToFile("CashfreePgController-TxnNotify-End", JsonConvert.SerializeObject(result));
                return Ok(result);
            }
            catch (Exception ex)
            {
                WriteLogToFile("CashfreePgController-TxnNotify-Exception", JsonConvert.SerializeObject(ex));
            }
            return Ok(true);
        }
    }
}