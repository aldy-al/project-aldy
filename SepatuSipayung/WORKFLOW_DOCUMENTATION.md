# 📋 Dokumentasi: Workflow Pemisahan Landing Page & Dashboard

## 🎯 Ringkasan Perubahan

Aplikasi telah diperbarui untuk memisahkan tampilan awal (landing page publik) dari dashboard pelanggan yang memerlukan login. Workflow baru memberikan pengalaman pengguna yang lebih baik dan terstruktur.

---

## 📁 File-File Baru yang Dibuat

### 1. **`includes/navbar.php`** - Navbar Dinamis
File navbar yang dapat menampilkan menu berbeda berdasarkan status login pengguna:
- **Untuk Publik (tidak login)**: Beranda, Profil Toko, Koleksi Sepatu (dengan redirect ke login), Masuk, Daftar
- **Untuk Customer (sudah login)**: Dashboard, Beranda, Profil Toko, Koleksi Sepatu, Keranjang, Checkout, Kontak Kami, Profile Dropdown

### 2. **`dashboard.php`** - Dashboard Pelanggan
Halaman utama setelah pelanggan login, menampilkan:
- Welcome message dengan nama pelanggan
- Informasi profil singkat
- Aksi cepat (links ke koleksi, keranjang, checkout, profil)
- Rekomendasi produk yang mungkin disukai
- Informasi layanan (pengiriman, produk asli, customer service)

### 3. **`logout.php`** - Fungsi Logout
File untuk logout pelanggan yang akan:
- Menghapus session customer_logged_in
- Menghapus session customer_user
- Menghapus keranjang belanja
- Redirect ke halaman login

### 4. **`customer-profile.php`** - Edit Profil Pelanggan
Halaman untuk pelanggan mengedit profil mereka:
- Edit nama, email, telepon, alamat
- Lihat informasi akun (username, bergabung sejak)
- Tombol logout

---

## 🔄 File-File yang Dimodifikasi

### 1. **`index.php`** - Landing Page Publik
- ✅ Tidak memerlukan login lagi
- ✅ Menggunakan navbar dari `includes/navbar.php`
- ✅ Tetap menampilkan featured products dan info toko
- ✅ Bisa diakses oleh semua orang (publik dan login)

### 2. **`login.php`** - Login Pelanggan
- ✅ Redirect ke `dashboard.php` jika login berhasil (bukan ke index.php)
- ✅ Redirect ke `dashboard.php` jika sudah login

### 3. **`register.php`** - Register Pelanggan
- ✅ Redirect ke `dashboard.php` jika sudah login

### 4. **`koleksi.php`** - Koleksi Sepatu
- ✅ Menambahkan proteksi login (redirect ke login jika tidak login)
- ✅ Menggunakan navbar dari `includes/navbar.php`
- ✅ Struktur accessibility: `<main id="mainContent">`

### 5. **`keranjang.php`** - Keranjang Belanja
- ✅ Menambahkan proteksi login
- ✅ Menggunakan navbar dari `includes/navbar.php`
- ✅ Struktur accessibility

### 6. **`checkout.php`** - Halaman Checkout
- ✅ Menambahkan proteksi login
- ✅ Menggunakan navbar dari `includes/navbar.php`
- ✅ Struktur accessibility

### 7. **`detail-produk.php`** - Detail Produk
- ✅ Menambahkan proteksi login
- ✅ Menggunakan navbar dari `includes/navbar.php`
- ✅ Struktur accessibility

---

## 🔐 Alur Workflow Baru

### **Untuk User Baru/Publik:**
```
1. Kunjungi index.php (Landing Page)
   ↓
2. Lihat featured products dan info toko
   ↓
3. Klik "Koleksi Sepatu" → Redirect ke login.php
   ↓
4. Pilih: Login atau Daftar
   ├─ Klik "Daftar" → register.php
   │  ├─ Isi form registrasi
   │  ├─ Submit → Redirect ke login.php
   │  └─ Login dengan akun baru
   │
   └─ Klik "Masuk" → login.php
      ├─ Isi username & password
      ├─ Submit → Redirect ke dashboard.php
```

