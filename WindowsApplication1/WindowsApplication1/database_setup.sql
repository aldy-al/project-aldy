-- =================================================================
-- Skrip SQL untuk Setup Database Perpustakaan (MySQL)
-- =================================================================
-- Nama Database: db_perpustakaan
-- Dibuat untuk: Aplikasi Perpustakaan VB.NET
-- =================================================================

-- Langkah 1: Buat database jika belum ada
CREATE DATABASE IF NOT EXISTS db_perpustakaan CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;

-- Langkah 2: Gunakan database yang baru dibuat
USE db_perpustakaan;

-- =================================================================
-- Membuat Tabel
-- =================================================================

-- Tabel: Admin (Untuk menyimpan data login)
CREATE TABLE Admin (
    ID VARCHAR(50) PRIMARY KEY,
    PASS VARCHAR(50) NOT NULL
);

-- Tabel: Buku (Untuk menyimpan data buku)
CREATE TABLE Buku (
    KD_BUKU VARCHAR(50) PRIMARY KEY,
    JUDUL_BUKU VARCHAR(255) NOT NULL,
    PENGARANG VARCHAR(255),
    TH_TERBIT VARCHAR(4),
    STOK INT,
    ISBN VARCHAR(50)
);

-- Tabel: Siswa (Untuk menyimpan data anggota/siswa)
CREATE TABLE Siswa (
    KD_ANGGOTA VARCHAR(50) PRIMARY KEY,
    NAMA_SISWA VARCHAR(255) NOT NULL,
    NIS VARCHAR(50),
    KELAS VARCHAR(20),
    ALAMAT TEXT,
    NO_HP VARCHAR(20),
    EMAIL VARCHAR(100)
);

-- Tabel: Peminjaman (Untuk mencatat transaksi peminjaman)
CREATE TABLE Peminjaman (
    NO_PINJAM VARCHAR(50) PRIMARY KEY,
    TGL_PINJAM DATE,
    KD_ANGGOTA VARCHAR(50),
    NAMA_SISWA VARCHAR(255),
    KD_JUDUL VARCHAR(50),
    JUDUL_BUKU VARCHAR(255),
    STATUS VARCHAR(50)
);

-- Tabel: Pengembalian (Untuk mencatat transaksi pengembalian)
CREATE TABLE Pengembalian (
    NO_KEMBALI VARCHAR(50) PRIMARY KEY,
    NO_PINJAM VARCHAR(50),
    TGL_PINJAM DATE,
    TGL_KEMBALI DATE,
    LAMA INT,
    LAMBAT INT,
    DENDA DECIMAL(10, 2)
);

-- =================================================================
-- Memasukkan Data Contoh
-- =================================================================

-- Data admin default (username: admin, password: admin)
INSERT INTO Admin (ID, PASS) VALUES ('admin', 'admin');

-- Data buku (judul, pengarang, dan ISBN buku asli yang terbit)
INSERT INTO Buku (KD_BUKU, JUDUL_BUKU, PENGARANG, TH_TERBIT, STOK, ISBN) VALUES
('BK003', 'Laskar Pelangi', 'Andrea Hirata', '2005', 10, '978-979-1227-02-9'),
('BK004', 'Bumi Manusia', 'Pramoedya Ananta Toer', '1980', 8, '978-979-9109-19-3'),
('BK005', 'Negeri 5 Menara', 'Ahmad Fuadi', '2009', 11, '978-979-22-4861-6'),
('BK006', 'Ayat-Ayat Cinta', 'Habiburrahman El Shirazy', '2004', 6, '979-3862-19-8'),
('BK007', 'Sang Pemimpi', 'Andrea Hirata', '2006', 8, '978-979-1227-09-8'),
('BK008', 'Ronggeng Dukuh Paruk', 'Ahmad Tohari', '1982', 5, '978-979-9109-01-8'),
('BK009', 'Harry Potter and the Philosopher''s Stone', 'J.K. Rowling', '1997', 7, '978-0-7475-3269-9'),
('BK010', 'Sapiens: A Brief History of Humankind', 'Yuval Noah Harari', '2011', 5, '978-0-06-231609-7'),
('BK011', 'Laut Bercerita', 'Leila S. Chudori', '2017', 10, '978-602-424-694-5'),
('BK012', 'Cantik Itu Luka', 'Eka Kurniawan', '2002', 4, '978-979-1227-15-0'),
('BK013', 'Perahu Kertas', 'Dee Lestari', '2009', 7, '978-979-1227-78-4'),
('BK014', '5 cm', 'Donny Dhirgantoro', '2005', 11, '979-22-1567-4'),
('BK015', 'Filosofi Kopi', 'Dee Lestari', '2006', 6, '979-3062-79-2'),
('BK016', 'Sejarah Indonesia Modern 1200-2008', 'M.C. Ricklefs', '2008', 4, '978-979-461-905-2'),
('BK017', 'Kimia untuk SMA/MA Kelas X', 'Michael Purba', '2006', 14, '978-979-781-435-4');

