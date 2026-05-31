# 🔐 Complete SaaS Authentication System - Implementation Plan

## 📋 Executive Summary

This document outlines a **production-ready authentication system** for your Clean Architecture SaaS application, following **industry best practices** from Microsoft, Auth0, AWS Cognito, and major SaaS platforms.

---

## 🎯 Current State Analysis

### ✅ What You Have
- ✅ User Registration (`POST /api/users/register`)
- ✅ User Login (`POST /api/users/login`)
- ✅ Get My Profile (`GET /api/users/profile`)
- ✅ JWT Token Generation (access token only)
- ✅ Password Hashing
- ✅ Basic Authorization

### ❌ What's Missing (Critical for SaaS)
- ❌ **Refresh Token** mechanism (no auto-login on token expiry)
- ❌ **Forgot Password** flow
- ❌ **Reset Password** flow
- ❌ **Change Password** (for logged-in users)
- ❌ **Email Verification** (confirm email after registration)
- ❌ **Resend Verification Email**
- ❌ **Logout** (server-side token revocation)
- ❌ **Revoke All Sessions** (logout from all devices)
- ❌ **Session Management** (view active sessions)
- ❌ **Two-Factor Authentication (2FA)** (optional but recommended)
- ❌ **Account Lockout** (after failed login attempts)
- ❌ **Password Policy Enforcement**

---

## 🏗️ Complete Authentication Endpoints (Industry Standard)

### **Core Authentication (Must-Have)**

| # | Endpoint | Method | Purpose | Status |
|---|----------|--------|---------|--------|
| 1 | `/api/auth/register` | POST | Create new user account | ✅ Exists |
| 2 | `/api/auth/login` | POST | Authenticate & get tokens | ✅ Exists (partial) |
| 3 | `/api/auth/refresh` | POST | Get new access token using refresh token | ❌ Missing |
| 4 | `/api/auth/logout` | POST | Invalidate current session | ❌ Missing |
| 5 | `/api/auth/logout-all` | POST | Invalidate all user sessions | ❌ Missing |
| 6 | `/api/auth/verify-email` | GET | Confirm email address | ❌ Missing |
| 7 | `/api/auth/resend-verification` | POST | Resend verification email | ❌ Missing |

### **Password Management (Must-Have)**

| # | Endpoint | Method | Purpose | Status |
|---|----------|--------|---------|--------|
| 8 | `/api/auth/forgot-password` | POST | Request password reset email | ❌ Missing |
| 9 | `/api/auth/reset-password` | POST | Reset password with token | ❌ Missing |
| 10 | `/api/auth/change-password` | POST | Change password (authenticated) | ❌ Missing |

### **Account Management (Recommended)**

| # | Endpoint | Method | Purpose | Status |
|---|----------|--------|---------|--------|
| 11 | `/api/auth/me` | GET | Get current user profile | ✅ Exists |
| 12 | `/api/auth/sessions` | GET | List active sessions | ❌ Missing |
| 13 | `/api/auth/sessions/{id}` | DELETE | Revoke specific session | ❌ Missing |

### **Two-Factor Authentication (Optional, Enterprise)**

| # | Endpoint | Method | Purpose | Status |
|---|----------|--------|---------|--------|
| 14 | `/api/auth/2fa/enable` | POST | Enable 2FA for user | ❌ Missing |
| 15 | `/api/auth/2fa/verify` | POST | Verify 2FA code during login | ❌ Missing |
| 16 | `/api/auth/2fa/disable` | POST | Disable 2FA | ❌ Missing |
| 17 | `/api/auth/2fa/recovery-codes` | GET | Get backup recovery codes | ❌ Missing |

---

## 📐 Folder Structure & Architecture

Following your **Clean Architecture + Vertical Slice** pattern:

