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
public class DigilockerController : ControllerBase
{
    private readonly DigilockerService _service;
    private string strUserTrackforLog = "";

    public DigilockerController(DigilockerService service)
    {
        _service = service;
    }

    // Verify Account
    [HttpPost("verify-account")]
    public async Task<IActionResult> VerifyAccount([FromBody] VerifyDigilockerRequest request)
    {
        try
        {
            strUserTrackforLog = GlobalsAccess.GetUserTrackforLog(HttpContext);

            Globals.LogError(JsonConvert.SerializeObject(request),
                "DigilockerController:VerifyAccount-REQ",
                strUserTrackforLog,
                GlobalsAccess.APILogFileName);

            var response = await _service.VerifyAccount(request);

            Globals.LogError(JsonConvert.SerializeObject(response),
                "DigilockerController:VerifyAccount-RES",
                strUserTrackforLog,
                GlobalsAccess.APILogFileName);

            return Ok(response);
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

    // Create URL
    [HttpPost("create-url")]
    public async Task<IActionResult> CreateUrl([FromBody] CreateDigilockerUrlRequest request)
    {
        try
        {
            strUserTrackforLog = GlobalsAccess.GetUserTrackforLog(HttpContext);

            var response = await _service.CreateUrl(request);

            return Ok(response);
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

    // Get Status
    [HttpGet("status/{verificationId}")]
    public async Task<IActionResult> GetStatus(string verificationId)
    {
        try
        {
            var response = await _service.GetStatus(verificationId);
            return Ok(response);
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