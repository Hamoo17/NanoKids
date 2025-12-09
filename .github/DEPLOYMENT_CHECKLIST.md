# NanoKids Deployment Checklist

Use this checklist to ensure your self-hosted deployment is properly configured.

## Pre-Deployment Checklist

### ✅ Server Setup
- [ ] Self-hosted runner installed and running
- [ ] .NET 10.0 SDK installed (`dotnet --version`)
- [ ] Node.js 20.x installed (`node --version`)
- [ ] pnpm 8.x installed (`pnpm --version`)
- [ ] PM2 installed globally (`pm2 --version`)
- [ ] Nginx installed and running (`sudo systemctl status nginx`)

### ✅ Directory Structure
- [ ] `/home/nanokids-api/App` exists with proper permissions
- [ ] `/home/nanokids-console/htdocs/console.nanokids.online` exists
- [ ] `/home/nanokids-all/htdocs/all.nanokids.online` exists
- [ ] `/home/nanokids/htdocs/nanokids.online` exists

### ✅ Database Setup
- [ ] PostgreSQL installed and running
- [ ] Database user created with proper permissions
- [ ] Master database `NanoKids_TenantStore` created
- [ ] Connection strings configured in production `appsettings.json`

### ✅ Domain Configuration
- [ ] DNS records pointing to server:
  - [ ] `nanokids.online` → Server IP
  - [ ] `console.nanokids.online` → Server IP
  - [ ] `all.nanokids.online` → Server IP
  - [ ] `api.nanokids.online` → Server IP