```
📁 src/
├── 📁 Domain/
│   └── 📁 Users/
│       ├── User.cs (✅ exists, needs enhancement)
│       ├── RefreshToken.cs (❌ new)
│       ├── EmailVerificationToken.cs (❌ new)
│       ├── PasswordResetToken.cs (❌ new)
│       ├── UserSession.cs (❌ new)
│       ├── TwoFactorSecret.cs (❌ new, optional)
│       └── UserErrors.cs (✅ exists, needs enhancement)
│
├── 📁 Application/
│   ├── 📁 Abstractions/
│   │   └── 📁 Authentication/
│   │       ├── ITokenProvider.cs (✅ exists, needs enhancement)
│   │       ├── IRefreshTokenService.cs (❌ new)
│   │       ├── IEmailVerificationService.cs (❌ new)
│   │       ├── IPasswordResetService.cs (❌ new)
│   │       └── ISessionManager.cs (❌ new)
│   │
│   └── 📁 Users/ (auth use cases)
│       ├── 📁 Login/ (✅ exists)
│       ├── 📁 Register/ (✅ exists)
│       ├── 📁 GetMyProfile/ (✅ exists)
│       ├── 📁 RefreshToken/ (❌ new)
│       ├── 📁 Logout/ (❌ new)
│       ├── 📁 LogoutAll/ (❌ new)
│       ├── 📁 VerifyEmail/ (❌ new)
│       ├── 📁 ResendVerification/ (❌ new)
│       ├── 📁 ForgotPassword/ (❌ new)
│       ├── 📁 ResetPassword/ (❌ new)
│       ├── 📁 ChangePassword/ (❌ new)
│       ├── 📁 GetSessions/ (❌ new)
│       └── 📁 RevokeSession/ (❌ new)
│
├── 📁 Infrastructure/
│   ├── 📁 Authentication/
│   │   ├── TokenProvider.cs (✅ exists, needs enhancement)
│   │   ├── RefreshTokenService.cs (❌ new)
│   │   ├── EmailVerificationService.cs (❌ new)
│   │   ├── PasswordResetService.cs (❌ new)
│   │   └── SessionManager.cs (❌ new)
│   │
│   └── 📁 Email/ (❌ new)
│       ├── IEmailSender.cs
│       ├── EmailSender.cs (SMTP/SendGrid/AWS SES)
│       └── Templates/
│           ├── VerifyEmail.html
│           ├── ResetPassword.html
│           └── PasswordChanged.html
│
├── 📁 Web.Api/
│   └── 📁 Endpoints/
│       └── 📁 Auth/ (rename from Users)
│           ├── Login.cs (✅ exists)
│           ├── Register.cs (✅ exists)
│           ├── RefreshToken.cs (❌ new)
│           ├── Logout.cs (❌ new)
│           ├── LogoutAll.cs (❌ new)
│           ├── VerifyEmail.cs (❌ new)
│           ├── ResendVerification.cs (❌ new)
│           ├── ForgotPassword.cs (❌ new)
│           ├── ResetPassword.cs (❌ new)
│           ├── ChangePassword.cs (❌ new)
│           ├── GetMyProfile.cs (✅ exists)
│           ├── GetSessions.cs (❌ new)
│           └── RevokeSession.cs (❌ new)
│
└── 📁 SharedContracts/
	├── 📁 ApiRoutes/
	│   └── AuthRoutes.cs (✅ exists, needs enhancement)
	│
	└── 📁 DTOs/
		└── 📁 Auth/ (rename from Users)
			├── 📁 Requests/
			│   ├── LoginRequest.cs (✅ exists)
			│   ├── RegisterRequest.cs (✅ exists)
			│   ├── RefreshTokenRequest.cs (❌ new)
			│   ├── VerifyEmailRequest.cs (❌ new)
			│   ├── ForgotPasswordRequest.cs (❌ new)
			│   ├── ResetPasswordRequest.cs (❌ new)
			│   ├── ChangePasswordRequest.cs (❌ new)
			│   └── RevokeSessionRequest.cs (❌ new)
			│
			└── 📁 Responses/
				├── LoginResponse.cs (❌ new - access + refresh tokens)
				├── RefreshTokenResponse.cs (❌ new)
				├── UserProfileResponse.cs (✅ exists)
				└── SessionResponse.cs (❌ new)
```