### **Untuk Customer yang Sudah Login:**
```
1. Login successful → Redirect ke dashboard.php
   ↓
2. Di Dashboard:
   ├─ Lihat welcome message & info profil
   ├─ Lihat rekomendasi produk
   ├─ Akses aksi cepat:
   │  ├─ Koleksi Sepatu
   │  ├─ Keranjang Belanja
   │  ├─ Checkout
   │  └─ Profil Saya
   └─ Edit Profil / Logout
```

---

## 🛡️ File-File yang Dilindungi Login

File-file berikut memerlukan login untuk diakses. Jika user tidak login, akan di-redirect ke `login.php`:

- ✅ `koleksi.php` - Koleksi Sepatu
- ✅ `keranjang.php` - Keranjang Belanja
- ✅ `checkout.php` - Checkout
- ✅ `detail-produk.php` - Detail Produk
- ✅ `dashboard.php` - Dashboard Pelanggan
- ✅ `customer-profile.php` - Edit Profil

---

## 📝 Fungsi Logout

Pelanggan dapat logout dengan:
1. Klik dropdown nama di navbar
2. Pilih "Logout"
3. Akan redirect ke `login.php` dan session akan dihapus

---

## 🎨 Menu Navbar yang Dinamis

### **Navbar untuk Publik:**
```
Beranda | Profil Toko | Koleksi Sepatu | Masuk | Daftar | Admin ▼
```

### **Navbar untuk Customer Login:**
```
Dashboard | Beranda | Profil Toko | Koleksi Sepatu | Keranjang | Checkout | Kontak | 👤 Nama ▼
```

---

## 📞 Fitur Tambahan di Dashboard

1. **Welcome Section**: Greeting personal dengan nama pelanggan
2. **Quick Actions**: Tombol cepat untuk akses menu utama
3. **Recommended Products**: Menampilkan 6 produk terbaru
4. **Service Info**: Informasi tentang pengiriman, keaslian produk, dan layanan

---

## 🚀 Cara Menggunakan

### Akses sebagai Publik:
- Buka `index.php` (landing page publik)
- Jelajahi featured products
- Klik "Koleksi Sepatu" untuk melihat semua produk (akan diminta login)

### Akses sebagai Customer:
1. Register di `register.php`
2. Login di `login.php` dengan akun Anda
3. Akan di-redirect ke `dashboard.php`
4. Gunakan menu navbar untuk navigasi

### Edit Profil:
1. Login terlebih dahulu
2. Klik nama Anda di navbar → "Profile Saya"
3. Edit data pribadi Anda
4. Klik "Simpan Perubahan"

---

## 💡 Tips

- **Publik bisa lihat**: Index page, Profile Toko, Kontak Kami
- **Customer bisa lihat**: Semua menu + dashboard + koleksi lengkap
- **Keranjang otomatis dihapus**: Saat logout
- **Session dienkripsi**: Menggunakan PHP session management

---

## 🔄 Troubleshooting

Jika mengalami masalah:

1. **Tidak bisa login?**
   - Pastikan username dan password benar
   - Cek database users table

2. **Tidak bisa akses koleksi setelah login?**
   - Pastikan session sudah di-set dengan benar
   - Clear browser cookies/cache

3. **Navbar tidak muncul?**
   - Pastikan `includes/navbar.php` berada di folder yang benar
   - Cek path dalam include statement

---

## 📊 Struktur Database

Tidak ada perubahan pada struktur database. Sistem menggunakan:
- Table `users` (untuk customer dan admin)
- Table `produk` (untuk produk)
- Table `kategori` (untuk kategori produk)
- Table `pesanan` (untuk order)

---

**✅ Workflow baru sudah siap digunakan!**

Selamat menikmati aplikasi e-commerce SepatuSipayung yang lebih terstruktur dan user-friendly! 🎉