- [ ] Nginx virtual hosts configured for all domains
- [ ] SSL certificates obtained (Let's Encrypt recommended)

### ✅ GitHub Configuration
- [ ] Self-hosted runner added to repository
- [ ] Runner service enabled and started
- [ ] Deployment workflow file committed (`.github/workflows/deploy.yml`)

## First-Time Deployment Steps

### 1. Configure Production Settings

Create `/home/nanokids-api/App/appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "TenantStore": "Host=localhost;Port=5432;Database=NanoKids_TenantStore;Username=postgres;Password=YOUR_SECURE_PASSWORD",
    "TenantTemplate": "Host=localhost;Port=5432;Username=postgres;Password=YOUR_SECURE_PASSWORD",
    "DesignTime": "Host=localhost;Port=5432;Database=NanoKids_DesignTime;Username=postgres;Password=YOUR_SECURE_PASSWORD"
  },
  "Jwt": {
    "Secret": "GENERATE_A_SECURE_SECRET_AT_LEAST_32_CHARACTERS_LONG",
    "Issuer": "NanoKids",
    "Audience": "NanoKids",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 2. Initialize Backend Manually (First Time)

```bash
cd /home/nanokids-api/App
dotnet NanoKids.Api.dll

# In another terminal, test:
curl http://localhost:5072/health

# Stop with Ctrl+C, then start with PM2:
pm2 start dotnet --name nanokids-api -- NanoKids.Api.dll
pm2 save
pm2 startup
```

### 3. Configure Frontend Environment Variables

Create production environment files in each frontend app:

**Master Console**: `frontend/apps/master-console/.env.production`
```env
NEXT_PUBLIC_API_URL=https://api.nanokids.online
```

**Tenant App**: `frontend/apps/tenant-app/.env.production`
```env
NEXT_PUBLIC_API_URL=https://api.nanokids.online
```

**Landing Page**: `frontend/apps/landing-page/.env.production`
```env
NEXT_PUBLIC_API_URL=https://api.nanokids.online
```

### 4. Trigger First Deployment

```bash
# Commit and push to trigger workflow
git add .
git commit -m "feat: add production deployment configuration"
git push origin main

# Monitor deployment
# Go to: https://github.com/Hamoo17/NanoKids/actions
```

## Post-Deployment Verification

### ✅ Backend API
- [ ] API is running: `curl https://api.nanokids.online/health`
- [ ] PM2 shows process: `pm2 list`
- [ ] Database migrations applied successfully
- [ ] Logs show no errors: `pm2 logs nanokids-api`

### ✅ Frontend Applications
- [ ] Landing page accessible: `https://nanokids.online`
- [ ] Master console accessible: `https://console.nanokids.online`
- [ ] Tenant app accessible: `https://all.nanokids.online`
- [ ] Static files served correctly
- [ ] Images and assets loading
- [ ] API calls working from frontend

### ✅ SSL/HTTPS
- [ ] All domains redirect HTTP → HTTPS
- [ ] SSL certificates valid
- [ ] No mixed content warnings
- [ ] HSTS headers configured

### ✅ Security
- [ ] Firewall rules configured
- [ ] SSH key-based authentication only
- [ ] Database accessible only from localhost
- [ ] Sensitive files protected (appsettings.Production.json)
- [ ] GitHub secrets configured for sensitive data

## Ongoing Maintenance

### Daily
- [ ] Monitor PM2 processes: `pm2 monit`
- [ ] Check disk space: `df -h`
- [ ] Review error logs: `pm2 logs nanokids-api --err`

### Weekly
- [ ] Review GitHub Actions deployment logs
- [ ] Check Nginx access logs for anomalies
- [ ] Verify database backups
- [ ] Update system packages: `sudo apt update && sudo apt upgrade`

### Monthly
- [ ] Review SSL certificate expiration
- [ ] Audit user access and permissions
- [ ] Performance optimization review
- [ ] Database vacuum and optimize

## Troubleshooting Common Issues

### Deployment Fails
```bash
# Check runner status
cd ~/actions-runner
sudo systemctl status actions.runner.*

# View runner logs
tail -f ~/actions-runner/_diag/Runner_*.log
```

### Backend Not Starting
```bash
# Check PM2 logs
pm2 logs nanokids-api --lines 50

# Check port availability
sudo netstat -tulpn | grep 5072

# Test manual start
cd /home/nanokids-api/App
dotnet NanoKids.Api.dll
```

### Frontend Not Updating
```bash
# Verify build output exists
ls -la /home/nanokids-console/htdocs/console.nanokids.online/
ls -la /home/nanokids-all/htdocs/all.nanokids.online/
ls -la /home/nanokids/htdocs/nanokids.online/

# Clear browser cache
# Hard refresh: Ctrl+Shift+R

# Check Nginx configuration
sudo nginx -t
sudo systemctl reload nginx
```

### Database Connection Issues
```bash
# Test PostgreSQL connection
psql -h localhost -U postgres -d NanoKids_TenantStore

# Check PostgreSQL service
sudo systemctl status postgresql

# Review connection string in appsettings.Production.json
```

## Rollback Procedure

If deployment fails and you need to rollback:

```bash
# 1. Restore previous backend version
pm2 stop nanokids-api
# Restore from backup or previous commit

# 2. Restart backend
pm2 restart nanokids-api

# 3. Restore frontend static files from backup
# (Keep backups before each deployment)

# 4. Revert Git commit if needed
git revert HEAD
git push origin main
```

## Backup Strategy

### Automated Backups
```bash
# Create backup script: /home/scripts/backup.sh
#!/bin/bash
DATE=$(date +%Y%m%d_%H%M%S)
BACKUP_DIR="/home/backups/$DATE"

mkdir -p $BACKUP_DIR

# Backup databases
pg_dump -h localhost -U postgres NanoKids_TenantStore > $BACKUP_DIR/tenantstore.sql
pg_dump -h localhost -U postgres NanoKids_Tenant_Demo > $BACKUP_DIR/demo.sql

# Backup application files
cp -r /home/nanokids-api/App $BACKUP_DIR/backend
cp -r /home/nanokids $BACKUP_DIR/frontend

# Backup configurations
cp /home/nanokids-api/App/appsettings.Production.json $BACKUP_DIR/

# Keep only last 7 days
find /home/backups -type d -mtime +7 -exec rm -rf {} +

# Setup cron job: crontab -e
# 0 2 * * * /home/scripts/backup.sh
```

## Support Contacts

- **DevOps**: [Your Email]
- **GitHub Repository**: https://github.com/Hamoo17/NanoKids
- **Documentation**: See `.github/RUNNER_SETUP.md`