---

## 🔄 Complete Authentication Flows

### **1. Registration Flow**

```
┌─────────┐                ┌─────────┐                ┌──────────┐
│ Client  │                │   API   │                │ Database │
└────┬────┘                └────┬────┘                └────┬─────┘
	 │                          │                          │
	 │  POST /api/auth/register │                          │
	 ├─────────────────────────>│                          │
	 │  { email, password }     │                          │
	 │                          │                          │
	 │                          │  Create User             │
	 │                          ├─────────────────────────>│
	 │                          │  (EmailVerified = false) │
	 │                          │                          │
	 │                          │  Generate Verification   │
	 │                          │  Token (GUID)            │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │                          │  Send Verification Email │
	 │                          │  (Background Job)        │
	 │                          │                          │
	 │   201 Created            │                          │
	 │<─────────────────────────┤                          │
	 │   { userId, message }    │                          │
	 │                          │                          │
	 │  User clicks email link  │                          │
	 │  GET /api/auth/verify-   │                          │
	 │      email?token=xxx     │                          │
	 ├─────────────────────────>│                          │
	 │                          │                          │
	 │                          │  Mark Email Verified     │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │   200 OK                 │                          │
	 │<─────────────────────────┤                          │
	 │   { message: "Email      │                          │
	 │     verified!" }         │                          │
```

**Implementation Details:**
- ✅ User created with `EmailVerified = false`
- ✅ Generate unique verification token (GUID + expiry 24h)
- ✅ Send email with verification link
- ✅ Token stored in `EmailVerificationToken` table
- ✅ On verification: mark user as verified, delete token
- ✅ If user tries to login before verification → return 403 Forbidden

---

### **2. Login Flow (with Refresh Token)**

```
┌─────────┐                ┌─────────┐                ┌──────────┐
│ Client  │                │   API   │                │ Database │
└────┬────┘                └────┬────┘                └────┬─────┘
	 │                          │                          │
	 │  POST /api/auth/login    │                          │
	 ├─────────────────────────>│                          │
	 │  { email, password }     │                          │
	 │                          │                          │
	 │                          │  Validate Credentials    │
	 │                          ├─────────────────────────>│
	 │                          │  Check EmailVerified     │
	 │                          │  Check Account Locked    │
	 │                          │                          │
	 │                          │  Generate Access Token   │
	 │                          │  (JWT, expires 15min)    │
	 │                          │                          │
	 │                          │  Generate Refresh Token  │
	 │                          │  (GUID, expires 7 days)  │
	 │                          ├─────────────────────────>│
	 │                          │  Store in RefreshTokens  │
	 │                          │                          │
	 │                          │  Create Session Record   │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │   200 OK                 │                          │
	 │<─────────────────────────┤                          │
	 │   {                      │                          │
	 │     accessToken: "...",  │                          │
	 │     refreshToken: "...", │                          │
	 │     expiresIn: 900       │                          │
	 │   }                      │                          │
	 │                          │                          │
	 │  Store in localStorage   │                          │
	 │  or httpOnly cookie      │                          │
```

**Key Points:**
- ✅ Access Token: short-lived (15min), contains user claims
- ✅ Refresh Token: long-lived (7 days), stored in DB
- ✅ Refresh token is **single-use** (deleted after refresh)
- ✅ Client stores both tokens securely

---

### **3. Auto Token Refresh Flow**

