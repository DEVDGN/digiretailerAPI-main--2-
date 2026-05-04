using DigiSeva.Fasttag.WebAPI.Filters;
using DigiSeva.Payment.Api.Models.PG;
using DigiSeva.Payment.Api.Models.PG.Cashfree;
using DigiSeva.Payment.Api.Services.Interfaces.PG;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Nexus.Helpers;
using Nexus.Models;
using Nexus.Models.Settings;

namespace DigiSeva.Fasttag.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CashfreeFtPgController(ILogger<CashfreeFtPgController> logger,
        ICashfreePgService cashfreeFtPgService,
        AppSettings appSettings) : BaseController(appSettings)
    {
        private readonly ILogger<CashfreeFtPgController> _logger = logger;
        private readonly ICashfreePgService _cashfreeFtPgService = cashfreeFtPgService;

        [HttpPost]
        [Route("InitiatePayment")]
        [ServiceFilter(typeof(ValidateApiKeyActionFilter))]
        public async Task<IActionResult> InitiatePayment([FromBody] CashfreeInitiatePaymentRequest model)
        {
            try
            {
                WriteLogToFile("CashfreeFtPgController-InitiatePayment-Start", model.SerializeWithSystemText());
                logger.LogInformation($"CashfreeFtPgController-InitiatePayment-Start{model}", model.SerializeWithSystemText());
                var result = await _cashfreeFtPgService.InitiatePayment(model);
                WriteLogToFile("CashfreeFtPgController-InitiatePayment-End", result.SerializeWithSystemText());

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
                WriteLogToFile("CashfreeFtPgController-TxnNotify-Start", JsonConvert.SerializeObject(request));
                await _cashfreeFtPgService.TxnNotify(request);
                WriteLogToFile("CashfreeFtPgController-TxnNotify-End", "Completed");
                return Ok();
            }
            catch (Exception ex)
            {
                WriteLogToFile("CashfreeFtPgController-TxnNotify-Exception", JsonConvert.SerializeObject(ex));
            }
            return Ok(true);
        }
    }
}