-- Data siswa (anggota perpustakaan)
INSERT INTO Siswa (KD_ANGGOTA, NAMA_SISWA, NIS, KELAS, ALAMAT, NO_HP, EMAIL) VALUES
('A001', 'Ahmad Rizki Pratama', '2201001', 'X-1', 'Jl. Merdeka No. 12, Palembang', '081234567801', 'ahmad.rizki@email.com'),
('A002', 'Siti Nurhaliza', '2201002', 'X-2', 'Jl. Sudirman No. 45, Palembang', '081234567802', 'siti.nurhaliza@email.com'),
('A003', 'Budi Santoso', '2201003', 'XI-1', 'Jl. Veteran No. 8, Palembang', '081234567803', 'budi.santoso@email.com'),
('A004', 'Dewi Lestari', '2201004', 'XI-2', 'Jl. Diponegoro No. 21, Palembang', '081234567804', 'dewi.lestari@email.com'),
('A005', 'Eko Prasetyo', '2201005', 'XII-1', 'Jl. Gatot Subroto No. 3, Palembang', '081234567805', 'eko.prasetyo@email.com'),
('A006', 'Fitri Handayani', '2201006', 'XII-2', 'Jl. Ahmad Yani No. 17, Palembang', '081234567806', 'fitri.handayani@email.com'),
('A007', 'Galih Nugroho', '2201007', 'X-3', 'Jl. Kapten A. Rivai No. 9, Palembang', '081234567807', 'galih.nugroho@email.com'),
('A008', 'Hana Permatasari', '2201008', 'XI-3', 'Jl. Demang Lebar Daun No. 5, Palembang', '081234567808', 'hana.permatasari@email.com'),
('A009', 'Indra Kusuma', '2201009', 'XII-3', 'Jl. R. Sukamto No. 14, Palembang', '081234567809', 'indra.kusuma@email.com'),
('A010', 'Joko Saputra', '2201010', 'X-1', 'Jl. Basuki Rahmat No. 6, Palembang', '081234567810', 'joko.saputra@email.com');

-- Data peminjaman (mengacu ke buku dan anggota asli di atas)
INSERT INTO Peminjaman (NO_PINJAM, TGL_PINJAM, KD_ANGGOTA, NAMA_SISWA, KD_JUDUL, JUDUL_BUKU, STATUS) VALUES
('P001', '2024-05-10', 'A001', 'Ahmad Rizki Pratama', 'BK003', 'Laskar Pelangi', 'Dikembalikan'),
('P002', '2024-05-11', 'A002', 'Siti Nurhaliza', 'BK004', 'Bumi Manusia', 'Dikembalikan'),
('P003', '2024-05-15', 'A003', 'Budi Santoso', 'BK005', 'Negeri 5 Menara', 'Dipinjam'),
('P004', '2024-05-16', 'A004', 'Dewi Lestari', 'BK006', 'Ayat-Ayat Cinta', 'Dikembalikan'),
('P005', '2024-05-20', 'A005', 'Eko Prasetyo', 'BK007', 'Sang Pemimpi', 'Dipinjam'),
('P006', '2024-05-22', 'A006', 'Fitri Handayani', 'BK009', 'Harry Potter and the Philosopher''s Stone', 'Dikembalikan'),
('P007', '2024-05-25', 'A007', 'Galih Nugroho', 'BK010', 'Sapiens: A Brief History of Humankind', 'Dipinjam'),
('P008', '2024-06-01', 'A008', 'Hana Permatasari', 'BK011', 'Laut Bercerita', 'Dikembalikan'),
('P009', '2024-06-03', 'A009', 'Indra Kusuma', 'BK013', 'Perahu Kertas', 'Dipinjam'),
('P010', '2024-06-05', 'A010', 'Joko Saputra', 'BK014', '5 cm', 'Dikembalikan'),
('P011', '2024-06-10', 'A001', 'Ahmad Rizki Pratama', 'BK016', 'Sejarah Indonesia Modern 1200-2008', 'Dipinjam'),
('P012', '2024-06-12', 'A002', 'Siti Nurhaliza', 'BK017', 'Kimia untuk SMA/MA Kelas X', 'Dipinjam');

-- Data pengembalian (untuk peminjaman yang berstatus 'Dikembalikan')
INSERT INTO Pengembalian (NO_KEMBALI, NO_PINJAM, TGL_PINJAM, TGL_KEMBALI, LAMA, LAMBAT, DENDA) VALUES
('K001', 'P001', '2024-05-10', '2024-05-17', 7, 0, 0.00),
('K002', 'P002', '2024-05-11', '2024-05-18', 7, 0, 0.00),
('K003', 'P004', '2024-05-16', '2024-05-25', 9, 2, 2000.00),
('K004', 'P006', '2024-05-22', '2024-05-29', 7, 0, 0.00),
('K005', 'P008', '2024-06-01', '2024-06-10', 9, 2, 2000.00),
('K006', 'P010', '2024-06-05', '2024-06-12', 7, 0, 0.00);

-- =================================================================
-- Selesai
-- =================================================================
