# Garment Production Planner

**Garment Production Planner** adalah alat bantu perencanaan produksi khusus untuk manajer dan planner guna mengelola order produksi secara efisien di pabrik garmen. Aplikasi ini dilengkapi dengan estimasi durasi bertenaga AI dan analisis risiko untuk membantu memastikan target waktu tercapai.

## Fitur Utama

- **CRUD Order Lengkap:** Membuat, membaca, memperbarui, dan menghapus order produksi.
- **Rekomendasi AI:** Estimasi otomatis durasi produksi dan penilaian risiko berdasarkan jenis produk, bahan, dan jumlah order.
- **Manual Override:** Saran AI bersifat rekomendasi; planner dapat menyesuaikan hasil secara manual sesuai kondisi operasional di lapangan.
- **Antarmuka Modern:** Dibangun dengan ASP.NET Core MVC dan Bootstrap untuk pengalaman pengguna yang bersih dan responsif.

## Tech Stack

- **Framework:** .NET 8 MVC
- **ORM:** Entity Framework Core
- **Database:** SQLite (Portabel)
- **UI:** Bootstrap 5 + Bootstrap Icons

## Panduan Penggunaan

### Prasyarat

- Sudah terinstal .NET 8 SDK.

### Cara Menjalankan Aplikasi

1. **Restore dependencies:**

   ```bash
   dotnet restore
   ```

2. **Inisialisasi Database (Migrations):**

   ```bash
   dotnet ef database update
   ```

3. **Jalankan aplikasi:**
   ```bash
   dotnet run
   ```
   Buka `http://localhost:<port>` di browser Anda.

## Konfigurasi AI

Fitur AI saat ini menggunakan mode **`RULE`** (Heuristik Berbasis Aturan). Arsitektur ini dirancang agar mudah diperluas ke mode **`LLM`** (seperti OpenAI/Gemini) di masa depan melalui _service layer_.

Konfigurasi pada `appsettings.json`:

```json
"AiSettings": {
  "EnableAi": true,
  "CapacityPerDay": 200,
  "Mode": "RULE"
}
```

- `EnableAi`: Toggle global untuk mengaktifkan/mematikan fitur AI.
- `CapacityPerDay`: Kapasitas referensi untuk perhitungan estimasi (default 200 potong/hari).

## Struktur Proyek

```text
GarmentProductionPlanner/
├── Controllers/      # Logika CRUD & Pemicu AI
├── Data/             # EF Core DB Context (SQLite)
├── Models/           # Entity ProductionOrder & Metadata
├── Services/         # IAiProductionEstimator & Logika Heuristik
├── Views/            # Razor UI (Bootstrap 5)
└── README.md         # Dokumentasi Proyek
```