```
┌─────────┐                ┌─────────┐                ┌──────────┐
│ Client  │                │   API   │                │ Database │
└────┬────┘                └────┬────┘                └────┬─────┘
	 │                          │                          │
	 │  GET /api/todos          │                          │
	 ├─────────────────────────>│                          │
	 │  Authorization: Bearer   │                          │
	 │  (expired access token)  │                          │
	 │                          │                          │
	 │   401 Unauthorized       │                          │
	 │<─────────────────────────┤                          │
	 │   { error: "Token        │                          │
	 │     expired" }           │                          │
	 │                          │                          │
	 │  Client detects 401      │                          │
	 │  POST /api/auth/refresh  │                          │
	 ├─────────────────────────>│                          │
	 │  { refreshToken: "..." } │                          │
	 │                          │                          │
	 │                          │  Validate Refresh Token  │
	 │                          ├─────────────────────────>│
	 │                          │  Check expiry            │
	 │                          │  Check not revoked       │
	 │                          │                          │
	 │                          │  Generate New Access     │
	 │                          │  Token (15min)           │
	 │                          │                          │
	 │                          │  Generate New Refresh    │
	 │                          │  Token (7 days)          │
	 │                          ├─────────────────────────>│
	 │                          │  Delete old refresh      │
	 │                          │  Store new refresh       │
	 │                          │                          │
	 │   200 OK                 │                          │
	 │<─────────────────────────┤                          │
	 │   {                      │                          │
	 │     accessToken: "...",  │                          │
	 │     refreshToken: "...", │                          │
	 │     expiresIn: 900       │                          │
	 │   }                      │                          │
	 │                          │                          │
	 │  Retry original request  │                          │
	 │  GET /api/todos          │                          │
	 ├─────────────────────────>│                          │
	 │  Authorization: Bearer   │                          │
	 │  (new access token)      │                          │
	 │                          │                          │
	 │   200 OK                 │                          │
	 │<─────────────────────────┤                          │
	 │   { todos: [...] }       │                          │
```

**Client-Side Implementation (Blazor):**
```csharp
// In ErrorHandlingHttpMessageHandler.cs
if (response.StatusCode == HttpStatusCode.Unauthorized)
{
	// Try to refresh token
	var refreshed = await _authService.RefreshTokenAsync();
	if (refreshed)
	{
		// Retry original request with new token
		return await base.SendAsync(request, cancellationToken);
	}
	else
	{
		// Refresh failed, redirect to login
		_navigation.NavigateTo("/login");
	}
}
```

---

### **4. Forgot Password Flow**

```
┌─────────┐                ┌─────────┐                ┌──────────┐
│ Client  │                │   API   │                │ Database │
└────┬────┘                └────┬────┘                └────┬─────┘
	 │                          │                          │
	 │  POST /api/auth/         │                          │
	 │       forgot-password    │                          │
	 ├─────────────────────────>│                          │
	 │  { email: "user@..." }   │                          │
	 │                          │                          │
	 │                          │  Find User by Email      │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │                          │  Generate Reset Token    │
	 │                          │  (GUID, expires 1h)      │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │                          │  Send Reset Email        │
	 │                          │  with link:              │
	 │                          │  /reset-password?        │
	 │                          │    token=xxx             │
	 │                          │                          │
	 │   200 OK                 │                          │
	 │<─────────────────────────┤                          │
	 │   { message: "If email   │                          │
	 │     exists, reset link   │                          │
	 │     sent" }              │                          │
	 │                          │                          │
	 │  User clicks email link  │                          │
	 │  Shows reset form        │                          │
	 │                          │                          │
	 │  POST /api/auth/         │                          │
	 │       reset-password     │                          │
	 ├─────────────────────────>│                          │
	 │  {                       │                          │
	 │    token: "xxx",         │                          │
	 │    newPassword: "..."    │                          │
	 │  }                       │                          │
	 │                          │                          │
	 │                          │  Validate Token          │
	 │                          ├─────────────────────────>│
	 │                          │  Check expiry            │
	 │                          │                          │
	 │                          │  Hash New Password       │
	 │                          │  Update User             │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │                          │  Delete Reset Token      │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │                          │  Revoke All Sessions     │
	 │                          │  (security best practice)│
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │   200 OK                 │                          │
	 │<─────────────────────────┤                          │
	 │   { message: "Password   │                          │
	 │     reset successful" }  │                          │
```

