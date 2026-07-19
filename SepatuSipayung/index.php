<?php
require_once 'config/database.php';
$products = queryAll('SELECT p.*, k.nama AS kategori FROM produk p LEFT JOIN kategori k ON p.kategori_id = k.id ORDER BY p.id DESC LIMIT 4');
$categories = queryAll('SELECT * FROM kategori ORDER BY id');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Sneakerid - Beranda</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    
    <?php include 'includes/navbar.php'; ?>
<main id="mainContent">
<header class="page-hero" role="region" aria-labelledby="heroHeading">
    <div class="container">
        <div class="row align-items-center gy-5">
            <div class="col-lg-7">
                <span class="section-title">Koleksi Premium</span>
                <h1 id="heroHeading">Langkah Pasti, Gaya Maksimal.</h1>
                <p class="lead" style="font-size: 1.1rem; color: var(--text-secondary); margin-bottom: 2rem;">Koleksi sepatu modern untuk tampilan urban dan profesional. Temukan model terbaik untuk setiap momen kehidupan Anda.</p>
                <div class="d-flex flex-wrap gap-3 mt-5 align-items-center hero-ctas">
                    <a href="koleksi.php" class="btn btn-cta-primary btn-lg" aria-label="Lihat koleksi lengkap">Lihat Koleksi Lengkap</a>
                    <a href="kontak.php" class="btn btn-cta-secondary btn-lg" aria-label="Hubungi kami">Hubungi Kami</a>
                    <a href="koleksi.php#best-sellers" class="btn btn-outline-light btn-lg d-none d-lg-inline" aria-label="Lihat best sellers">Best Sellers Kami</a>
                </div>
            </div>
            <div class="col-lg-5">
                <div class="card p-5 shadow-lg">
                    <div class="mb-3">
                        <h5 class="card-title" style="color: var(--accent); font-weight: 700; font-size: 1.1rem;">✨ Promo Eksklusif</h5>
                    </div>
                    <p class="card-text" style="font-size: 1rem; margin-bottom: 1.5rem;">Dapatkan penawaran spesial untuk pembelian hari ini:</p>
                    <ul class="list-unstyled" style="margin-bottom: 1.5rem;">
                        <li style="margin-bottom: 0.75rem; color: var(--text-secondary);">✓ Diskon hingga 20% untuk member baru</li>
                        <li style="margin-bottom: 0.75rem; color: var(--text-secondary);">✓ Pengiriman gratis untuk pembelian minimal</li>
                        <li style="margin-bottom: 0.75rem; color: var(--text-secondary);">✓ Garansi uang kembali 7 hari</li>
                    </ul>
                    <div class="d-flex flex-wrap gap-2">
                        <span class="badge bg-primary">Diskon 20%</span>
                        <span class="badge bg-secondary">Gratis Ongkir</span>
                        <span class="badge bg-success">Terpercaya</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
