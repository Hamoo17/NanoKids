# Nginx Configuration for NanoKids

This document provides the complete nginx configuration for all NanoKids applications.

## Overview

The NanoKids platform consists of:
- **Backend API** (.NET 10 application running on port 5072 via PM2)
- **Master Console** (Next.js app running on port 3001 via PM2)
- **Tenant Application** (Next.js app running on port 3002 via PM2)
- **Landing Page** (Static Next.js export)

## Configuration Files

### 1. Backend API (`/etc/nginx/sites-available/api.nanokids.online`)

```nginx
server {
    listen 80;
    listen [::]:80;
    server_name api.nanokids.online;

    # Redirect HTTP to HTTPS
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    listen [::]:443 ssl http2;
    server_name api.nanokids.online;

    # SSL Configuration (Let's Encrypt)
    ssl_certificate /etc/letsencrypt/live/api.nanokids.online/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.nanokids.online/privkey.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;

    # Proxy to .NET backend (PM2 process on port 5072)
    location / {
        proxy_pass http://localhost:5072;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
        
        # CORS headers for frontend apps
        add_header Access-Control-Allow-Origin * always;
        add_header Access-Control-Allow-Methods "GET, POST, PUT, DELETE, OPTIONS" always;
        add_header Access-Control-Allow-Headers "Authorization, Content-Type, X-Tenant" always;
        
        if ($request_method = OPTIONS) {
            return 204;
        }
    }

    # Logging
    access_log /var/log/nginx/api.nanokids.online.access.log;
    error_log /var/log/nginx/api.nanokids.online.error.log;
}
```

### 2. Master Console (`/etc/nginx/sites-available/console.nanokids.online`)

```nginx
server {
    listen 80;
    listen [::]:80;
    server_name console.nanokids.online;

    # Redirect HTTP to HTTPS
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    listen [::]:443 ssl http2;
    server_name console.nanokids.online;

    # SSL Configuration (Let's Encrypt)
    ssl_certificate /etc/letsencrypt/live/console.nanokids.online/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/console.nanokids.online/privkey.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;

    # Proxy to Next.js Master Console (PM2 process on port 3001)
    location / {
        proxy_pass http://localhost:3001;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection 'upgrade';
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
        
        # Allow iframe embedding (remove X-Frame-Options)
        add_header X-Frame-Options "";
    }

    # Next.js static assets
    location /_next/static/ {
        proxy_pass http://localhost:3001;
        proxy_cache_valid 200 60m;
        add_header Cache-Control "public, max-age=31536000, immutable";
    }

    # Logging
    access_log /var/log/nginx/console.nanokids.online.access.log;
    error_log /var/log/nginx/console.nanokids.online.error.log;
}
```

### 3. Tenant Application (`/etc/nginx/sites-available/all.nanokids.online`)

```nginx
server {
    listen 80;
    listen [::]:80;
    server_name all.nanokids.online *.nanokids.online;

    # Redirect HTTP to HTTPS
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    listen [::]:443 ssl http2;
    server_name all.nanokids.online *.nanokids.online;

    # SSL Configuration (Let's Encrypt wildcard certificate)
    ssl_certificate /etc/letsencrypt/live/nanokids.online/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/nanokids.online/privkey.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;

    # Proxy to Next.js Tenant Application (PM2 process on port 3002)
    location / {
        proxy_pass http://localhost:3002;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection 'upgrade';
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
        
        # Allow iframe embedding (remove X-Frame-Options)
        add_header X-Frame-Options "";
    }

    # Next.js static assets
    location /_next/static/ {
        proxy_pass http://localhost:3002;
        proxy_cache_valid 200 60m;
        add_header Cache-Control "public, max-age=31536000, immutable";
    }

    # Logging
    access_log /var/log/nginx/all.nanokids.online.access.log;
    error_log /var/log/nginx/all.nanokids.online.error.log;
}
```

### 4. Landing Page (`/etc/nginx/sites-available/nanokids.online`)

```nginx
server {
    listen 80;
    listen [::]:80;
    server_name nanokids.online www.nanokids.online;

    # Redirect HTTP to HTTPS
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    listen [::]:443 ssl http2;
    server_name nanokids.online www.nanokids.online;

    # SSL Configuration (Let's Encrypt)
    ssl_certificate /etc/letsencrypt/live/nanokids.online/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/nanokids.online/privkey.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;

    # Root directory for static files
    root /home/nanokids/htdocs/nanokids.online;
    index index.html;

    # Static files - try exact file, then with .html extension, then index.html
    location / {
        try_files $uri $uri.html $uri/ $uri/index.html /index.html;
        add_header X-Frame-Options "";
        add_header Cache-Control "no-cache";
    }

    # Static assets with long cache
    location /_next/static/ {
        add_header Cache-Control "public, max-age=31536000, immutable";
    }

    # Images with cache
    location ~* \.(jpg|jpeg|png|gif|ico|svg|webp)$ {
        expires 1y;
        add_header Cache-Control "public, max-age=31536000, immutable";
    }

    # Logging
    access_log /var/log/nginx/nanokids.online.access.log;
    error_log /var/log/nginx/nanokids.online.error.log;
}
```

