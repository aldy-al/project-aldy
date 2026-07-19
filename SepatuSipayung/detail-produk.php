<?php
require_once 'config/database.php';

if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$id = isset($_GET['id']) ? intval($_GET['id']) : 0;
$product = getProductById($id);
if (!$product) {
    header('Location: koleksi.php');
    exit;
}

$userId = intval($_SESSION['customer_user']['id']);
$message = '';
$messageType = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST' && isset($_POST['wishlist_product_id'])) {
    $productId = intval($_POST['wishlist_product_id']);
    $check = $conn->prepare('SELECT id FROM wishlist WHERE user_id = ? AND product_id = ? LIMIT 1');
    $check->bind_param('ii', $userId, $productId);
    $check->execute();
    $exists = $check->get_result()->fetch_assoc();
    $check->close();

    if (!$exists) {
        $stmt = $conn->prepare('INSERT INTO wishlist (user_id, product_id) VALUES (?, ?)');
        $stmt->bind_param('ii', $userId, $productId);
        $stmt->execute();
        $stmt->close();
        $message = 'Produk berhasil ditambahkan ke wishlist.';
        $messageType = 'success';
    } else {
        $message = 'Produk ini sudah ada di wishlist.';
        $messageType = 'warning';
    }
}

$wishlistCheck = $conn->prepare('SELECT id FROM wishlist WHERE user_id = ? AND product_id = ? LIMIT 1');
$wishlistCheck->bind_param('ii', $userId, $id);
$wishlistCheck->execute();
$inWishlist = $wishlistCheck->get_result()->fetch_assoc();
$wishlistCheck->close();
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Sneakerid - Detail Produk</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    
    <?php include 'includes/navbar.php'; ?>

    <main id="mainContent">
    <div class="container my-5">
    <div class="mb-4">
        <span class="section-title">Detail Produk</span>
    </div>
    <nav aria-label="breadcrumb">
        <ol class="breadcrumb bg-dark text-white px-3 py-2 rounded-3">
            <li class="breadcrumb-item"><a href="index.php" class="text-decoration-none text-warning">Beranda</a></li>
            <li class="breadcrumb-item"><a href="koleksi.php" class="text-decoration-none text-warning">Koleksi</a></li>
            <li class="breadcrumb-item active text-white" aria-current="page">Detail Produk</li>
        </ol>
    </nav>

    <?php if ($message): ?>
        <div class="alert alert-<?= htmlspecialchars($messageType, ENT_QUOTES, 'UTF-8') ?> mt-3"><?= htmlspecialchars($message, ENT_QUOTES, 'UTF-8') ?></div>
    <?php endif; ?>

    <div class="row g-4 align-items-start">
        <?php $gambarProduk = getProductImage($product); ?>
        <div class="col-lg-6">
            <div id="detailCarousel" class="carousel slide rounded-4 shadow-lg" data-bs-ride="carousel">
                <div class="carousel-inner">
                    <div class="carousel-item active">
                        <img src="<?= htmlspecialchars($gambarProduk) ?>" class="d-block w-100" alt="<?= htmlspecialchars($product['nama']) ?>">
                    </div>
                    <div class="carousel-item">
                        <img src="https://images.unsplash.com/photo-1519741491883-178a75d7b209?auto=format&fit=crop&w=1200&q=80" class="d-block w-100" alt="Sepatu Detail">
                    </div>
                    <div class="carousel-item">
                        <img src="https://images.unsplash.com/photo-1528701800489-20ba2bec9d85?auto=format&fit=crop&w=1200&q=80" class="d-block w-100" alt="Sepatu Detail 2">
                    </div>
                </div>
                <button class="carousel-control-prev" type="button" data-bs-target="#detailCarousel" data-bs-slide="prev">
                    <span class="carousel-control-prev-icon"></span>
                </button>
                <button class="carousel-control-next" type="button" data-bs-target="#detailCarousel" data-bs-slide="next">
                    <span class="carousel-control-next-icon"></span>
                </button>
            </div>
        </div>
        <div class="col-lg-6">
            <div class="card p-4 shadow-sm">
                <div class="d-flex justify-content-between align-items-start gap-3 mb-3">
                    <div>
                        <h2 class="mb-2"><?= htmlspecialchars($product['nama']) ?></h2>
                        <p class="text-warning h4 mb-0">Rp <?= number_format($product['harga'], 0, ',', '.') ?></p>
                    </div>
                    <span class="badge bg-success">Ready Stock</span>
                </div>
                <p class="text-muted mb-3"><strong>Kategori:</strong> <?= htmlspecialchars($product['kategori']) ?></p>
                <p><?= nl2br(htmlspecialchars($product['deskripsi'])) ?></p>
                <ul class="list-group list-group-flush mb-3">
                    <li class="list-group-item bg-dark">Bahan: <?= htmlspecialchars($product['bahan']) ?></li>
                    <li class="list-group-item bg-dark">Warna: <?= htmlspecialchars($product['warna']) ?></li>
                    <li class="list-group-item bg-dark">Tersedia: <?= htmlspecialchars($product['stok']) ?> pasang</li>
                </ul>
                <div class="d-grid gap-2 d-md-flex justify-content-md-start">
                    <a href="keranjang.php?action=add&id=<?= intval($product['id']) ?>" class="btn btn-primary btn-lg">Tambah ke Keranjang</a>
                    <form method="post" class="d-inline">
                        <input type="hidden" name="wishlist_product_id" value="<?= intval($product['id']) ?>">
                        <button type="submit" class="btn btn-outline-warning btn-lg"><?= $inWishlist ? 'Sudah di Wishlist' : 'Tambah ke Wishlist' ?></button>
                    </form>
                    <a href="koleksi.php" class="btn btn-outline-light btn-lg">Lihat Lebih Banyak</a>
                </div>
            </div>
        </div>
    </div>

    <div class="mt-5 card p-4 shadow-sm">
        <h4 class="mb-3">Review Produk</h4>
        <p class="mb-3">Sepatu ini didesain untuk kenyamanan maksimal, dengan sol anti selip dan bahan bernafas. Cocok untuk penggunaan harian atau acara resmi.</p>
        <div class="d-flex flex-wrap gap-2">
            <span class="badge bg-success">Terlaris</span>
            <span class="badge bg-info">Gratis ongkir khusus hari ini</span>
            <span class="badge bg-secondary">Kualitas premium</span>
        </div>
    </div>
</div>
</main>

<footer class="py-4">
    <div class="container d-flex flex-column flex-md-row justify-content-between align-items-center">
        <p class="mb-2 mb-md-0">Detail produk lengkap untuk keputusan belanja yang tepat.</p>
        <a href="koleksi.php" class="text-warning">Kembali ke Koleksi</a>
    </div>
</footer>

<button id="backToTop" class="btn btn-warning rounded-circle" onclick="scrollToTop()" title="Kembali ke atas">&uarr;</button>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="assets/js/scripts.js"></script>
</body>
</html>