**Security Notes:**
- ✅ **Never** reveal if email exists (always return 200 OK)
- ✅ Token expires in 1 hour
- ✅ Token is single-use
- ✅ After reset, revoke all existing sessions (force re-login)

---

### **5. Logout Flow (Single Device)**

```
┌─────────┐                ┌─────────┐                ┌──────────┐
│ Client  │                │   API   │                │ Database │
└────┬────┘                └────┬────┘                └────┬─────┘
	 │                          │                          │
	 │  POST /api/auth/logout   │                          │
	 ├─────────────────────────>│                          │
	 │  Authorization: Bearer   │                          │
	 │  { refreshToken: "..." } │                          │
	 │                          │                          │
	 │                          │  Delete Refresh Token    │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │                          │  Mark Session as Revoked │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │   204 No Content         │                          │
	 │<─────────────────────────┤                          │
	 │                          │                          │
	 │  Clear local storage     │                          │
	 │  Redirect to /login      │                          │
```

**Server-Side Token Revocation:**
- Option 1: **Blacklist** (store revoked tokens in Redis/DB until expiry)
- Option 2: **Session-based** (delete session record, validate session on each request)
- ✅ **Recommended:** Use refresh token deletion + short access token expiry (15min)

---

### **6. Logout All Devices**

```
┌─────────┐                ┌─────────┐                ┌──────────┐
│ Client  │                │   API   │                │ Database │
└────┬────┘                └────┬────┘                └────┬─────┘
	 │                          │                          │
	 │  POST /api/auth/         │                          │
	 │       logout-all         │                          │
	 ├─────────────────────────>│                          │
	 │  Authorization: Bearer   │                          │
	 │                          │                          │
	 │                          │  Delete ALL Refresh      │
	 │                          │  Tokens for User         │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │                          │  Revoke ALL Sessions     │
	 │                          ├─────────────────────────>│
	 │                          │                          │
	 │   204 No Content         │                          │
	 │<─────────────────────────┤                          │
	 │                          │                          │
	 │  Clear local storage     │                          │
	 │  Redirect to /login      │                          │
```

**Use Cases:**
- User suspects account compromise
- User lost device
- Security settings change

---

## 🗄️ Database Schema Changes

### **New Tables**

#### **1. RefreshTokens**
```csharp
public class RefreshToken : Entity
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public string Token { get; set; }           // GUID or secure random
	public DateTime ExpiresAt { get; set; }     // 7 days from creation
	public DateTime CreatedAt { get; set; }
	public string? DeviceInfo { get; set; }     // Browser/OS info
	public string? IpAddress { get; set; }
	public bool IsRevoked { get; set; }
	public DateTime? RevokedAt { get; set; }

	// Navigation
	public User User { get; set; }
}
```

#### **2. EmailVerificationTokens**
```csharp
public class EmailVerificationToken : Entity
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public string Token { get; set; }           // GUID
	public DateTime ExpiresAt { get; set; }     // 24 hours from creation
	public DateTime CreatedAt { get; set; }

	// Navigation
	public User User { get; set; }
}
```

#### **3. PasswordResetTokens**
```csharp
public class PasswordResetToken : Entity
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public string Token { get; set; }           // GUID
	public DateTime ExpiresAt { get; set; }     // 1 hour from creation
	public DateTime CreatedAt { get; set; }
	public bool IsUsed { get; set; }
	public DateTime? UsedAt { get; set; }

	// Navigation
	public User User { get; set; }
}
```

#### **4. UserSessions**
```csharp
public class UserSession : Entity
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public Guid RefreshTokenId { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime LastActivityAt { get; set; }
	public string? DeviceInfo { get; set; }
	public string? IpAddress { get; set; }
	public string? UserAgent { get; set; }
	public bool IsRevoked { get; set; }

	// Navigation
	public User User { get; set; }
	public RefreshToken RefreshToken { get; set; }
}
```

