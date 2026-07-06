# MilkKhata — Complete Deployment Guide

## Architecture Overview

```
┌─────────────────────────────────────────────────────────┐
│                    CLIENT LAYER                          │
│   React Native App (Expo)  ←→  MilkKhata.API (REST)    │
└─────────────────────────────────────────────────────────┘
           │                          │
           ▼                          ▼
┌──────────────────┐      ┌─────────────────────────┐
│  Mobile Device   │      │  ASP.NET Core 8 API      │
│  (Android/iOS)   │      │  ├─ Controllers          │
│                  │      │  ├─ Services              │
│  Zustand Store   │      │  ├─ Repositories          │
│  AsyncStorage    │      │  └─ EF Core + PostgreSQL  │
└──────────────────┘      └─────────────────────────┘
```

---

## Quick Start (Local Development)

### 1. Prerequisites
- .NET 8 SDK: https://dotnet.microsoft.com/download
- PostgreSQL 14+: https://www.postgresql.org/download
- Node.js 18+: https://nodejs.org
- Expo CLI: `npm install -g expo-cli`

### 2. Backend Setup

```bash
cd MilkKhata.API

# Run automated setup
chmod +x setup.sh
./setup.sh

# Manual steps if needed:
dotnet restore
dotnet ef database update
dotnet run
```

API available at: http://localhost:5000
Swagger UI at: http://localhost:5000 (root)

### 3. Mobile App Setup

```bash
cd MilkKhata

# Install dependencies
npm install

# Point to your local API
# Edit: src/constants/env.ts
# development.API_BASE_URL = 'http://YOUR_LOCAL_IP:5000/api'

# Start Expo
npm start

# Scan QR with Expo Go app on your phone
```

### 4. Demo Credentials
- Mobile: `9999999999`
- Password: `demo1234`

---

## Production Deployment

### Option A: Docker Compose (Recommended)

```bash
cd MilkKhata.API

# Edit JWT key and DB password in docker-compose.yml
nano docker-compose.yml

# Deploy
docker-compose up -d

# Check logs
docker-compose logs -f api

# Stop
docker-compose down
```

### Option B: Manual Linux Server (Ubuntu 22.04)

```bash
# Install .NET 8
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0
export PATH=$PATH:~/.dotnet

# Install PostgreSQL
sudo apt-get install -y postgresql postgresql-contrib
sudo systemctl start postgresql
sudo -u postgres createdb milkkhata

# Publish API
dotnet publish -c Release -o /var/www/milkkhata

# Configure environment
sudo nano /etc/environment
# Add:
# ASPNETCORE_ENVIRONMENT=Production
# ConnectionStrings__DefaultConnection="Host=localhost;Database=milkkhata;Username=postgres;Password=YOUR_PASS"
# Jwt__Key="YOUR_VERY_LONG_JWT_SECRET_KEY"

# Run migrations
cd /var/www/milkkhata
dotnet MilkKhata.API.dll -- --migrate-only

# Create systemd service
sudo nano /etc/systemd/system/milkkhata.service
```

**milkkhata.service:**
```ini
[Unit]
Description=MilkKhata API
After=network.target postgresql.service

[Service]
Type=notify
WorkingDirectory=/var/www/milkkhata
ExecStart=/root/.dotnet/dotnet /var/www/milkkhata/MilkKhata.API.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=milkkhata
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

```bash
sudo systemctl enable milkkhata
sudo systemctl start milkkhata
sudo systemctl status milkkhata
```

### Option C: Nginx Reverse Proxy

```nginx
# /etc/nginx/sites-available/milkkhata
server {
    listen 80;
    server_name api.milkkhata.com;
    return 301 https://$host$request_uri;
}

server {
    listen 443 ssl;
    server_name api.milkkhata.com;

    ssl_certificate /etc/letsencrypt/live/api.milkkhata.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.milkkhata.com/privkey.pem;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
```

```bash
sudo ln -s /etc/nginx/sites-available/milkkhata /etc/nginx/sites-enabled/
sudo certbot --nginx -d api.milkkhata.com
sudo nginx -t && sudo systemctl reload nginx
```

---

## Environment Variables Reference

| Variable | Description | Example |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection | `Host=localhost;Database=milkkhata;...` |
| `Jwt__Key` | JWT signing secret (≥64 chars) | `abc123...xyz` |
| `Jwt__Issuer` | Token issuer | `MilkKhataAPI` |
| `Jwt__Audience` | Token audience | `MilkKhataApp` |
| `Jwt__ExpiresInMinutes` | Token TTL | `1440` |
| `App__EnableSwagger` | Show Swagger UI | `false` (prod) |
| `App__AllowedOrigins` | CORS origins | `https://yourapp.com` |
| `Sms__Msg91AuthKey` | MSG91 API key | (from MSG91 dashboard) |
| `Sms__Msg91TemplateId` | OTP template ID | (from MSG91 dashboard) |

---

## Database Maintenance

```bash
# Backup
pg_dump -U postgres milkkhata > backup_$(date +%Y%m%d).sql

# Restore
psql -U postgres milkkhata < backup_20240610.sql

# Add new migration
dotnet ef migrations add <Name>

# Rollback
dotnet ef database update <PreviousMigration>

# View migration history
dotnet ef migrations list
```

---

## Mobile App Build (Play Store / App Store)

```bash
cd MilkKhata

# Install EAS CLI
npm install -g eas-cli
eas login

# Configure (first time)
eas build:configure

# Update API URL for production
# Edit src/constants/env.ts → production.API_BASE_URL

# Build Android APK/AAB
eas build --platform android --profile production

# Build iOS IPA
eas build --platform ios --profile production

# Submit to stores
eas submit --platform android
eas submit --platform ios
```

---

## Security Checklist

- [ ] Change JWT secret key (minimum 64 characters)
- [ ] Change PostgreSQL password
- [ ] Set `App__EnableSwagger=false` in production
- [ ] Configure CORS to specific domain (not `*`)
- [ ] Enable HTTPS with valid SSL certificate
- [ ] Set up MSG91/Twilio for real SMS OTP delivery
- [ ] Configure database backups (daily)
- [ ] Set up monitoring (e.g. Sentry, Datadog)
- [ ] Enable firewall — only expose ports 80/443

---

## API Response Format

All endpoints return a consistent JSON envelope:

```json
{
  "success": true,
  "data": { ... },
  "message": "Optional message",
  "errors": null
}
```

Paginated responses:
```json
{
  "success": true,
  "data": {
    "items": [...],
    "total": 100,
    "page": 1,
    "pageSize": 20,
    "totalPages": 5
  }
}
```

---

## Support

- Swagger docs: `http://your-api-domain/swagger`
- Health check: `http://your-api-domain/health`
- Postman collection: `MilkKhata_API.postman_collection.json`

*MilkKhata v1.0 — Smart Dairy Management*
