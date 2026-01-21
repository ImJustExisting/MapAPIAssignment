using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MapAPIAssignment.Security
{
    public class ApiKeyAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _requiredKey;

        public ApiKeyAttribute(string requiredKey)
        {
            _requiredKey = requiredKey;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue("X-Api-Key", out var key))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            if (_requiredKey == "FS_ReadWrite" && key != "FS_ReadWrite")
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            if (_requiredKey == "FS_Read" &&
                key != "FS_Read" &&
                key != "FS_ReadWrite")
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}

