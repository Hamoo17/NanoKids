using System.Globalization;
using System.Resources;

namespace NanoKids.Core.Resources;

/// <summary>
/// Localization service for accessing translated messages
/// </summary>
public static class LocalizationService
{
    private static readonly ResourceManager ResourceManager = 
        new ResourceManager("NanoKids.Core.Resources.Messages", typeof(LocalizationService).Assembly);

    /// <summary>
    /// Get localized message by key
    /// </summary>
    public static string GetMessage(string key, CultureInfo? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        return ResourceManager.GetString(key, culture) ?? key;
    }

    /// <summary>
    /// Get formatted localized message with parameters
    /// </summary>
    public static string GetMessage(string key, CultureInfo? culture = null, params object[] args)
    {
        culture ??= CultureInfo.CurrentCulture;
        var message = ResourceManager.GetString(key, culture) ?? key;
        return string.Format(message, args);
    }

    /// <summary>
    /// Set current culture for the request
    /// </summary>
    public static void SetCulture(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }
}

/// <summary>
/// Message keys for strongly-typed access
/// </summary>
public static class MessageKeys
{
    // Authentication
    public const string AuthInvalidCredentials = "Auth_InvalidCredentials";
    public const string AuthAccountDeactivated = "Auth_AccountDeactivated";
    public const string AuthLoginSuccess = "Auth_LoginSuccess";
    public const string AuthLogoutSuccess = "Auth_LogoutSuccess";
    public const string AuthUnauthorized = "Auth_Unauthorized";
    public const string AuthTokenExpired = "Auth_TokenExpired";
    public const string AuthTokenRefreshed = "Auth_TokenRefreshed";
    public const string AuthInvalidRefreshToken = "Auth_InvalidRefreshToken";

    // Tenant
    public const string TenantNotFound = "Tenant_NotFound";
    public const string TenantCreateSuccess = "Tenant_CreateSuccess";
    public const string TenantUpdateSuccess = "Tenant_UpdateSuccess";
    public const string TenantDeleteSuccess = "Tenant_DeleteSuccess";
    public const string TenantActivateSuccess = "Tenant_ActivateSuccess";
    public const string TenantSuspendSuccess = "Tenant_SuspendSuccess";
    public const string TenantCancelSuccess = "Tenant_CancelSuccess";
    public const string TenantIdentifierExists = "Tenant_IdentifierExists";

    // Branch
    public const string BranchNotFound = "Branch_NotFound";
    public const string BranchCreateSuccess = "Branch_CreateSuccess";
    public const string BranchUpdateSuccess = "Branch_UpdateSuccess";
    public const string BranchDeleteSuccess = "Branch_DeleteSuccess";
    public const string BranchLimitReached = "Branch_LimitReached";
    public const string BranchCannotDelete = "Branch_CannotDelete";

    // Class
    public const string ClassNotFound = "Class_NotFound";
    public const string ClassCreateSuccess = "Class_CreateSuccess";
    public const string ClassUpdateSuccess = "Class_UpdateSuccess";
    public const string ClassDeleteSuccess = "Class_DeleteSuccess";

    // Level
    public const string LevelNotFound = "Level_NotFound";
    public const string LevelCreateSuccess = "Level_CreateSuccess";
    public const string LevelUpdateSuccess = "Level_UpdateSuccess";
    public const string LevelDeleteSuccess = "Level_DeleteSuccess";
    public const string LevelNameExists = "Level_NameExists";
    public const string LevelCannotDeleteClasses = "Level_CannotDeleteClasses";
    public const string LevelCannotDeleteStudents = "Level_CannotDeleteStudents";
    public const string Level_NameExists = "Level_NameExists";

    // Student
    public const string StudentNotFound = "Student_NotFound";
    public const string StudentLimitReached = "Student_LimitReached";
    public const string StudentCreateSuccess = "Student_CreateSuccess";
    public const string StudentUpdateSuccess = "Student_UpdateSuccess";
    public const string StudentDeleteSuccess = "Student_DeleteSuccess";

    // Parent
    public const string ParentNotFound = "Parent_NotFound";
    public const string ParentCreateSuccess = "Parent_CreateSuccess";
    public const string ParentUpdateSuccess = "Parent_UpdateSuccess";
    public const string ParentDeleteSuccess = "Parent_DeleteSuccess";
    public const string ParentEmailExists = "Parent_EmailExists";
    public const string ParentCannotDeleteActiveStudents = "Parent_CannotDeleteActiveStudents";
    public const string Parent_NotFound = "Parent_NotFound";

    // Bus
    public const string BusNotFound = "Bus_NotFound";

    // Staff
    public const string StaffNotFound = "Staff_NotFound";
    public const string StaffCreateSuccess = "Staff_CreateSuccess";
    public const string StaffUpdateSuccess = "Staff_UpdateSuccess";
    public const string StaffDeleteSuccess = "Staff_DeleteSuccess";

    // User
    public const string UserNotFound = "User_NotFound";
    public const string UserCreateSuccess = "User_CreateSuccess";
    public const string UserUpdateSuccess = "User_UpdateSuccess";
    public const string UserDeactivateSuccess = "User_DeactivateSuccess";
    public const string UserPasswordChangeSuccess = "User_PasswordChangeSuccess";

    // Validation
    public const string ValidationRequired = "Validation_Required";
    public const string ValidationInvalidEmail = "Validation_InvalidEmail";
    public const string ValidationMinLength = "Validation_MinLength";
    public const string ValidationMaxLength = "Validation_MaxLength";
    public const string ValidationRange = "Validation_Range";
    public const string ValidationInvalidFormat = "Validation_InvalidFormat";
    public const string ValidationDuplicate = "Validation_Duplicate";
    public const string ValidationInvalidValue = "Validation_InvalidValue";

    // General
    public const string GeneralSuccess = "General_Success";
    public const string GeneralError = "General_Error";
    public const string GeneralNotFound = "General_NotFound";
    public const string GeneralForbidden = "General_Forbidden";
    public const string GeneralCannotDelete = "General_CannotDelete";
    public const string GeneralInvalidOperation = "General_InvalidOperation";
}

