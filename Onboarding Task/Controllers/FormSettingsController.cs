namespace Onboarding_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormSettingsController : ControllerBase
    {
        private readonly IFormSettingsService _formSettings;

        public FormSettingsController(IFormSettingsService formSettings)
        {
            _formSettings = formSettings;
        }
        [HttpGet("GetFormSettings")]
        public async Task<ActionResult> GetFormSettings()
        {
            return Ok(await _formSettings.GetCountryCodes());
        }
    }
}
