# 🔄 NexSync

> **Sinkronisasi file pribadi yang benar — bukan yang cepat.**
> 
> Sinkronisasi dua arah real-time antara **Desktop (Windows)**, **Web**, dan **Mobile (Android)** dengan backend ASP.NET Core yang robust dan database PostgreSQL yang aman.

<div align="center">

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![React 19](https://img.shields.io/badge/React-19-61DAFB?logo=react)](https://react.dev)
[![PostgreSQL 17](https://img.shields.io/badge/PostgreSQL-17-336791?logo=postgresql)](https://www.postgresql.org)
[![MAUI Android](https://img.shields.io/badge/.NET%20MAUI-Android-00B4EF?logo=android)](https://learn.microsoft.com/dotnet/maui/)
[![Windows WPF](https://img.shields.io/badge/Windows-WPF-0078D4?logo=windows)](https://learn.microsoft.com/dotnet/desktop/wpf/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

**[🚀 Mulai Cepat](#-mulai-cepat)** • **[📖 Dokumentasi](#-dokumen)** • **[🏗️ Arsitektur](#-arsitektur)** • **[🛠️ Setup Dev](#konfigurasi--environment)** • **[🧪 Testing](#-verifikasi--testing)**

</div>

---

## ✨ Fitur Utama

<table>
<tr>
<td>

### 🔄 **Sync Multi-Device**
- Sinkronisasi real-time antar 3 platform
- Sequence kanonis per-user
- Operasi idempotent (aman di-retry)
- Manifest konsisten dengan snapshot cursor

</td>
<td>

### 💻 **Desktop (Windows)**
- Aplikasi tray WPF modern
- File watcher dengan debounce
- Local SQLite database
- Anti-loop suppression
- Conflict handling otomatis

</td>
</tr>
<tr>
<td>

### 🌐 **Web Client**
- React 19 dengan Vite
- Responsive UI
- Real-time status
- File manager intuitif
- Dark/Light theme

</td>
<td>

### 📱 **Mobile (Android)**
- .NET MAUI Android
- Autentikasi JWT
- Download & open files
- Upload files
- Sort, search, filter per-device

</td>
</tr>
</table>

---

## 🏗️ Arsitektur

```
┌──────────────────────────────────────────────────────────────┐
│                      Client Layer                             │
├──────────────┬──────────────────────┬────────────────────────┤
│ 🖥️ Desktop   │ 🌐 Web              │ 📱 Android            │
│ WPF Tray     │ React + Vite         │ .NET MAUI             │
└──────────────┴──────────────────────┴────────────────────────┘
                            ↓
┌──────────────────────────────────────────────────────────────┐
│          🔐 ASP.NET Core API (.NET 10)                       │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │ • JWT Authentication (Bearer tokens)                    │ │
│  │ • Device Registration & Management                      │ │
│  │ • Sync Protocol (Pull/Push/Manifest)                    │ │
│  │ • Conflict Resolution Engine                            │ │
│  │ • CORS + Security Headers                               │ │
│  └─────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────┘
                            ↓
┌──────────────────────────────────────────────────────────────┐
│          📦 Data Layer                                        │
├─────────────────────┬──────────────────────────────────────┤
│ 🗄️ PostgreSQL 17   │ 💾 Storage (/storage)               │
│ • Users            │ • File blobs                        │
│ • Devices          │ • Max 100 MB default                │
│ • ChangeLog        │                                     │
│ • ProcessedOps     │                                     │
│ • Files metadata   │                                     │
└─────────────────────┴──────────────────────────────────────┘
```

### Komponen Utama

| Komponen | Teknologi | Peran |
|----------|-----------|-------|
| **Backend** | ASP.NET Core 10, EF Core, Npgsql | API server & sync engine |
| **Database** | PostgreSQL 17 | Canonical source of truth |
| **Desktop** | WPF, SQLite, FileSystemWatcher | Local file sync & UI |
| **Web** | React 19, Vite, TypeScript | Browser-based access |
| **Mobile** | .NET MAUI net10.0-android | Mobile file management |
| **Infra** | Docker Compose | Local dev environment |

---

## 🛠️ Tech Stack

```
Backend (C#/.NET 10)          Database             Frontend (TypeScript/Web)
├─ ASP.NET Core 10            ├─ PostgreSQL 17     ├─ React 19
├─ Entity Framework Core       ├─ Npgsql driver     ├─ Vite 8
├─ JWT Bearer Auth             ├─ EF Core 10        ├─ React Router 7
└─ CORS Middleware             └─ Migrations        ├─ Axios HTTP client
                                                    └─ TailwindCSS

Desktop (C#/Windows)          Mobile (C#/Android)
├─ WPF Framework              ├─ .NET MAUI
├─ SQLite database            ├─ MVVM Architecture
├─ FileSystemWatcher          ├─ async/await
└─ Mutex (single instance)     └─ LocalPreferences
```

---

## 📋 Struktur Project

```
NexSync/
├── 📂 backend/
│   ├── 📂 src/
│   │   ├── 🔧 NexSync.API/
│   │   │   ├── Controllers/      # HTTP endpoints
│   │   │   ├── Extensions/       # DI setup
│   │   │   ├── Middleware/       # Auth, CORS, logging
│   │   │   ├── Security/         # JWT, DPAPI
│   │   │   └── appsettings.json  # Configuration
│   │   ├── 🎯 NexSync.Application/
│   │   │   └── Handlers/         # Business logic
│   │   ├── 📦 NexSync.Domain/
│   │   │   ├── Entities/         # Models
│   │   │   ├── Exceptions/       # Custom exceptions
│   │   │   └── Sync/             # Sync domain logic
│   │   └── 🗄️ NexSync.Infrastructure/
│   │       ├── Database/         # DbContext, migrations
│   │       └── EF configurations
│   ├── 🧪 tests/NexSync.Tests/   # 124 unit tests
│   └── NexSync.slnx
│
├── 🌐 web/
│   ├── 📂 src/
│   │   ├── 🔗 api/              # Axios client
│   │   ├── 🧩 components/       # React components
│   │   ├── 🎨 contexts/         # Auth context
│   │   ├── 📄 pages/            # Route pages
│   │   ├── App.tsx
│   │   └── main.tsx
│   ├── 📋 package.json
│   ├── ⚙️ vite.config.ts
│   └── 🧪 dist/                 # Build output
│
├── 🖥️ desktop/
│   ├── 🎨 NexSync.Desktop/
│   │   ├── 🔐 Auth/             # DPAPI & token storage
│   │   ├── 💾 Data/             # SQLite models
│   │   ├── 🔄 Sync/             # Watcher & coordinator
│   │   ├── 📱 Views/            # WPF windows
│   │   ├── MainWindow.xaml
│   │   ├── TrayIcon.cs
│   │   └── SingleInstance.cs
│   └── 🧪 NexSync.Desktop.Tests/ # 164 unit tests
│
├── 📱 android/
│   ├── 📂 Pages/               # MAUI pages
│   ├── 📂 ViewModels/
│   ├── 📂 Services/
│   ├── 📂 Models/
│   └── NexSync.Android.csproj
│
├── 🐳 docker/
│   └── docker-compose.yml       # PostgreSQL 17 dev setup
│
├── 📚 docs/
│   ├── 📖 dev-run.md           # Development guide
│   ├── 📋 PHASE2-BASELINE.md   # Phase 2 release notes
│   ├── ✅ PHASE2-ACCEPTANCE.md  # E2E test results
│   ├── 🔒 SECURITY-*.md         # Security audit & fixes
│   └── 📂 superpowers/          # Design specs (locked)
│
├── 💾 storage/                  # (gitignored) file blobs
├── 🔐 .env.example             # Environment template
├── 📄 README.md                # This file
└── 📜 LICENSE                  # MIT License
```

---

## 🚀 Mulai Cepat

### ✅ Prasyarat

Periksa versi yang terinstal:

```powershell
# .NET SDK 10
dotnet --version

# Node.js 18+
node -v && npm -v

# Docker Desktop (wajib untuk backend tests)
docker info
```

| Requirement | Versi | Pemeriksaan |
|------------|-------|-----------|
| .NET SDK | 10.x | `dotnet --version` |
| Node.js + npm | 18+ | `node -v && npm -v` |
| Docker Desktop | Latest | `docker info` |
| Windows OS | 10/11 | For WPF desktop |

> **⚠️ Docker harus aktif!** Backend tests menggunakan Testcontainers untuk PostgreSQL.

### 🔧 Setup Awal (5 menit)

#### 1️⃣ Clone Repository

```bash
git clone https://github.com/yourusername/NexSync.git
cd NexSync
```

#### 2️⃣ Jalankan Database (PostgreSQL)

```powershell
# Start Docker container
docker compose -f docker/docker-compose.yml up -d

# Verify PostgreSQL is running
docker ps | findstr postgres
```

Kredensial default:
- **Host:** `localhost:5432`
- **Database:** `nexsync`
- **User:** `nexsync`
- **Password:** `nexsync_dev`

#### 3️⃣ Migrasi Database

```powershell
cd backend

# Apply EF Core migrations
dotnet ef database update `
  --project src/NexSync.Infrastructure `
  --startup-project src/NexSync.API

cd ..
```

#### 4️⃣ Jalankan Backend API

```powershell
# Terminal 1: Backend (port 5189)
dotnet run --project backend/src/NexSync.API

# Output: 
# info: Microsoft.AspNetCore.Hosting.Hosting[14]
#       Now listening on: http://localhost:5189
```

#### 5️⃣ Jalankan Web Client

```powershell
# Terminal 2: Web (port 5173)
# ⚠️ WAJIB dijalankan dari root folder NexSync/

npm run install:web
npm run dev:web

# Output:
# VITE v8.x.x  ready in 345 ms
# 
# ➜  Local:   http://localhost:5173/
```

#### 6️⃣ Jalankan Desktop Client (Windows)

```powershell
# Terminal 3: Desktop
dotnet run --project desktop/NexSync.Desktop

# Aplikasi muncul di system tray →  Login → Pilih sync folder
```

#### 7️⃣ (Opsional) Jalankan Mobile

```powershell
# Android emulator atau device terhubung
dotnet build android/NexSync.Android.csproj -t:Run -f net10.0-android

# Atau buka di Visual Studio: android/NexSync.Android.csproj → Run
```

### 🌐 Akses Aplikasi

| Platform | URL | Login | Status |
|----------|-----|-------|--------|
| **Web** | http://localhost:5173 | Email + Password | 🟢 Ready |
| **API** | http://localhost:5189 | — | 🟢 Ready |
| **Desktop** | System Tray | Email + Password | 🟢 Ready |
| **Mobile** | APK | Email + Password | 🟢 Ready |

> **💡 Testing login:** 
> ```
> Email: test@example.com
> Password: Test@123456
> ```

---

## ⚙️ Konfigurasi & Environment

### Backend Configuration

📄 `backend/src/NexSync.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=nexsync;Username=nexsync;Password=nexsync_dev"
  },
  "Storage": {
    "RootPath": "./storage",
    "MaxSizeMB": 100
  },
  "Jwt": {
    "Secret": "your-dev-secret-key-here-min-32-chars",
    "ExpirationMinutes": 1440
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"]
  }
}
```

| Setting | Default | Deskripsi |
|---------|---------|-----------|
| `ConnectionStrings` | PostgreSQL localhost | Database connection |
| `Storage:RootPath` | `./storage` | Folder file blobs |
| `Storage:MaxSizeMB` | `100` | Max storage size |
| `Jwt:Secret` | ⚠️ Change in prod | Signing key for tokens |
| `Jwt:ExpirationMinutes` | `1440` | Token validity (24h) |
| `Cors:AllowedOrigins` | `http://localhost:5173` | Allowed origins |

### Environment Variables

```powershell
# Backend (optional — override appsettings.json)
$env:NEXSYNC_API_URL = "http://localhost:5189"
$env:ConnectionStrings__DefaultConnection = "Host=pg;..."

# Web (.env file)
# Create: web/.env
VITE_API_URL=http://localhost:5189

# Desktop
$env:NEXSYNC_API_URL = "http://localhost:5189"
```

### Production Setup

> ⚠️ **Jangan gunakan secret dev di production!**

```json
{
  "Jwt": {
    "Secret": "GENERATE_WITH_crypto_SecureString_32_chars_minimum",
    "ExpirationMinutes": 480
  },
  "Cors": {
    "AllowedOrigins": ["https://yourdomain.com"]
  }
}
```

---

## 🔄 Cara Kerja Sync

### Protocol Flow Diagram

```
┌────────────────────────────────────────────────────────────┐
│                    1. PUSH (Client → Server)               │
├────────────────────────────────────────────────────────────┤
│ Client              Action                Server            │
│   │                                        │               │
│   ├─ Create file ──────────────────────→ Record in DB       │
│   │  (X-Device-Id,                        (atomic tx)       │
│   │   X-Operation-Id)                                       │
│   │                                                         │
│   │  Idempotency check:                                    │
│   │  ├─ Check ProcessedOperations                          │
│   │  └─ If exists → return 400 (reuse)                    │
│   │                                                         │
│   │  Mutation recording:                                   │
│   │  ├─ Append ChangeLog entry                             │
│   │  └─ Store in ProcessedOperations                       │
│   │  (single transaction)                                  │
└────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────┐
│                 2. PULL (Server → Client)                  │
├────────────────────────────────────────────────────────────┤
│ Client              Action                Server            │
│   │                                        │               │
│   ├─ Query: since=X, until=Y ────────→ Read ChangeLog       │
│   │  limit=100                            (range query)     │
│   │                                                         │
│   │                                        Return entries    │
│   │  Apply changes ←─────────────────      (ordered by      │
│   │  to local state                        sequence)        │
│   │                                                         │
│   │  Store cursor ◄─────────────────────── snapshotCursor   │
│   │  for next pull                         (consistency)    │
└────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────┐
│          3. MANIFEST (Consistency Check)                   │
├────────────────────────────────────────────────────────────┤
│ Client              Action                Server            │
│   │                                        │               │
│   ├─ Query manifest ─────────────────→ Create snapshot       │
│   │  (snapshotCursor)                      at cursor        │
│   │                                        Return file       │
│   │  Reconcile ←────────────────────       listing +        │
│   │  local ↔ server                        checksums        │
│   │                                                         │
│   │  Handle conflicts:                                     │
│   │  ├─ Local-only: upload                                 │
│   │  ├─ Remote-only: download                              │
│   │  └─ Both modified: newer wins                          │
└────────────────────────────────────────────────────────────┘
```

### Sequence Kanonis

Setiap perubahan file menghasilkan:

```
User Alice (Device Web)        User Alice (Device Desktop)
       │                                    │
       └─── Create file ──────────────────→ Sequence: 1001
            Rename file ──────────────────→ Sequence: 1002
            Delete file ──────────────────→ Sequence: 1003
                                           │
                                 Desktop pulls since=1000
                                 Receives: 1001, 1002, 1003
                                 (urutan terjamin)
```

### Idempotency Guarantee

```csharp
// Server menerima push dengan X-Operation-Id
POST /api/files/create
Headers:
  X-Device-Id: web-uuid
  X-Operation-Id: op-12345

// Transaksi database:
1. Check ProcessedOperations[op-12345]
   ├─ NOT exist → proceed
   └─ EXIST → return 400 (safe to retry)

2. Record mutation:
   ├─ Append ChangeLog entry
   ├─ Create ProcessedOperations record
   └─ Commit (atomic)

// Result: Identical push → Identical response
```

---

## 🧪 Verifikasi & Testing

### Test Coverage

```
┌─────────────────────────────────────────────┐
│          Test Results (v2.0-phase2)         │
├─────────────────────────────────────────────┤
│ Desktop Tests:  ✅ 164/164 PASS             │
│ Backend Tests:  ✅ 124/124 PASS             │
│ Build Status:   ✅ 0 errors                 │
│ Web Build:      ✅ 85 modules               │
└─────────────────────────────────────────────┘
```

### Jalankan Test Suite

```powershell
# 🖥️ Desktop Tests (164 tests)
dotnet test `
  desktop/NexSync.Desktop.Tests/NexSync.Desktop.Tests.csproj `
  --nologo -v q

# 🔧 Backend Tests (124 tests) — requires Docker
dotnet build backend/NexSync.slnx --nologo -v q
dotnet test `
  backend/tests/NexSync.Tests/NexSync.Tests.csproj `
  --nologo -v q

# 🌐 Web Build & Lint
npm run build:web              # Build React
npm run lint:web               # ESLint + TypeScript check
```

### Individual Test Scenarios

```powershell
# Backend sync tests
dotnet test backend/tests/NexSync.Tests \
  -k "SyncPull" --logger="console;verbosity=detailed"

# Desktop watcher tests
dotnet test desktop/NexSync.Desktop.Tests \
  -k "FolderWatcher" --logger="console;verbosity=detailed"

# Conflict resolution tests
dotnet test backend/tests/NexSync.Tests \
  -k "Conflict" --logger="console;verbosity=detailed"
```

### Code Coverage

```powershell
# Generate coverage report (requires ReportGenerator)
dotnet test /p:CollectCoverage=true \
  /p:CoverageFormat=cobertura \
  backend/tests/NexSync.Tests

# View: coverage/index.html
```

---

## 📡 API Reference

### Authentication

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "name": "John Doe"
}

Response: 201 Created
{
  "id": "usr-uuid",
  "email": "user@example.com",
  "name": "John Doe",
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!"
}

Response: 200 OK
{
  "id": "usr-uuid",
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresIn": 1440
}
```

### Device Management

```http
POST /api/devices
Authorization: Bearer {token}
X-Device-Id: device-uuid

{
  "name": "My Desktop",
  "type": "Windows"
}

Response: 201 Created
{
  "id": "dev-uuid",
  "name": "My Desktop",
  "type": "Windows",
  "registeredAt": "2026-12-07T10:30:00Z"
}
```

### Sync Operations

```http
GET /api/sync/pull?since=100&until=200&limit=50
Authorization: Bearer {token}
X-Device-Id: device-uuid

Response: 200 OK
{
  "entries": [
    {
      "sequence": 101,
      "deviceId": "other-device",
      "operation": "Create",
      "path": "/docs/report.pdf",
      "timestamp": "2026-12-07T10:25:00Z"
    }
  ],
  "hasMore": true,
  "nextCursor": 151
}
```

```http
GET /api/sync/manifest?snapshotCursor=200
Authorization: Bearer {token}

Response: 200 OK
{
  "files": [
    {
      "path": "/docs/",
      "type": "Folder",
      "hash": "abc123..."
    },
    {
      "path": "/docs/report.pdf",
      "type": "File",
      "size": 2048576,
      "hash": "def456...",
      "modified": "2026-12-07T10:25:00Z"
    }
  ],
  "cursor": 200
}
```

### File Operations

```http
POST /api/files/create
Authorization: Bearer {token}
X-Device-Id: device-uuid
X-Operation-Id: op-unique-id

{
  "path": "/documents/contract.pdf",
  "content": "base64-encoded-file-content"
}

Response: 201 Created
{
  "id": "file-uuid",
  "path": "/documents/contract.pdf",
  "size": 2048576,
  "hash": "sha256-hash",
  "created": "2026-12-07T10:30:00Z"
}
```

**Complete API documentation:** 📖 [`docs/api.md`](docs/api.md) (atau buka Swagger di `http://localhost:5189/swagger`)

---

## 🔐 Security

### Authentication & Authorization

- ✅ JWT Bearer tokens (HS256)
- ✅ Automatic token expiration (default: 24 hours)
- ✅ Device-scoped authorization
- ✅ Operation idempotency keys

### Desktop Security

- ✅ DPAPI encryption for local credentials
- ✅ Token stored in encrypted local storage
- ✅ Single-instance mutex (prevent multiple instances)
- ✅ No hardcoded credentials

### API Security

- ✅ CORS validation (whitelist origins)
- ✅ Rate limiting ready (can be enabled)
- ✅ SQL injection prevention (parameterized queries via EF Core)
- ✅ HTTPS ready (configure in production)

### Data Protection

- ✅ File checksums (SHA-256) for integrity
- ✅ Atomic transactions for consistency
- ✅ Soft delete (audit trail preserved)
- ✅ Encrypted credentials at rest (DPAPI)

**Security audit:** 🔒 [`docs/SECURITY-AUDIT-2025.md`](docs/SECURITY-AUDIT-2025.md)

---

## 📚 Dokumentasi

| Dokumen | Konten | Akses |
|---------|--------|-------|
| **[dev-run.md](docs/dev-run.md)** | Setup dev, troubleshooting, gates | 📖 Development |
| **[PHASE2-BASELINE.md](docs/PHASE2-BASELINE.md)** | Release notes, test results, roadmap | 📋 Release |
| **[PHASE2-ACCEPTANCE.md](docs/PHASE2-ACCEPTANCE.md)** | E2E test scenarios & evidence | ✅ QA |
| **[SECURITY-AUDIT-2025.md](docs/SECURITY-AUDIT-2025.md)** | Security findings & fixes | 🔒 Security |
| **[ANDROID.md](docs/ANDROID.md)** | Mobile build & deployment | 📱 Mobile |
| **[deploy.md](docs/deploy.md)** | Production deployment guide | 🚀 DevOps |

---

## 🛣️ Roadmap

### ✅ Completed (v2.0-phase2)

- [x] **Phase 1** — Auth, file CRUD, device registry (`v1.0-phase1`)
- [x] **Phase 2** — Sync engine, desktop client, Android (`v2.0-phase2`)
  - [x] Server sync protocol (sequence, ChangeLog, idempotency)
  - [x] Web client registration
  - [x] Desktop WPF app with watcher
  - [x] Mobile MAUI Android app
  - [x] E2E acceptance testing (9/9 scenarios PASS)
  - [x] Comprehensive documentation

### 🔄 In Progress / Planned

- [ ] **Phase 3** — Hardening & Observability
  - [ ] Dependency remediation (transitif advisories)
  - [ ] Enhanced storage validation
  - [ ] Logging & tracing (OpenTelemetry)
  - [ ] Health checks & monitoring
  - [ ] Performance optimization

- [ ] **Phase 4** — Advanced Features
  - [ ] Encrypted folders
  - [ ] Selective sync (choose folders)
  - [ ] Versioning & rollback
  - [ ] Sharing with other users
  - [ ] Bandwidth throttling

---

## 🤝 Berkontribusi

Kami menyambut kontribusi! Ikuti panduan berikut:

### Proses Kontribusi

1. **Fork repository** dan buat branch dari `main`
   ```bash
   git checkout -b feature/my-feature
   ```

2. **Ikuti gates verifikasi** (semua harus hijau)
   ```powershell
   dotnet test desktop/...
   dotnet test backend/...
   npm run build:web
   ```

3. **Commit dengan pesan yang jelas**
   ```bash
   git commit -m "feature: add awesome feature"
   git commit -m "fix: resolve sync race condition"
   git commit -m "docs: update README with examples"
   ```

4. **Push ke fork** dan buat Pull Request
   ```bash
   git push origin feature/my-feature
   ```

### Commit Message Format

```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types:** `feat`, `fix`, `docs`, `style`, `refactor`, `test`, `chore`

**Scopes:** `api`, `web`, `desktop`, `android`, `db`, `auth`, `sync`, `docs`

**Examples:**
```
feat(sync): implement manifest snapshot cursor
fix(desktop): prevent double watcher event processing
docs(readme): add architecture diagram
test(backend): add conflict resolution tests
```

### Pull Request Checklist

- [ ] Tests pass locally (`dotnet test`, `npm run build:web`)
- [ ] No new warnings introduced
- [ ] Documentation updated
- [ ] Commit messages follow format
- [ ] Code follows project style

---

## ❓ FAQ & Troubleshooting

### ❓ **Q: Docker tidak bisa connect ke database?**
**A:** Pastikan Docker Desktop running:
```powershell
docker ps    # Harus ada output
```
Atau restart Docker Desktop dan re-run compose:
```powershell
docker compose -f docker/docker-compose.yml up -d
```

### ❓ **Q: "ENOENT: web/package.json" saat npm install?**
**A:** Pastikan jalankan dari root folder `NexSync/`:
```powershell
cd C:\path\ke\NexSync  # Navigate to repo root first
npm run install:web
```

### ❓ **Q: Desktop app tidak muncul?**
**A:** Cek system tray area (kanan bawah taskbar). Aplikasi mungkin minimized. Jika tidak ada, cek logs:
```powershell
# Check event log
Get-EventLog -LogName "Application" -Source "NexSync" -Newest 10
```

### ❓ **Q: Bagaimana cara debug sync issues?**
**A:** Enable verbose logging:
```json
// appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "NexSync": "Debug",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

### ❓ **Q: Bagaimana update APK di mobile?**
**A:** Download latest signed APK dari:
```
android/bin/Release/net10.0-android/publish/com.nexsync.android-Signed.apk
```
Transfer ke device dan install (`adb install -r filename.apk`)

### ❓ **Q: "CORS error" dari web?**
**A:** Update `appsettings.json`:
```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"]
  }
}
```

---

## 📞 Support

- 🐛 **Bug reports:** [GitHub Issues](https://github.com/yourusername/NexSync/issues)
- 💬 **Discussions:** [GitHub Discussions](https://github.com/yourusername/NexSync/discussions)
- 📧 **Email:** support@nexsync.dev
- 📖 **Wiki:** [Project Wiki](https://github.com/yourusername/NexSync/wiki)

---

## 📜 License

MIT License — lihat [LICENSE](LICENSE) untuk detail lengkap.

```
Copyright (c) 2024-2026 NexSync Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit to whom the Software is furnished to do so...
```

---

## 🎉 Credits

Dibuat dengan fokus pada **kebenaran sinkronisasi**, bukan kecepatan.

**Tech Stack & Community:**
- [.NET Foundation](https://dotnetfoundation.org/)
- [React Team](https://react.dev)
- [PostgreSQL Global Development Group](https://www.postgresql.org/)
- [MAUI Community](https://learn.microsoft.com/dotnet/maui/)

**Contributors:**
- [@yourusername](https://github.com/yourusername) — Lead
- [See all contributors →](https://github.com/yourusername/NexSync/graphs/contributors)

---

<div align="center">

### 🌟 Star this repository jika NexSync membantu Anda!

**[⬆ Back to Top](#-nexsync)**

</div>