## Setup Instructions

### 1. Create Configuration Files

```bash
# Backend API
sudo nano /etc/nginx/sites-available/api.nanokids.online

# Master Console
sudo nano /etc/nginx/sites-available/console.nanokids.online

# Tenant Application
sudo nano /etc/nginx/sites-available/all.nanokids.online

# Landing Page
sudo nano /etc/nginx/sites-available/nanokids.online
```

### 2. Enable Sites

```bash
# Create symbolic links
sudo ln -s /etc/nginx/sites-available/api.nanokids.online /etc/nginx/sites-enabled/
sudo ln -s /etc/nginx/sites-available/console.nanokids.online /etc/nginx/sites-enabled/
sudo ln -s /etc/nginx/sites-available/all.nanokids.online /etc/nginx/sites-enabled/
sudo ln -s /etc/nginx/sites-available/nanokids.online /etc/nginx/sites-enabled/
```

### 3. Test Configuration

```bash
sudo nginx -t
```

### 4. Install SSL Certificates

```bash
# Install certbot
sudo apt install certbot python3-certbot-nginx

# Get certificates
sudo certbot --nginx -d api.nanokids.online
sudo certbot --nginx -d console.nanokids.online
sudo certbot --nginx -d nanokids.online -d www.nanokids.online

# Wildcard certificate for subdomains (requires DNS challenge)
sudo certbot certonly --manual --preferred-challenges dns -d *.nanokids.online -d nanokids.online
```

### 5. Reload Nginx

```bash
sudo systemctl reload nginx
```

## PM2 Process Management

### Start All Processes

```bash
# Backend API (from deployment directory)
cd /home/nanokids-api/App
pm2 start dotnet --name nanokids-api -- NanoKids.Api.dll

# Master Console (from deployment directory)
cd /home/nanokids-console/master-console
pm2 start npm --name master-console -- start -- -p 3001

# Tenant Application (from deployment directory)
cd /home/nanokids-all/tenant-app
pm2 start npm --name tenant-app -- start -- -p 3002

# Save PM2 configuration
pm2 save
pm2 startup
```

### Monitor Processes

```bash
# View all processes
pm2 list

# View logs
pm2 logs nanokids-api
pm2 logs master-console
pm2 logs tenant-app

# Restart processes
pm2 restart nanokids-api
pm2 restart master-console
pm2 restart tenant-app
```

## Troubleshooting

### Issue: Page shows "Loading..." after refresh

**Cause**: Using static export with client-side routing  
**Solution**: Use Next.js standalone server mode (already configured in this setup)

### Issue: 502 Bad Gateway

**Cause**: PM2 process not running  
**Solution**:
```bash
pm2 list  # Check if process is running
pm2 restart <process-name>  # Restart if needed
```

### Issue: Changes not reflecting

**Solution**:
```bash
# Clear PM2 logs
pm2 flush

# Restart with --update-env flag
pm2 restart <process-name> --update-env

# Or delete and restart
pm2 delete <process-name>
cd /path/to/app
pm2 start npm --name <process-name> -- start -- -p <port>
```

### Issue: CORS errors from frontend

**Cause**: Missing CORS headers on API  
**Solution**: Check API nginx config includes CORS headers (already configured above)

## Monitoring

### Check Nginx Status

```bash
sudo systemctl status nginx
sudo nginx -t  # Test configuration
```

### Check PM2 Status

```bash
pm2 status
pm2 monit  # Interactive monitoring
```

### Check Logs

```bash
# Nginx logs
sudo tail -f /var/log/nginx/api.nanokids.online.access.log
sudo tail -f /var/log/nginx/console.nanokids.online.access.log

# PM2 logs
pm2 logs nanokids-api --lines 100
pm2 logs master-console --lines 100
```

## Security Notes

- All traffic is redirected to HTTPS
- SSL/TLS 1.2+ enforced
- CORS headers configured for API
- X-Frame-Options removed to allow iframe embedding (if needed)
- Static assets cached for 1 year
- HTML/API responses not cached

## Port Summary

| Application | Port | Process Manager | Nginx Proxy |
|-------------|------|-----------------|-------------|
| Backend API | 5072 | PM2 | api.nanokids.online |
| Master Console | 3001 | PM2 | console.nanokids.online |
| Tenant App | 3002 | PM2 | all.nanokids.online, *.nanokids.online |
| Landing Page | N/A | Static files | nanokids.online |
