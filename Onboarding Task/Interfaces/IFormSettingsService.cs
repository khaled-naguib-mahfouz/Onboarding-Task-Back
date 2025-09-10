namespace Onboarding_Task.Interfaces
{
    public interface IFormSettingsService
    {
        Task<List<CountryCodes>> GetCountryCodes();
    }
}
