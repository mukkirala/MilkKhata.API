#!/bin/bash
# ============================================================
# MilkKhata API - Development Setup Script
# ============================================================
set -e

GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
BLUE='\033[0;34m'
NC='\033[0m'

print_step() { echo -e "\n${BLUE}▶ $1${NC}"; }
print_ok()   { echo -e "${GREEN}✓ $1${NC}"; }
print_warn() { echo -e "${YELLOW}⚠ $1${NC}"; }
print_err()  { echo -e "${RED}✗ $1${NC}"; }

echo -e "${GREEN}"
echo "╔════════════════════════════════════════╗"
echo "║      🥛 MilkKhata API Setup             ║"
echo "╚════════════════════════════════════════╝"
echo -e "${NC}"

# ── Check Prerequisites ────────────────────────────────────────────────────────
print_step "Checking prerequisites..."

if ! command -v dotnet &>/dev/null; then
    print_err ".NET 8 SDK not found. Install from: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
fi
DOTNET_VERSION=$(dotnet --version)
print_ok ".NET SDK found: $DOTNET_VERSION"

if ! command -v psql &>/dev/null; then
    print_warn "psql not found. Make sure PostgreSQL is running."
else
    print_ok "PostgreSQL client found"
fi

# ── Configuration ──────────────────────────────────────────────────────────────
print_step "Setting up configuration..."

DB_HOST="${DB_HOST:-localhost}"
DB_PORT="${DB_PORT:-5432}"
DB_NAME="${DB_NAME:-milkkhata_dev}"
DB_USER="${DB_USER:-postgres}"
DB_PASS="${DB_PASS:-postgres}"

# Generate a secure JWT key
JWT_KEY=$(openssl rand -base64 64 2>/dev/null || cat /dev/urandom | tr -dc 'a-zA-Z0-9' | head -c 64)

# Write appsettings.Development.json
cat > appsettings.Development.json << EOF
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=${DB_HOST};Port=${DB_PORT};Database=${DB_NAME};Username=${DB_USER};Password=${DB_PASS};Include Error Detail=true"
  },
  "Jwt": {
    "Key": "${JWT_KEY}",
    "Issuer": "MilkKhataAPI",
    "Audience": "MilkKhataApp",
    "ExpiresInMinutes": 1440
  },
  "App": {
    "EnableSwagger": true,
    "EnableDetailedErrors": true,
    "AllowedOrigins": "*"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft": "Information",
        "Microsoft.EntityFrameworkCore.Database.Command": "Information"
      }
    }
  }
}
EOF
print_ok "appsettings.Development.json created"

# ── Restore Packages ───────────────────────────────────────────────────────────
print_step "Restoring NuGet packages..."
dotnet restore
print_ok "Packages restored"

# ── Install EF Core Tools ──────────────────────────────────────────────────────
print_step "Installing EF Core tools..."
dotnet tool install --global dotnet-ef 2>/dev/null || dotnet tool update --global dotnet-ef
print_ok "EF Core tools ready"

# ── Create Database ────────────────────────────────────────────────────────────
print_step "Creating database..."
PGPASSWORD=$DB_PASS psql -h $DB_HOST -p $DB_PORT -U $DB_USER -c "CREATE DATABASE ${DB_NAME};" 2>/dev/null \
    && print_ok "Database '${DB_NAME}' created" \
    || print_warn "Database may already exist — skipping"

# ── Run Migrations ─────────────────────────────────────────────────────────────
print_step "Running database migrations..."
dotnet ef database update
print_ok "Migrations applied"

# ── Build ──────────────────────────────────────────────────────────────────────
print_step "Building project..."
dotnet build -c Debug --no-restore
print_ok "Build successful"

# ── Done ───────────────────────────────────────────────────────────────────────
echo ""
echo -e "${GREEN}╔════════════════════════════════════════════╗${NC}"
echo -e "${GREEN}║  ✅ MilkKhata API Setup Complete!           ║${NC}"
echo -e "${GREEN}╚════════════════════════════════════════════╝${NC}"
echo ""
echo -e "Run the API:          ${YELLOW}dotnet run${NC}"
echo -e "API URL:              ${YELLOW}http://localhost:5000${NC}"
echo -e "Swagger UI:           ${YELLOW}http://localhost:5000${NC} (root)"
echo -e "Health Check:         ${YELLOW}http://localhost:5000/health${NC}"
echo ""
echo -e "Demo login:"
echo -e "  Mobile:   ${YELLOW}9999999999${NC}"
echo -e "  Password: ${YELLOW}demo1234${NC}"
echo ""
echo -e "Import Postman collection: ${YELLOW}MilkKhata_API.postman_collection.json${NC}"
echo ""
