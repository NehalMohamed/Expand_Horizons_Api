namespace ITravel_App.Services.TranslationService
{
    public interface ITranslationService
    {
        Task<string> TranslateToGerman(string text);
    }
}
