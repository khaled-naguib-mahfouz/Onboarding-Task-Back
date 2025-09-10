
namespace Onboarding_Task.Services
{
    public class FormSettingsService: IFormSettingsService
    {
        private readonly AppDBContext _context;

        public FormSettingsService(AppDBContext context)
        {
            _context = context;
        }

        public async Task<List<CountryCodes>> GetCountryCodes()
        {
            return await _context.CountryCodes.ToListAsync();
        }
    }
}
