public class ApiKeyValidation : IApiKeyValidation
{

    private readonly IConfiguration _configuration;

    public ApiKeyValidation(IConfiguration configuration)
    {
        _configuration=configuration;
    }
    public bool IsValidApiKey(string ? userApiKey)
    {
        if(string.IsNullOrEmpty(userApiKey)) return false;
        
        var apiKey=_configuration.GetValue<string>(Constant.ApiKeyName);

        if(apiKey!=userApiKey) return false;

        return true;
    }
}