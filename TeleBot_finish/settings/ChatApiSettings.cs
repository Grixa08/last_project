namespace TeleBot_finish.settings
{
    public class ChatApiSettings
    {
        public string BaseUrl { get; set; } = string.Empty; //url по которому будем обращаться к api OpenRouter
        public string ApiKey { get; set; } = string.Empty; // ключ, который вы получили после регистрации в OpenRouter
        public string DefaultModel { get; set; } = "gpt-3.5-turbo"; // модель LLM
    }
}