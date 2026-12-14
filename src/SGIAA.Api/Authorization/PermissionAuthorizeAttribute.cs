using Microsoft.AspNetCore.Authorization;

namespace SGIAA.Api.Authorization;

public class PermissionAuthorizeAttribute : AuthorizeAttribute
{
    private const string PolicyPrefix = "Permission:";

    public PermissionAuthorizeAttribute(string permission)
        => Policy = $"{PolicyPrefix}{permission}";
}
