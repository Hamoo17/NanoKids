# Arabic Localization Guide

## Overview

The NanoKids API now supports both English (en) and Arabic (ar) localization. The system automatically detects the language from the `Accept-Language` HTTP header and returns appropriate translations.

## How It Works

### 1. Language Detection

The `LocalizationMiddleware` automatically reads the `Accept-Language` header from incoming requests and sets the current culture:

```
Accept-Language: ar-SA,ar;q=0.9,en;q=0.8
```

Supported languages:
- `en` - English (default)
- `ar` - Arabic

### 2. Using Localized Messages

#### In Controllers

```csharp
using NanoKids.Core.Resources;

// Simple message
var message = LocalizationService.GetMessage(MessageKeys.AuthInvalidCredentials);
return Unauthorized(Result.Fail(message));

// Message with parameters
var message = LocalizationService.GetMessage(MessageKeys.BranchLimitReached, null, settings.BranchLimit);
return BadRequest(Result.Fail(message));
```

#### In Application Layer

```csharp
using NanoKids.Core.Resources;

var message = LocalizationService.GetMessage(MessageKeys.BranchLimitReached, null, settings.BranchLimit);
return Result<BranchDto>.Fail(message);
```

### 3. Available Message Keys

All message keys are available in the `MessageKeys` static class:

**Authentication:**
- `AuthInvalidCredentials` - "Invalid email or password" / "البريد الإلكتروني أو كلمة المرور غير صحيحة"
- `AuthAccountDeactivated` - "Account has been deactivated" / "تم تعطيل الحساب"
- `AuthLoginSuccess` - "Login successful" / "تم تسجيل الدخول بنجاح"
- `AuthTokenExpired` - "Session expired" / "انتهت صلاحية الجلسة"

**Tenants:**
- `TenantNotFound` - "Tenant not found" / "لم يتم العثور على المستأجر"