# WindowsApplication1 — Aplikasi Perpustakaan

Aplikasi desktop Windows Forms (VB.NET) untuk manajemen perpustakaan —
Tugas UAS Project Visual dan Web Lanjutan.
Dibuat oleh Aldy Alfredo Sipayung.

## Fitur
- Data Anggota
- Data Buku
- Data Pinjaman
- Data Pengembalian
- Laporan (export ke Excel via ClosedXML)
- Koneksi MySQL (`MySql.Data`)

## Requirement
- Visual Studio (2015/2017/2019 atau lebih baru) dengan workload .NET Desktop (VB.NET)
- .NET Framework 4.8
- MySQL Server (lihat `database_setup.sql` untuk skema)
- NuGet packages: `MySql.Data`, `ClosedXML`, `DocumentFormat.OpenXml`

## Menjalankan
1. Buka `WindowsApplication1.sln` di Visual Studio.
2. Restore NuGet packages jika diminta.
3. Import `WindowsApplication1/database_setup.sql` ke MySQL Server lokal Anda.
4. Sesuaikan connection string di `DatabaseModule.vb` bila perlu (default: `Server=127.0.0.1;Uid=root;Pwd=;Database=db_perpustakaan`).
5. Build & Run (F5).
