
CREATE TABLE users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    role ENUM('admin','customer') NOT NULL DEFAULT 'customer',
    nama VARCHAR(100) NOT NULL,
    email VARCHAR(100) NULL,
    telepon VARCHAR(30) NULL,
    alamat TEXT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE kategori (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    deskripsi TEXT NULL
);

CREATE TABLE produk (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kategori_id INT NOT NULL,
    nama VARCHAR(150) NOT NULL,
    deskripsi TEXT NOT NULL,
    harga INT NOT NULL,
    stok INT NOT NULL,
    bahan VARCHAR(100) NOT NULL,
    warna VARCHAR(100) NOT NULL,
    gambar VARCHAR(255) NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (kategori_id) REFERENCES kategori(id) ON DELETE CASCADE
);

CREATE TABLE keranjang (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NULL,
    produk_id INT NOT NULL,
    quantity INT NOT NULL DEFAULT 1,
    added_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL,
    FOREIGN KEY (produk_id) REFERENCES produk(id) ON DELETE CASCADE
);

CREATE TABLE pesanan (
    id INT AUTO_INCREMENT PRIMARY KEY,
    customer_name VARCHAR(150) NOT NULL,
    customer_email VARCHAR(150) NOT NULL,
    customer_phone VARCHAR(50) NOT NULL,
    customer_address TEXT NOT NULL,
    total INT NOT NULL,
    status VARCHAR(50) NOT NULL DEFAULT 'Diproses',
    tanggal DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE testimoni (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    ulasan TEXT NOT NULL,
    rating TINYINT NOT NULL DEFAULT 5,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE wishlist (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    product_id INT NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY unique_wishlist (user_id, product_id),
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES produk(id) ON DELETE CASCADE
);

CREATE TABLE detail_pesanan (
    id INT AUTO_INCREMENT PRIMARY KEY,
    id_pesanan INT NOT NULL,
    id_produk INT NOT NULL,
    qty INT NOT NULL DEFAULT 1,
    subtotal INT NOT NULL,
    FOREIGN KEY (id_pesanan) REFERENCES pesanan(id) ON DELETE CASCADE,
    FOREIGN KEY (id_produk) REFERENCES produk(id) ON DELETE CASCADE
);

INSERT INTO users (username, password, role, nama, email, telepon, alamat) VALUES
('admin', 'admin123', 'admin', 'Administrator', 'admin@sepatusipayung.com', '081234567890', 'Kantor Pusat SepatuSipayung'),
('customer', 'customer123', 'customer', 'Pelanggan', 'customer@example.com', '081987654321', 'Jl. Contoh No. 88');

INSERT INTO kategori (nama, deskripsi) VALUES
('Sneakers', 'Sepatu kasual dan street style'),
('Formal', 'Sepatu resmi untuk acara dan kantor'),
('Sport', 'Sepatu olahraga dan latihan'),
('Outdoor', 'Sepatu gunung dan petualangan');

INSERT INTO produk (kategori_id, nama, deskripsi, harga, stok, bahan, warna, gambar) VALUES
(1, 'Sneakers Urban Black', 'Sneakers hitam bergaya urban, cocok untuk sehari-hari.', 650000, 25, 'Kulit sintetis', 'Hitam', 'https://images.unsplash.com/photo-1519741491883-178a75d7b209?auto=format&fit=crop&w=900&q=80'),
(1, 'Sneakers Retro Orange', 'Sepatu retro dengan kombinasi oranye, nyaman dan stylish.', 720000, 18, 'Kanvas', 'Oranye', 'https://images.unsplash.com/photo-1528701800489-20ba2bec9d85?auto=format&fit=crop&w=900&q=80'),
(2, 'Formal Classic Brown', 'Sepatu formal cokelat elegan untuk acara resmi.', 980000, 12, 'Kulit asli', 'Cokelat', 'assets/images/sepatuformal.png'),
(2, 'Loafer Hitam Premium', 'Loafer hitam simpel dan modern untuk tampilan profesional.', 1150000, 8, 'Kulit sintetis', 'Hitam', 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=80'),
(3, 'Running Shoes Speed', 'Sepatu lari ringan dengan alas responsif.', 850000, 30, 'Mesh', 'Putih', 'assets/images/sepaturunning.jpg'),
(4, 'Outdoor Adventure Green', 'Sepatu hiking tahan air untuk petualangan di alam.', 1200000, 10, 'Material tahan air', 'Hijau', 'https://images.unsplash.com/photo-1504198458649-3128b932f49f?auto=format&fit=crop&w=900&q=80');

INSERT INTO keranjang (user_id, produk_id, quantity) VALUES
(2, 1, 2),
(2, 5, 1);

INSERT INTO pesanan (customer_name, customer_email, customer_phone, customer_address, total, status) VALUES
('Rizky', 'rizky@example.com', '081298765432', 'Jl. Contoh No. 99, Jakarta', 1450000, 'Diproses'),
('Maya', 'maya@example.com', '081212345678', 'Jl. Kebon Jeruk No. 10, Bogor', 980000, 'Terkirim');

INSERT INTO testimoni (nama, ulasan, rating) VALUES
('Alia', 'SepatuSipayung sangat oke! Pengiriman cepat dan kualitasnya memuaskan.', 5),
('Budi', 'Model sepatunya keren, pas dipakai. Layanan customer juga ramah.', 4),
('Citra', 'Suka sekali dengan desain dan kenyamanannya.', 5);
