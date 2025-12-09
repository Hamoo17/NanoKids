# GitHub Secrets Configuration

This document explains how to configure GitHub Secrets for the NanoKids deployment workflow.

## Required Secrets

The deployment workflow requires the following secrets to be configured in your GitHub repository:

### 1. `DB_PASSWORD`
**Value**: `ahmed412Magdy`  
**Description**: PostgreSQL database password for all databases (TenantStore, tenant databases, and DesignTime)

### 2. `JWT_SECRET`
**Value**: Generate a secure random string (minimum 32 characters)  
**Description**: Secret key used for JWT token signing and validation

**Generate a secure JWT secret:**
```bash
# Option 1: Using openssl
openssl rand -base64 48

# Option 2: Using PowerShell
[Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }))

# Option 3: Using online generator
# Visit: https://generate-random.org/api-token-generator?count=1&length=64
```

## How to Add Secrets to GitHub

### Method 1: Via GitHub Web Interface

1. Go to your repository: `https://github.com/Hamoo17/NanoKids`
2. Click **Settings** (top menu)
3. In the left sidebar, click **Secrets and variables** → **Actions**
4. Click **New repository secret**
5. Add each secret:
   - **Name**: `DB_PASSWORD`
   - **Value**: `ahmed412Magdy`
   - Click **Add secret**
   
   Repeat for:
   - **Name**: `JWT_SECRET`
   - **Value**: Your generated secure random string
   - Click **Add secret**

### Method 2: Via GitHub CLI

```bash
# Install GitHub CLI if not already installed
# https://cli.github.com/

# Authenticate
gh auth login

# Add DB_PASSWORD secret
gh secret set DB_PASSWORD --body "ahmed412Magdy" --repo Hamoo17/NanoKids

# Add JWT_SECRET secret (replace with your generated secret)
gh secret set JWT_SECRET --body "YOUR_GENERATED_SECRET_HERE" --repo Hamoo17/NanoKids

# Verify secrets were added
gh secret list --repo Hamoo17/NanoKids
```

## Environment Variables in Production

Once secrets are configured, the deployment workflow will automatically create:

### Backend Configuration (`/home/nanokids-api/App/appsettings.Production.json`)
```json
{
  "ConnectionStrings": {
    "TenantStore": "Host=localhost;Port=5432;Database=NanoKids_TenantStore;Username=postgres;Password=ahmed412Magdy",
    "TenantTemplate": "Host=localhost;Port=5432;Username=postgres;Password=ahmed412Magdy",
    "DesignTime": "Host=localhost;Port=5432;Database=NanoKids_DesignTime;Username=postgres;Password=ahmed412Magdy"
  },
  "Jwt": {
    "Secret": "<YOUR_JWT_SECRET>",
    "Issuer": "NanoKids",
    "Audience": "NanoKids",
    "ExpirationMinutes": 60
  }
}
```

### Frontend Environment Files
All frontend apps will be configured with:
```env
NEXT_PUBLIC_API_URL=https://api.nanokids.online
```

**Files created:**
- `frontend/apps/master-console/.env.production`
- `frontend/apps/tenant-app/.env.production`
- `frontend/apps/landing-page/.env.production`

## Security Best Practices

### ✅ DO:
- Use GitHub Secrets for all sensitive data (passwords, API keys, tokens)
- Generate strong, random JWT secrets (minimum 32 characters)
- Rotate secrets periodically (recommended: every 90 days)
- Use different secrets for development and production
- Limit repository access to trusted team members only
- Use environment-specific secrets when possible

### ❌ DON'T:
- Never commit secrets to Git repository
- Never hardcode passwords in source code
- Never share secrets via email or chat
- Never use weak or predictable passwords
- Never reuse secrets across environments
- Never log sensitive data

## Updating Secrets

If you need to change a secret:

1. **Via GitHub Web Interface**:
   - Go to Settings → Secrets and variables → Actions
   - Click on the secret name
   - Click **Update secret**
   - Enter new value and save

2. **Via GitHub CLI**:
   ```bash
   # Update existing secret
   gh secret set DB_PASSWORD --body "new_password" --repo Hamoo17/NanoKids
   ```

3. **Trigger Redeployment**:
   ```bash
   # Changes will apply on next deployment
   git commit --allow-empty -m "trigger redeploy with new secrets"
   git push origin main
   ```

## Verifying Secrets

After adding secrets, verify they're configured:

```bash
# List all secrets (values are hidden)
gh secret list --repo Hamoo17/NanoKids

# Expected output:
# DB_PASSWORD   Updated YYYY-MM-DD
# JWT_SECRET    Updated YYYY-MM-DD
```

## Troubleshooting

### Secret Not Working

1. **Check secret name** - Must match exactly (case-sensitive)
2. **Check for spaces** - Trim leading/trailing whitespace from secret values
3. **Re-deploy** - Push a new commit to trigger workflow with updated secrets
4. **Check logs** - Review GitHub Actions logs for errors

### Connection Errors

If database connection fails:
```bash
# On server, test connection manually
psql -h localhost -U postgres -d NanoKids_TenantStore

# If password fails, verify PostgreSQL password:
sudo -u postgres psql
ALTER USER postgres PASSWORD 'ahmed412Magdy';
\q
```

### JWT Errors

If JWT authentication fails:
```bash
# Verify JWT secret length
echo -n "YOUR_SECRET" | wc -c  # Should be >= 32

# Test JWT generation
curl -X POST https://api.nanokids.online/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@nanokids.com","password":"Admin@123"}'
```

## Production Checklist

Before deploying to production:

- [ ] GitHub Secrets configured (`DB_PASSWORD`, `JWT_SECRET`)
- [ ] PostgreSQL password updated to match `DB_PASSWORD`
- [ ] JWT secret is strong and unique (min 32 chars)
- [ ] All frontend apps point to `https://api.nanokids.online`
- [ ] SSL certificates installed for all domains
- [ ] Firewall configured to allow HTTPS (port 443)
- [ ] Backup strategy in place
- [ ] Monitoring configured (PM2, logs)

## Support

For issues with secrets configuration:
- Check GitHub Actions logs: https://github.com/Hamoo17/NanoKids/actions
- Review workflow file: `.github/workflows/deploy.yml`
- See deployment docs: `.github/DEPLOYMENT_CHECKLIST.md`
