# SepatuSipayung

Aplikasi web e-commerce sepatu (PHP + MySQL) — Tugas UAS Project Visual dan Web Lanjutan.
Dibuat oleh Aldy Alfredo Sipayung.

## Fitur
- Katalog produk & detail produk
- Keranjang belanja & checkout
- Pembayaran dengan upload bukti transfer
- Login/registrasi customer & admin
- Dashboard admin: kelola produk, pesanan, testimoni
- Wishlist & testimoni pelanggan

## Instalasi Lokal
1. Clone repo ini, letakkan di folder `htdocs` (XAMPP) atau server PHP lokal Anda.
2. Buat database MySQL (import `sql/database.sql` jika tersedia, atau biarkan aplikasi membuat tabel otomatis saat pertama kali dijalankan).
3. Atur environment variable berikut (atau biarkan default untuk localhost):
   - `DB_HOST` (default: 127.0.0.1)
   - `DB_USER` (default: root)
   - `DB_PASS` (default: kosong)
   - `DB_NAME` (default: sepatusipayung)
4. Jalankan dengan PHP built-in server:
   ```bash
   php -S localhost:8000
   ```
5. Buka `http://localhost:8000` di browser.

## Akun Default
- Admin: `admin` / `admin123`
- Customer: `customer` / `customer123`

*(Segera ganti password default ini setelah deploy ke production.)*

## Struktur
- `admin/` — panel admin
- `assets/` — CSS, JS, gambar, audio
- `config/` — koneksi database & helper
- `includes/` — komponen shared (navbar, dll)
- `sql/` — skema database
- `uploads/` — file upload pengguna (diabaikan git)
