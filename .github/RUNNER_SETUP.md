# GitHub Actions Self-Hosted Runner Setup

This document explains how to set up and configure a self-hosted GitHub Actions runner for the NanoKids deployment workflow.

## Prerequisites

Your self-hosted server must have the following installed:

### 1. .NET SDK 10.0
```bash
# Download and install .NET 10.0 SDK
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --version latest
```

### 2. Node.js 20.x
```bash
# Using NodeSource repository
curl -fsSL https://deb.nodesource.com/setup_20.x | sudo -E bash -
sudo apt-get install -y nodejs
```

### 3. pnpm 8.x
```bash
npm install -g pnpm@8
```

### 4. PM2 (Process Manager)
```bash
npm install -g pm2
```

## Setting Up the Self-Hosted Runner

### Step 1: Add Runner to GitHub Repository

1. Go to your repository: `https://github.com/Hamoo17/NanoKids`
2. Navigate to **Settings** → **Actions** → **Runners**
3. Click **New self-hosted runner**
4. Select your operating system (Linux)
5. Follow the download and configuration instructions

### Step 2: Download and Configure Runner

```bash
# Create a folder for the runner
mkdir actions-runner && cd actions-runner

# Download the latest runner package (Linux x64)
curl -o actions-runner-linux-x64-2.311.0.tar.gz -L https://github.com/actions/runner/releases/download/v2.311.0/actions-runner-linux-x64-2.311.0.tar.gz

# Extract the installer
tar xzf ./actions-runner-linux-x64-2.311.0.tar.gz

# Configure the runner (use the token from GitHub Settings page)
./config.sh --url https://github.com/Hamoo17/NanoKids --token YOUR_TOKEN_HERE

# Run the runner
./run.sh
```

### Step 3: Install Runner as a Service (Recommended)

```bash
# Install the service
sudo ./svc.sh install

# Start the service
sudo ./svc.sh start

# Check status
sudo ./svc.sh status
```

## Directory Structure Setup

Create the required deployment directories:

```bash
# Backend API directory
sudo mkdir -p /home/nanokids-api/App
sudo chown -R $USER:$USER /home/nanokids-api

# Master Console directory
sudo mkdir -p /home/nanokids-console/htdocs/console.nanokids.online
sudo chown -R $USER:$USER /home/nanokids-console

# Tenant Application directory
sudo mkdir -p /home/nanokids-all/htdocs/all.nanokids.online
sudo chown -R $USER:$USER /home/nanokids-all

# Landing Page directory
sudo mkdir -p /home/nanokids/htdocs/nanokids.online
sudo chown -R $USER:$USER /home/nanokids
```

## PM2 Configuration

### Initial Backend Setup

If deploying for the first time, you can manually start the backend:

```bash
cd /home/nanokids-api/App
pm2 start dotnet --name nanokids-api -- NanoKids.Api.dll
pm2 save
pm2 startup
```

### PM2 Commands

```bash
# View all processes
pm2 list

# View logs
pm2 logs nanokids-api

# Monitor
pm2 monit

# Restart
pm2 restart nanokids-api

# Stop
pm2 stop nanokids-api

# Delete
pm2 delete nanokids-api
```

## Web Server Configuration

### Nginx Configuration for Frontend Apps

#### Master Console (console.nanokids.online)
```nginx
server {
    listen 80;
    server_name console.nanokids.online;
    root /home/nanokids-console/htdocs/console.nanokids.online;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }
}
```

#### Tenant Application (all.nanokids.online)
```nginx
server {
    listen 80;
    server_name all.nanokids.online;
    root /home/nanokids-all/htdocs/all.nanokids.online;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }
}
```

#### Landing Page (nanokids.online)
```nginx
server {
    listen 80;
    server_name nanokids.online www.nanokids.online;
    root /home/nanokids/htdocs/nanokids.online;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }
}
```

#### Backend API (api.nanokids.online)
```nginx
server {
    listen 80;
    server_name api.nanokids.online;

    location / {
        proxy_pass http://localhost:5072;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### Apply Nginx Configuration

```bash
# Test configuration
sudo nginx -t

# Reload Nginx
sudo systemctl reload nginx
```

## Troubleshooting

### Runner Not Starting
```bash
# Check runner logs
cd ~/actions-runner
./run.sh

# Check service status
sudo systemctl status actions.runner.*
```

### Permission Issues
```bash
# Ensure correct ownership
sudo chown -R $USER:$USER /home/nanokids-api
sudo chown -R $USER:$USER /home/nanokids-console
sudo chown -R $USER:$USER /home/nanokids-all
sudo chown -R $USER:$USER /home/nanokids
```

### PM2 Process Not Starting
```bash
# Check PM2 logs
pm2 logs nanokids-api --lines 100

# Verify .NET is accessible
dotnet --version

# Check if port is available
sudo netstat -tulpn | grep 5072
```

### Build Failures
```bash
# Verify Node.js version
node --version  # Should be 20.x

# Verify pnpm version
pnpm --version  # Should be 8.x

# Verify .NET version
dotnet --version  # Should be 10.x
```

## Security Considerations

1. **Runner Isolation**: Run the GitHub Actions runner under a dedicated user account with minimal permissions
2. **Firewall**: Configure firewall rules to restrict access to deployment directories
3. **SSL/TLS**: Use Let's Encrypt or similar to enable HTTPS for all domains
4. **Secrets**: Store sensitive configuration (database passwords, JWT secrets) in GitHub Secrets
5. **Backups**: Implement automated backups of deployment directories and databases

## Workflow Behavior

When code is pushed to the `main` branch:

1. ✅ Code is checked out from GitHub
2. ✅ .NET backend is built and published to `/home/nanokids-api/App`
3. ✅ PM2 automatically restarts (or starts) the `nanokids-api` process
4. ✅ Frontend apps are built with Next.js
5. ✅ Static files are deployed to their respective directories
6. ✅ Deployment summary is displayed in GitHub Actions logs

## Monitoring

```bash
# View deployment logs in GitHub Actions
# Go to: https://github.com/Hamoo17/NanoKids/actions

# Monitor backend API
pm2 monit

# Check Nginx logs
sudo tail -f /var/log/nginx/access.log
sudo tail -f /var/log/nginx/error.log

# Check system resources
htop
df -h
```

## Support

For issues with the deployment workflow, check:
1. GitHub Actions logs in the repository
2. PM2 logs: `pm2 logs nanokids-api`
3. Nginx error logs: `sudo tail -f /var/log/nginx/error.log`
4. Runner logs: `~/actions-runner/_diag/` directory
