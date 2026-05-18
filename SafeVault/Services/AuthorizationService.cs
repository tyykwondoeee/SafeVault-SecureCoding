using System;

public class AuthorizationService
{
    public bool HasAccess(User user, string requiredRole)
    {
        return user.Role.Equals(requiredRole, StringComparison.OrdinalIgnoreCase);
    }
}