### **User Table Enhancements**
```csharp
public sealed class User : Entity
{
	public Guid Id { get; set; }
	public string Email { get; set; }
	public string FirstName { get; set; }
	public string LastName { get; set; }
	public string PasswordHash { get; set; }

	// ✅ New fields
	public bool EmailVerified { get; set; }
	public DateTime? EmailVerifiedAt { get; set; }
	public bool IsLocked { get; set; }
	public DateTime? LockedUntil { get; set; }
	public int FailedLoginAttempts { get; set; }
	public DateTime? LastLoginAt { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? UpdatedAt { get; set; }

	// Navigation
	public ICollection<RefreshToken> RefreshTokens { get; set; }
	public ICollection<UserSession> Sessions { get; set; }
}
```

---

## 🔐 Security Best Practices

### **1. Token Strategy**

| Token Type | Storage | Lifetime | Purpose |
|------------|---------|----------|---------|
| **Access Token (JWT)** | Memory/localStorage | 15 minutes | API authorization |
| **Refresh Token** | Database | 7 days | Renew access token |
| **Verification Token** | Database | 24 hours | Email verification |
| **Reset Token** | Database | 1 hour | Password reset |

### **2. Password Policy**
```csharp
public class PasswordPolicy
{
	public const int MinLength = 8;
	public const int MaxLength = 128;
	public const bool RequireUppercase = true;
	public const bool RequireLowercase = true;
	public const bool RequireDigit = true;
	public const bool RequireSpecialChar = true;
	public static readonly string SpecialChars = @"!@#$%^&*()_+-=[]{}|;:,.<>?";
}
```

### **3. Account Lockout**
- ✅ Lock account after **5 failed login attempts**
- ✅ Lock duration: **15 minutes**
- ✅ Reset counter on successful login
- ✅ Notify user via email on lockout

### **4. Email Sending**
```csharp
public interface IEmailSender
{
	Task SendVerificationEmailAsync(string email, string token);
	Task SendPasswordResetEmailAsync(string email, string token);
	Task SendPasswordChangedNotificationAsync(string email);
	Task SendAccountLockedNotificationAsync(string email);
}
```

**Providers:**
- ✅ Development: File-based (save to `/emails` folder)
- ✅ Production: SendGrid / AWS SES / Azure Communication Services

---

## 📊 Industry Comparison

### **How Major SaaS Platforms Handle Auth**

| Feature | Auth0 | AWS Cognito | Microsoft Entra | Your App |
|---------|-------|-------------|-----------------|----------|
| Email Verification | ✅ | ✅ | ✅ | ❌ → ✅ |
| Refresh Token | ✅ | ✅ | ✅ | ❌ → ✅ |
| Forgot/Reset Password | ✅ | ✅ | ✅ | ❌ → ✅ |
| Session Management | ✅ | ✅ | ✅ | ❌ → ✅ |
| Account Lockout | ✅ | ✅ | ✅ | ❌ → ✅ |
| 2FA | ✅ | ✅ | ✅ | ❌ (Phase 2) |
| OAuth/Social Login | ✅ | ✅ | ✅ | ❌ (Phase 3) |
| Passwordless | ✅ | ✅ | ✅ | ❌ (Phase 3) |

---

## 🚀 Implementation Phases

### **Phase 1: Core Auth (Week 1-2)**
1. ✅ Refresh Token mechanism
2. ✅ Email Verification
3. ✅ Forgot/Reset Password
4. ✅ Change Password
5. ✅ Logout (single + all devices)

### **Phase 2: Security Hardening (Week 3)**
6. ✅ Account Lockout
7. ✅ Session Management
8. ✅ Email notifications
9. ✅ Password policy enforcement

### **Phase 3: Advanced (Optional, Week 4+)**
10. ❌ Two-Factor Authentication (TOTP)
11. ❌ OAuth/Social Login (Google, Microsoft, GitHub)
12. ❌ Passwordless (Magic Link)
13. ❌ Audit Logging