</header>

    <div class="container my-5">
        <div class="row mb-5">
            <div class="col-lg-12">
                <div class="card overflow-hidden hero-feature shadow-lg">
                    <div class="row g-0 align-items-center">
                        <div class="col-md-5">
                            <img src="assets/images/sepatusneaker1.jpg" loading="lazy" decoding="async" class="img-fluid h-100 w-100" alt="Sepatu Sneaker" style="object-fit: cover; min-height: 300px;">
                        </div>
                        <div class="col-md-7 p-5 position-relative">
                            <div style="margin-bottom: 0.5rem;">
                                <span class="badge bg-primary">Produk Unggulan</span>
                            </div>
                            <h3 style="font-weight: 700; margin-bottom: 1rem;">Koleksi Sneaker Terbaru</h3>
                            <p class="card-text" style="font-size: 1rem; margin-bottom: 1.5rem;">Temukan sneaker modern dengan desain minimalis dan kenyamanan maksimal. Sempurna untuk gaya urban keseharian Anda dengan material premium dan finishing terbaik.</p>
                            <div class="d-flex gap-3 flex-wrap">
                                <a href="koleksi.php" class="btn btn-primary" style="font-weight: 700;">Jelajahi Sneaker</a>
                                <a href="koleksi.php" class="btn btn-outline-light" style="font-weight: 600;">Lihat Koleksi</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    <div id="heroCarousel" class="carousel slide mb-5" data-bs-ride="carousel" aria-roledescription="carousel">
        <div class="carousel-inner rounded-4 overflow-hidden shadow-lg">
            <div class="carousel-item active">
                <img src="assets/images/sepatulish1.png" loading="lazy" decoding="async" class="d-block w-100" alt="Sepatu Stylish">
                <div class="carousel-caption d-none d-md-block text-start">
                    <h2>Desain Elegan</h2>
                    <p>Sepatu casual dan formal dengan kualitas terbaik.</p>
                </div>
            </div>
            <div class="carousel-item">
                <img src="assets/images/sepatusneakers1.jpg" loading="lazy" decoding="async" class="d-block w-100" alt="Sepatu Sneakers1">
                <div class="carousel-caption d-none d-md-block text-start">
                    <h2>Koleksi Sneakers</h2>
                    <p>Nikmati kenyamanan urban setiap langkahmu.</p>
                </div>
            </div>
            <div class="carousel-item">
                <img src="assets/images/sepatuolahraga1.jpg" loading="lazy" decoding="async" class="d-block w-100" alt="Sepatu Olahraga">
                <div class="carousel-caption d-none d-md-block text-start">
                    <h2>Sporty & Tangguh</h2>
                    <p>Sepatu olahraga dengan dukungan performa maksimal.</p>
                </div>
            </div>
        </div>
        <button class="carousel-control-prev" type="button" data-bs-target="#heroCarousel" data-bs-slide="prev">
            <span class="carousel-control-prev-icon"></span>
            <span class="visually-hidden">Sebelumnya</span>
        </button>
        <button class="carousel-control-next" type="button" data-bs-target="#heroCarousel" data-bs-slide="next">
            <span class="carousel-control-next-icon"></span>
            <span class="visually-hidden">Berikutnya</span>
        </button>
    </div>

    <div class="row g-4 mb-5">
        <div class="col-md-4">
            <div class="card h-100 shadow-lg">
                <div class="card-body">
                    <div style="font-size: 2rem; margin-bottom: 1rem; color: var(--accent);">🎯</div>
                    <h5 class="card-title" style="font-weight: 700;">Pilihan Terbaik</h5>
                    <p class="card-text">Koleksi sepatu berkualitas tinggi yang dipilih khusus untuk memenuhi gaya dan kebutuhan Anda.</p>
                    <a href="koleksi.php" class="btn btn-outline-primary mt-2" style="font-weight: 600;">Telusuri →</a>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card h-100 shadow-lg">
                <div class="card-body">
                    <div style="font-size: 2rem; margin-bottom: 1rem; color: var(--accent);">✅</div>
                    <h5 class="card-title" style="font-weight: 700;">Pengiriman Cepat</h5>
                    <p class="card-text">Layanan pengiriman ekspres 1-2 hari untuk wilayah Jabodetabek dengan tracking lengkap.</p>
                    <span class="badge bg-primary mt-2">Gratis Ongkir</span>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card h-100 shadow-lg">
                <div class="card-body">
                    <div style="font-size: 2rem; margin-bottom: 1rem; color: var(--accent);">💯</div>
                    <h5 class="card-title" style="font-weight: 700;">Terpercaya</h5>
                    <p class="card-text">Garansi uang kembali 7 hari, produk original 100%, dan layanan pelanggan 24/7.</p>
                    <span class="badge bg-success mt-2">Terjamin</span>
                </div>
            </div>
        </div>
    </div>

    <section class="mb-5">
        <div class="row g-4">
            <div class="col-lg-7">
                <div class="card p-5 shadow-lg">
                    <div style="margin-bottom: 0.5rem;">
                        <span class="badge bg-primary" style="font-size: 0.85rem;">Tentang Kami</span>
                    </div>
                    <h3 style="font-weight: 700; margin-bottom: 1.5rem;">Tentang Sneakerid</h3>
                    <p style="margin-bottom: 1rem;">Sneakerid adalah brand e-commerce sepatu modern yang menghadirkan desain premium dengan kualitas jahitan terbaik. Kami menyediakan koleksi lengkap untuk gaya hidup urban, profesional, dan kasual.</p>
                    <p style="margin-bottom: 1.5rem;">Setiap produk telah melalui seleksi ketat untuk memastikan desain menarik, material berkualitas, dan kenyamanan maksimal. Kami berkomitmen memberikan pengalaman belanja terbaik untuk setiap pelanggan.</p>
                    <div class="alert alert-info" role="alert" style="margin-bottom: 1.5rem;">
                        <strong>💡 Tips Memilih Sepatu:</strong><br>
                        Pastikan ukuran pas, bahan bernapas, dukungan kaki baik, dan sesuai dengan gaya aktivitas Anda.
                    </div>
                    <div class="input-group mb-3">
                        <input type="text" class="form-control" placeholder="Cari gaya sepatu favorit..." aria-label="Cari sepatu">
                        <button class="btn btn-primary" type="button" style="font-weight: 700;">Cari</button>
                    </div>
                </div>
            </div>
            <div class="col-lg-5">
                <div class="card p-5 shadow-lg">
                    <h3 style="font-weight: 700; margin-bottom: 1.5rem;">Dengarkan Suasana Toko</h3>
                    <p style="margin-bottom: 1.5rem; color: var(--text-secondary);">Putar musik dan notifikasi toko untuk merasakan pengalaman berbelanja yang lebih menyenangkan.</p>
                    <div class="audio-toolbar mb-4">
                        <audio id="storeAudio" src="assets/audio/notification.mp3" preload="none"></audio>
                        <button class="btn btn-primary" onclick="playAudio()" style="font-weight: 700;">▶ Putar</button>
                        <button class="btn btn-outline-light" onclick="pauseAudio()" style="font-weight: 600;">⏸ Pause</button>
                    </div>
                    <p class="small" style="color: va r(--text-muted);">Gunakan tombol di atas untuk memutar audio promosi dan ambience toko kami.</p>
                </div>
            </div>
        </div>
    </section>

    <section class="mb-5">
        <div class="mb-5">
            <h2 style="font-weight: 700; margin-bottom: 0.5rem;">Produk Terbaru</h2>
            <p style="color: var(--text-secondary); font-size: 1.1rem;">Koleksi terbaru sepatu premium pilihan kami</p>
        </div>

    <div class="row row-cols-1 row-cols-md-2 row-cols-xl-4 g-4 mb-5">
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
                            <a href="detail-produk.php?id=<?= intval($product['id']) ?>" class="btn btn-outline-light btn-sm" style="font-weight: 600;" aria-label="Detail <?= htmlspecialchars($product['nama']) ?>">Lihat Detail</a>
                            <a href="keranjang.php?action=add&id=<?= intval($product['id']) ?>" class="btn btn-primary btn-sm" style="font-weight: 700;" aria-label="Beli <?= htmlspecialchars($product['nama']) ?>">Beli Sekarang</a>
                        </div>
                    </div>
                </div>
            </div>
        <?php endwhile; ?>
    </div>

    </section>

    <section class="mb-5">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 style="font-weight: 700; margin-bottom: 0.5rem;">Mengapa Pelanggan Suka Kami</h2>
                <p style="color: var(--text-secondary);">Rating dan feedback positif dari ribuan pelanggan puas</p>
            </div>
            <div>
                <div style="font-size: 2rem; color: var(--accent); font-weight: 700;">â­ 4.8/5</div>
                <p style="font-size: 0.85rem; color: var(--text-muted);">Dari 2000+ ulasan</p>
            </div>
        </div>

    <div class="row g-4">
        <div class="col-md-4">
            <div class="card p-4 shadow-lg">
                <div style="font-size: 1.5rem; margin-bottom: 1rem; color: var(--accent);">âš¡ Pengiriman Cepat</div>
                <h5 style="font-weight: 700; margin-bottom: 0.5rem;">1-2 Hari</h5>
                <p style="color: var(--text-secondary); margin-bottom: 1rem;">Pengiriman kilat untuk seluruh wilayah Jabodetabek.</p>
                <div class="progress" style="height: 4px;"><div class="progress-bar" style="width: 85%; background-color: var(--accent);"></div></div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card p-4 shadow-lg">
                <div style="font-size: 1.5rem; margin-bottom: 1rem; color: var(--accent);">ðŸ“¦ Produk Original</div>
                <h5 style="font-weight: 700; margin-bottom: 0.5rem;">100% Terjamin</h5>
                <p style="color: var(--text-secondary); margin-bottom: 1rem;">Semua produk resmi dengan sertifikat keaslian.</p>
                <div class="progress" style="height: 4px;"><div class="progress-bar" style="width: 100%; background-color: var(--accent);"></div></div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card p-4 shadow-lg">
                <div style="font-size: 1.5rem; margin-bottom: 1rem; color: var(--accent);">ðŸ›¡ï¸ Garansi Uang Kembali</div>
                <h5 style="font-weight: 700; margin-bottom: 0.5rem;">7 Hari</h5>
                <p style="color: var(--text-secondary); margin-bottom: 1rem;">Jaminan uang kembali 100% jika tidak puas.</p>
                <div class="progress" style="height: 4px;"><div class="progress-bar" style="width: 95%; background-color: var(--accent);"></div></div>
            </div>
        </div>
    </div>
 </div>

</main>

<footer class="py-4" role="contentinfo">
    <div class="container d-flex flex-column flex-md-row justify-content-between align-items-center">
        <p class="mb-2 mb-md-0">&copy; 2026 Sneakerid. Semua hak cipta dilindungi.</p>
        <div class="footer-links">
            <a href="profile.php" class="me-3">Profil</a>
            <a href="kontak.php" class="me-3">Kontak</a>
        </div>
    </div>
</footer>

<button id="backToTop" class="btn btn-warning rounded-circle" onclick="scrollToTop()" title="Kembali ke atas">
    &uarr;
</button>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="assets/js/scripts.js"></script>
</body>
</html>
