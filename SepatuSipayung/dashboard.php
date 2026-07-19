<?php
require_once 'config/database.php';

// Check if customer is logged in
if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$products = queryAll('SELECT p.*, k.nama AS kategori FROM produk p LEFT JOIN kategori k ON p.kategori_id = k.id ORDER BY p.id DESC LIMIT 6');
$popularProducts = queryAll('SELECT p.*, k.nama AS kategori FROM produk p LEFT JOIN kategori k ON p.kategori_id = k.id ORDER BY p.stok ASC LIMIT 3');
$productsError = $products === false ? 'Gagal memuat produk. Pastikan tabel produk dan kategori sudah ada di database.' : '';
$popularProductsError = $popularProducts === false ? 'Gagal memuat produk populer. Pastikan tabel produk dan kategori sudah ada di database.' : '';
$customer = $_SESSION['customer_user'] ?? [];
$customerName = htmlspecialchars($customer['nama'] ?? 'Pelanggan', ENT_QUOTES, 'UTF-8');
$customerEmail = htmlspecialchars($customer['email'] ?? '-', ENT_QUOTES, 'UTF-8');
$customerPhone = htmlspecialchars($customer['telepon'] ?? 'Belum diisi', ENT_QUOTES, 'UTF-8');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Dashboard - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    
    <?php include 'includes/navbar.php'; ?>
    
    <main id="mainContent">
        <!-- Welcome Section -->
        <section class="page-hero" role="region" aria-labelledby="welcomeHeading">
            <div class="container">
                <div class="row align-items-center gy-4">
                    <div class="col-lg-7">
                        <h1 id="welcomeHeading" style="font-weight: 700; margin-bottom: 1rem;">
                            Selamat Datang, <?= htmlspecialchars($customer['nama']) ?>! 👋
                        </h1>
                        <p class="lead" style="font-size: 1.1rem; color: var(--text-secondary); margin-bottom: 2rem;">
                            Senang Anda kembali! Lanjutkan berbelanja koleksi sepatu favorit Anda.
                        </p>
                        <div class="d-flex flex-wrap gap-3">
                            <a href="koleksi.php" class="btn btn-cta-primary btn-lg">Jelajahi Koleksi</a>
                            <a href="keranjang.php" class="btn btn-cta-secondary btn-lg">Lihat Keranjang</a>
                            <a href="wishlist.php" class="btn btn-outline-warning btn-lg">Wishlist Saya</a>
                            <a href="pembayaran.php" class="btn btn-outline-info btn-lg">Riwayat Pembayaran</a>
                        </div>
                    </div>
                    <div class="col-lg-5">
                        <div class="card p-4 shadow-lg">
                            <h5 class="card-title" style="font-weight: 700; margin-bottom: 1.5rem;">🔍 Informasi Profil</h5>
                            <div class="mb-3">
                                <label class="text-muted small">Nama</label>
                                <p style="font-weight: 600;"><?= htmlspecialchars($customer['nama']) ?></p>
                            </div>
                            <div class="mb-3">
                                <label class="text-muted small">Email</label>
                                <p style="font-weight: 600;"><?= htmlspecialchars($customer['email']) ?></p>
                            </div>
                            <div class="mb-3">
                                <label class="text-muted small">Telepon</label>
                                <p style="font-weight: 600;"><?= htmlspecialchars($customer['telepon'] ?: 'Belum diisi') ?></p>
                            </div>
                            <a href="customer-profile.php" class="btn btn-outline-primary btn-sm">Edit Profil</a>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- Quick Actions -->
        <section class="container my-5">
            <h2 style="font-weight: 700; margin-bottom: 2rem;">Aksi Cepat</h2>
            <div class="row g-4">
                <div class="col-md-3">
                    <div class="card h-100 text-center p-4 shadow-lg cursor-pointer" onclick="window.location='koleksi.php'" style="cursor: pointer; transition: transform 0.2s;">
                        <div style="font-size: 2.5rem; margin-bottom: 1rem;">👟</div>
                        <h5 class="card-title" style="font-weight: 700;">Koleksi Sepatu</h5>
                        <p class="card-text text-muted">Jelajahi semua produk terbaru</p>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card h-100 text-center p-4 shadow-lg" onclick="window.location='keranjang.php'" style="cursor: pointer; transition: transform 0.2s;">
                        <div style="font-size: 2.5rem; margin-bottom: 1rem;">🛒</div>
                        <h5 class="card-title" style="font-weight: 700;">Keranjang Belanja</h5>
                        <p class="card-text text-muted">Lihat produk di keranjang</p>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card h-100 text-center p-4 shadow-lg" onclick="window.location='checkout.php'" style="cursor: pointer; transition: transform 0.2s;">
                        <div style="font-size: 2.5rem; margin-bottom: 1rem;">💳</div>
                        <h5 class="card-title" style="font-weight: 700;">Checkout</h5>
                        <p class="card-text text-muted">Lanjutkan ke pembayaran</p>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card h-100 text-center p-4 shadow-lg" onclick="window.location='customer-profile.php'" style="cursor: pointer; transition: transform 0.2s;">
                        <div style="font-size: 2.5rem; margin-bottom: 1rem;">👤</div>
                        <h5 class="card-title" style="font-weight: 700;">Profil Saya</h5>
                        <p class="card-text text-muted">Kelola data pribadi</p>
                    </div>
                </div>
            </div>
        </section>

        <!-- Recommended Products -->
        <section class="container my-5">
            <h2 style="font-weight: 700; margin-bottom: 2rem;">Produk yang Mungkin Anda Sukai</h2>
            <?php if ($productsError): ?>
                <div class="alert alert-warning"><?= htmlspecialchars($productsError, ENT_QUOTES, 'UTF-8') ?></div>
            <?php endif; ?>
            <div class="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4">
                <?php if ($products && $products->num_rows > 0): ?>
                    <?php while ($product = $products->fetch_assoc()): ?>
                    <?php $gambarProduk = getProductImage($product); ?>
                    <div class="col">
                        <div class="card h-100 shadow-lg product-card" data-category="<?= htmlspecialchars($product['kategori']) ?>" data-price="<?= intval($product['harga']) ?>">
                            <div class="position-relative">
                                <img src="<?= htmlspecialchars($gambarProduk) ?>" loading="lazy" decoding="async" class="card-img-top" alt="<?= htmlspecialchars($product['nama']) ?>">
                                <div class="product-price-badge">Rp <?= number_format($product['harga'], 0, ',', '.') ?></div>
                            </div>
                            <div class="card-body d-flex flex-column">
                                <h5 class="card-title" style="font-weight: 600;"><?= htmlspecialchars($product['nama']) ?></h5>
                                <p class="card-text" style="font-size: 0.9rem;">Kategori: <?= htmlspecialchars($product['kategori']) ?></p>
                                <div class="mt-auto d-flex gap-2 flex-column">
                                    <a href="detail-produk.php?id=<?= intval($product['id']) ?>" class="btn btn-outline-light btn-sm" style="font-weight: 600;">Lihat Detail</a>
                                    <a href="keranjang.php?action=add&id=<?= intval($product['id']) ?>" class="btn btn-primary btn-sm" style="font-weight: 700;">Beli Sekarang</a>
                                </div>
                            </div>
                        </div>
                    </div>
                    <?php endwhile; ?>
                <?php else: ?>
                    <div class="col-12">
                        <div class="alert alert-info">Belum ada produk yang dapat ditampilkan.</div>
                    </div>
                <?php endif; ?>
            </div>
        </section>

        <section class="container my-5">
            <h2 style="font-weight: 700; margin-bottom: 2rem;">Produk yang Sering Dipilih</h2>
            <?php if ($popularProductsError): ?>
                <div class="alert alert-warning"><?= htmlspecialchars($popularProductsError, ENT_QUOTES, 'UTF-8') ?></div>
            <?php endif; ?>
            <div class="row row-cols-1 row-cols-md-3 g-4">
                <?php if ($popularProducts && $popularProducts->num_rows > 0): ?>
                    <?php while ($popular = $popularProducts->fetch_assoc()): ?>
                    <div class="col">
                        <div class="card h-100 shadow-lg">
                            <div class="card-body">
                                <h5 class="card-title" style="font-weight: 700;"><?= htmlspecialchars($popular['nama']) ?></h5>
                                <p class="card-text text-muted">Kategori: <?= htmlspecialchars($popular['kategori']) ?></p>
                                <p class="card-text">Rp <?= number_format($popular['harga'], 0, ',', '.') ?></p>
                                <a href="detail-produk.php?id=<?= intval($popular['id']) ?>" class="btn btn-sm btn-primary">Lihat Produk</a>
                            </div>
                        </div>
                    </div>
                    <?php endwhile; ?>
                <?php endif; ?>
            </div>
        </section>

        <!-- Info Section -->
        <section class="container my-5">
            <div class="row g-4 mb-5">
                <div class="col-md-4">
                    <div class="card h-100 shadow-lg">
                        <div class="card-body">
                            <div style="font-size: 2rem; margin-bottom: 1rem; color: var(--accent);">✅</div>
                            <h5 class="card-title" style="font-weight: 700;">Pengiriman Cepat</h5>
                            <p class="card-text">Pengiriman 1-2 hari ke seluruh Indonesia dengan tracking real-time.</p>
                        </div>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card h-100 shadow-lg">
                        <div class="card-body">
                            <div style="font-size: 2rem; margin-bottom: 1rem; color: var(--accent);">💯</div>
                            <h5 class="card-title" style="font-weight: 700;">Produk Asli</h5>
                            <p class="card-text">Jaminan 100% produk original dengan garansi uang kembali 7 hari.</p>
                        </div>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card h-100 shadow-lg">
                        <div class="card-body">
                            <div style="font-size: 2rem; margin-bottom: 1rem; color: var(--accent);">🎮</div>
                            <h5 class="card-title" style="font-weight: 700;">Layanan 24/7</h5>
                            <p class="card-text">Tim customer service siap membantu Anda kapan saja melalui chat atau telepon.</p>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>

    <footer style="background-color: var(--dark); color: var(--text-light); margin-top: 4rem; padding: 2rem 0;">
        <div class="container">
            <div class="row mb-4">
                <div class="col-md-3 mb-3">
                    <h6 style="font-weight: 700;">Sneakerid</h6>
                    <p style="font-size: 0.9rem;">E-commerce sepatu terpercaya dengan koleksi lengkap dan harga terjangkau.</p>
                </div>
                <div class="col-md-3 mb-3">
                    <h6 style="font-weight: 700;">Menu</h6>
                    <ul class="list-unstyled" style="font-size: 0.9rem;">
                        <li><a href="koleksi.php" style="color: var(--text-light); text-decoration: none;">Koleksi</a></li>
                        <li><a href="profile.php" style="color: var(--text-light); text-decoration: none;">Profil Toko</a></li>
                        <li><a href="kontak.php" style="color: var(--text-light); text-decoration: none;">Kontak</a></li>
                    </ul>
                </div>
                <div class="col-md-3 mb-3">
                    <h6 style="font-weight: 700;">Akun</h6>
                    <ul class="list-unstyled" style="font-size: 0.9rem;">
                        <li><a href="customer-profile.php" style="color: var(--text-light); text-decoration: none;">Profil Saya</a></li>
                        <li><a href="keranjang.php" style="color: var(--text-light); text-decoration: none;">Keranjang</a></li>
                        <li><a href="logout.php" style="color: var(--text-light); text-decoration: none;">Logout</a></li>
                    </ul>
                </div>
                <div class="col-md-3 mb-3">
                    <h6 style="font-weight: 700;">Hubungi Kami</h6>
                    <p style="font-size: 0.9rem;">Email: info@Sneakerid.com<br>Telepon: +62 XXX XXXX XXXX</p>
                </div>
            </div>
            <hr style="border-color: rgba(255,255,255,0.2);">
            <div class="text-center" style="font-size: 0.85rem; color: var(--text-secondary);">
                <p>&copy; 2024 Sneakerid. Semua hak cipta dilindungi.</p>
            </div>
        </div>
    </footer>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
    <script src="assets/js/scripts.js"></script>
</body>
</html>

