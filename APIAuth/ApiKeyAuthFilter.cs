using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class ApiKeyAuthFilter : IAuthorizationFilter
{

    private readonly IApiKeyValidation _apiKeyValidation;

    public ApiKeyAuthFilter(IApiKeyValidation apiKeyValidation)
    {
        _apiKeyValidation=apiKeyValidation;
    }


    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var userApiKey=context.HttpContext.Request.Headers[Constant.ApiKeyHeaderName];


        if(string.IsNullOrEmpty(userApiKey) || !_apiKeyValidation.IsValidApiKey(userApiKey)){context.Result=new UnauthorizedResult();}
    }
}