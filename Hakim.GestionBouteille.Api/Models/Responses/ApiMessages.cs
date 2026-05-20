namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public static class ApiMessages
    {
        // ── Auth ──────────────────────────────────────────────────────────────
        public const string AuthLoginSuccess        = "AUTH_LOGIN_SUCCESS";
        public const string AuthCredentialsRequired = "AUTH_CREDENTIALS_REQUIRED";
        public const string AuthInvalidCredentials  = "AUTH_INVALID_CREDENTIALS";
        public const string AuthAccountLocked       = "AUTH_ACCOUNT_LOCKED";
        public const string AuthTokenInvalid        = "AUTH_TOKEN_INVALID";
        public const string AuthTokenRefreshed      = "AUTH_TOKEN_REFRESHED";
        public const string AuthTokenExpired        = "AUTH_TOKEN_EXPIRED";
        public const string AuthTokenReuse          = "AUTH_TOKEN_REUSE_DETECTED";
        public const string AuthLogoutSuccess       = "AUTH_LOGOUT_SUCCESS";

        // ── Users ─────────────────────────────────────────────────────────────
        public const string UserNotFound          = "USER_NOT_FOUND";
        public const string UserPasswordRequired  = "USER_PASSWORD_REQUIRED";
        public const string UserPasswordTooShort  = "USER_PASSWORD_TOO_SHORT";
        public const string UserPasswordIncorrect = "USER_PASSWORD_INCORRECT";
        public const string UserPasswordChanged   = "USER_PASSWORD_CHANGED";

        // ── Bottles ───────────────────────────────────────────────────────────
        public const string BottleNotFound = "BOTTLE_NOT_FOUND";

        // ── Generic ───────────────────────────────────────────────────────────
        public const string ErrorInternal = "ERROR_INTERNAL";
    }
}