---

## 📝 Sample Implementation (Refresh Token)

### **Domain/Users/RefreshToken.cs**
```csharp
namespace Domain.Users;

public sealed class RefreshToken : Entity
{
	public Guid Id { get; private set; }
	public Guid UserId { get; private set; }
	public string Token { get; private set; }
	public DateTime ExpiresAt { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public string? DeviceInfo { get; private set; }
	public string? IpAddress { get; private set; }
	public bool IsRevoked { get; private set; }
	public DateTime? RevokedAt { get; private set; }

	private RefreshToken() { } // EF Core

	public static RefreshToken Create(
		Guid userId,
		string token,
		string? deviceInfo,
		string? ipAddress)
	{
		return new RefreshToken
		{
			Id = Guid.NewGuid(),
			UserId = userId,
			Token = token,
			ExpiresAt = DateTime.UtcNow.AddDays(7),
			CreatedAt = DateTime.UtcNow,
			DeviceInfo = deviceInfo,
			IpAddress = ipAddress,
			IsRevoked = false
		};
	}

	public bool IsExpired() => DateTime.UtcNow >= ExpiresAt;

	public bool IsValid() => !IsRevoked && !IsExpired();

	public void Revoke()
	{
		IsRevoked = true;
		RevokedAt = DateTime.UtcNow;
	}
}
```

### **Application/Users/RefreshToken/RefreshTokenCommand.cs**
```csharp
public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<LoginResponse>;
```

### **Application/Users/RefreshToken/RefreshTokenCommandHandler.cs**
```csharp
internal sealed class RefreshTokenCommandHandler(
	IApplicationDbContext context,
	ITokenProvider tokenProvider)
	: ICommandHandler<RefreshTokenCommand, LoginResponse>
{
	public async Task<Result<LoginResponse>> Handle(
		RefreshTokenCommand request,
		CancellationToken cancellationToken)
	{
		// 1. Find refresh token
		RefreshToken? refreshToken = await context.RefreshTokens
			.Include(rt => rt.User)
			.FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken, cancellationToken);

		if (refreshToken is null)
		{
			return Result.Failure<LoginResponse>(UserErrors.InvalidRefreshToken);
		}

		// 2. Validate token
		if (!refreshToken.IsValid())
		{
			return Result.Failure<LoginResponse>(UserErrors.RefreshTokenExpired);
		}

		User user = refreshToken.User;

		// 3. Generate new tokens
		string newAccessToken = tokenProvider.Create(user);
		string newRefreshTokenValue = Guid.NewGuid().ToString();

		// 4. Delete old refresh token (single-use)
		context.RefreshTokens.Remove(refreshToken);

		// 5. Create new refresh token
		RefreshToken newRefreshToken = RefreshToken.Create(
			user.Id,
			newRefreshTokenValue,
			deviceInfo: null, // Get from HttpContext
			ipAddress: null   // Get from HttpContext
		);

		context.RefreshTokens.Add(newRefreshToken);

		await context.SaveChangesAsync(cancellationToken);

		// 6. Return response
		return new LoginResponse(
			AccessToken: newAccessToken,
			RefreshToken: newRefreshTokenValue,
			ExpiresIn: 900 // 15 minutes
		);
	}
}
```

### **Web.Api/Endpoints/Auth/RefreshToken.cs**
```csharp
internal sealed class RefreshToken : IEndpoint
{
	public void MapEndpoint(IEndpointRouteBuilder app)
	{
		app.MapPost(AuthRoutes.RefreshToken, async (
			RefreshTokenRequest request,
			ICommandHandler<RefreshTokenCommand, LoginResponse> handler,
			CancellationToken cancellationToken) =>
		{
			var command = new RefreshTokenCommand(request.RefreshToken);

			Result<LoginResponse> result = await handler.Handle(command, cancellationToken);

			return result.Match(Results.Ok, CustomResults.Problem);
		})
		.WithTags(Tags.Auth)
		.AllowAnonymous() // No JWT required
		.WithName("RefreshToken")
		.Produces<LoginResponse>(StatusCodes.Status200OK)
		.ProducesProblem(StatusCodes.Status401Unauthorized);
	}
}
```

