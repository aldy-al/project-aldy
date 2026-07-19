<?php
require_once 'config/database.php';

// Check if customer is logged in
if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$categories = queryAll('SELECT * FROM kategori ORDER BY nama');
$search = trim($_GET['search'] ?? '');
$categoryFilter = trim($_GET['category'] ?? '');
$priceFilter = trim($_GET['price'] ?? '');

$sql = 'SELECT p.*, k.nama AS kategori FROM produk p LEFT JOIN kategori k ON p.kategori_id = k.id WHERE 1=1';
$params = [];

if ($search !== '') {
    $sql .= ' AND (p.nama LIKE ? OR k.nama LIKE ?)';
    $like = '%' . $search . '%';
    $params[] = $like;
    $params[] = $like;
}

if ($categoryFilter !== '') {
    $sql .= ' AND k.nama = ?';
    $params[] = $categoryFilter;
}

if ($priceFilter === 'budget') {
    $sql .= ' AND p.harga <= 500000';
} elseif ($priceFilter === 'mid') {
    $sql .= ' AND p.harga > 500000 AND p.harga <= 1000000';
} elseif ($priceFilter === 'premium') {
    $sql .= ' AND p.harga > 1000000';
}

$sql .= ' ORDER BY p.id DESC';

$stmt = $conn->prepare($sql);
if ($stmt) {
    if ($params) {
        $types = str_repeat('s', count($params));
        $stmt->bind_param($types, ...$params);
    }
    $stmt->execute();
    $products = $stmt->get_result();
    $stmt->close();
} else {
    $products = queryAll($sql);
}
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Sneakerid - Koleksi Sepatu</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    
    <?php include 'includes/navbar.php'; ?>

<header class="page-hero" role="region" aria-labelledby="pageHeading">
    <div class="container">
        <h1 id="pageHeading" style="font-weight: 700; margin-bottom: 0.5rem;">Koleksi Lengkap Sepatu</h1>
        <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Jelajahi berbagai pilihan sepatu dengan gaya dan kategori yang beragam.</p>
    </div>
</header>

<main id="mainContent">
<div class="container my-5">
    <div class="mb-5">
        <div class="card shadow-lg p-4">
            <h4 style="font-weight: 700; margin-bottom: 1.5rem;">Cari & Filter Produk</h4>
            <form method="get" class="row g-3">
                <div class="col-md-4">
                    <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Cari Sepatu</label>
                    <input type="text" name="search" class="form-control" placeholder="Contoh: Running, Formal, Nike..." value="<?= htmlspecialchars($search, ENT_QUOTES, 'UTF-8') ?>">
                </div>
                <div class="col-md-3">
                    <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Kategori</label>
                    <select class="form-select" name="category">
                        <option value="" selected>Semua Kategori</option>
                        <?php $categories->data_seek(0); ?>
                        <?php while ($cat = $categories->fetch_assoc()): ?>
                            <option value="<?= htmlspecialchars($cat['nama']) ?>" <?= $categoryFilter === $cat['nama'] ? 'selected' : '' ?>><?= htmlspecialchars($cat['nama']) ?></option>
                        <?php endwhile; ?>
                    </select>
                </div>
                <div class="col-md-3">
                    <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Harga</label>
                    <select class="form-select" name="price">
                        <option value="" selected>Semua Harga</option>
                        <option value="budget" <?= $priceFilter === 'budget' ? 'selected' : '' ?>>Rp 0 - 500.000</option>
                        <option value="mid" <?= $priceFilter === 'mid' ? 'selected' : '' ?>>Rp 500.001 - 1.000.000</option>
                        <option value="premium" <?= $priceFilter === 'premium' ? 'selected' : '' ?>>Lebih dari Rp 1.000.000</option>
                    </select>
                </div>
                <div class="col-md-2 d-flex align-items-end">
                    <button type="submit" class="btn btn-primary w-100" style="font-weight: 700;">Terapkan</button>
                </div>
            </form>
        </div>
    </div>

    <div class="card shadow-sm border-0 mb-4">
        <div class="card-body d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-2">
            <div>
                <h3 style="font-weight: 700; margin-bottom: 0.25rem;">Total Produk Tersedia</h3>
                <p class="text-muted mb-0">Temukan sepatu yang paling cocok untuk gaya dan kebutuhan Anda.</p>
            </div>
            <div class="badge bg-primary rounded-pill px-3 py-2"><?= intval($products->num_rows) ?> produk</div>
        </div>
    </div>

    <div class="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4" id="productGrid">
        <?php while ($product = $products->fetch_assoc()): ?>
            <?php $gambarProduk = getProductImage($product); ?>
            <div class="col product-card" data-category="<?= htmlspecialchars($product['kategori']) ?>" data-price="<?= intval($product['harga']) ?>">
                <div class="card h-100 shadow-lg">
                    <div class="position-relative">
                        <img src="<?= htmlspecialchars($gambarProduk) ?>" loading="lazy" decoding="async" class="card-img-top" alt="<?= htmlspecialchars($product['nama']) ?>">
                        <div class="product-price-badge">Rp <?= number_format($product['harga'], 0, ',', '.') ?></div>
                    </div>
                    <div class="card-body d-flex flex-column">
                        <h5 class="card-title" style="font-weight: 600;"><?= htmlspecialchars($product['nama']) ?></h5>
                        <p class="card-text" style="font-size: 0.9rem; margin-bottom: 0.5rem;">Kategori: <strong><?= htmlspecialchars($product['kategori']) ?></strong></p>
                        <div class="mt-auto d-flex gap-2 flex-column">
                            <a href="detail-produk.php?id=<?= intval($product['id']) ?>" class="btn btn-outline-light btn-sm" style="font-weight: 600;">Lihat Detail</a>
                            <a href="keranjang.php?action=add&id=<?= intval($product['id']) ?>" class="btn btn-primary btn-sm" style="font-weight: 700;">+ Keranjang</a>
                        </div>
                    </div>
                </div>
            </div>
        <?php endwhile; ?>
    </div>

    <nav aria-label="Halaman produk" class="mt-4">
        <ul class="pagination justify-content-center pagination-dark">
            <li class="page-item disabled"><a class="page-link" href="#">Sebelumnya</a></li>
            <li class="page-item active"><a class="page-link" href="#">1</a></li>
            <li class="page-item"><a class="page-link" href="#">2</a></li>
            <li class="page-item"><a class="page-link" href="#">3</a></li>
            <li class="page-item"><a class="page-link" href="#">Berikutnya</a></li>
        </ul>
    </nav>
</div>
</main>

<footer class="py-5" role="contentinfo">
    <div class="container">
        <div class="row g-4">
            <div class="col-md-6">
                <p style="margin-bottom: 0; color: var(--text-muted);">Temukan koleksi sepatu terbaru dengan berbagai pilihan gaya dan harga terjangkau.</p>
            </div>
            <div class="col-md-6 text-md-end">
                <a href="kontak.php" class="me-3" style="font-weight: 600;">Tanya Produk</a>
                <a href="index.php" style="font-weight: 600;">â† Kembali ke Beranda</a>
            </div>
        </div>
    </div>
</footer>

<button id="backToTop" class="btn btn-warning rounded-circle" onclick="scrollToTop()" title="Kembali ke atas">&uarr;</button>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="assets/js/scripts.js"></script>
</body>
</html>