---

## 🎯 Client-Side Changes (Blazor)

### **Auto Token Refresh in HTTP Handler**
```csharp
// In ErrorHandlingHttpMessageHandler.cs
protected override async Task<HttpResponseMessage> SendAsync(
	HttpRequestMessage request,
	CancellationToken cancellationToken)
{
	HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

	if (response.StatusCode == HttpStatusCode.Unauthorized)
	{
		// Access token expired, try refresh
		var refreshed = await TryRefreshTokenAsync();

		if (refreshed)
		{
			// Retry original request with new token
			request.Headers.Authorization = new AuthenticationHeaderValue(
				"Bearer",
				await GetAccessTokenAsync()
			);

			response = await base.SendAsync(request, cancellationToken);
		}
		else
		{
			// Refresh failed, logout
			await _authStateProvider.MarkUserAsLoggedOutAsync();
			_navigation.NavigateTo("/login", forceLoad: true);
		}
	}

	return response;
}
```

### **AuthService Enhancement**
```csharp
public async Task<bool> RefreshTokenAsync()
{
	string? refreshToken = await _localStorage.GetItemAsStringAsync("refreshToken");
	if (string.IsNullOrEmpty(refreshToken))
	{
		return false;
	}

	try
	{
		var request = new RefreshTokenRequest(refreshToken);
		var response = await _http.PostAsJsonAsync(AuthRoutes.RefreshToken, request);

		if (response.IsSuccessStatusCode)
		{
			var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();

			// Store new tokens
			await _localStorage.SetItemAsStringAsync("accessToken", loginResponse.AccessToken);
			await _localStorage.SetItemAsStringAsync("refreshToken", loginResponse.RefreshToken);

			return true;
		}

		return false;
	}
	catch
	{
		return false;
	}
}
```

---

## ✅ Checklist Before Going Live

### **Security**
- [ ] HTTPS enforced (no HTTP)
- [ ] Strong password policy
- [ ] Account lockout enabled
- [ ] Email verification required
- [ ] Refresh tokens stored securely in DB
- [ ] Access tokens are short-lived (15min)
- [ ] Password reset tokens expire in 1 hour
- [ ] All sensitive endpoints require authentication
- [ ] CORS configured properly
- [ ] Rate limiting on auth endpoints

### **User Experience**
- [ ] Clear error messages
- [ ] Password strength indicator
- [ ] "Remember me" option
- [ ] "Forgot password?" link
- [ ] Email verification resend option
- [ ] Loading states on auth forms
- [ ] Success/error toasts configured
- [ ] Logout from all devices option

### **Compliance (if applicable)**
- [ ] GDPR consent tracking
- [ ] Data retention policies
- [ ] User data export capability
- [ ] Account deletion flow

---

## 📚 References

### **Microsoft Docs**
- [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [JWT Bearer Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn)
- [Refresh Tokens](https://learn.microsoft.com/en-us/azure/active-directory/develop/refresh-tokens)

### **Industry Standards**
- [OAuth 2.0 RFC 6749](https://datatracker.ietf.org/doc/html/rfc6749)
- [JWT RFC 7519](https://datatracker.ietf.org/doc/html/rfc7519)
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)

### **SaaS Examples**
- Auth0 Documentation
- AWS Cognito Best Practices
- Supabase Auth Architecture

---

## 🎬 Next Steps

1. **Review this plan** with your team
2. **Prioritize features** (I recommend Phase 1 first)
3. **Set up email provider** (SendGrid free tier is good for dev)
4. **Create database migrations** for new tables
5. **Start implementation** (I can help with each endpoint)

Would you like me to start implementing any specific endpoint from this plan?
