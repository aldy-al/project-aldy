<?php
require_once 'config/database.php';

if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$userId = intval($_SESSION['customer_user']['id']);
$message = '';
$messageType = '';

if (isset($_GET['action']) && $_GET['action'] === 'remove' && isset($_GET['id'])) {
    $productId = intval($_GET['id']);
    $stmt = $conn->prepare('DELETE FROM wishlist WHERE user_id = ? AND product_id = ?');
    $stmt->bind_param('ii', $userId, $productId);
    $stmt->execute();
    $stmt->close();
    $message = 'Produk berhasil dihapus dari wishlist.';
    $messageType = 'success';
}

if ($_SERVER['REQUEST_METHOD'] === 'POST' && isset($_POST['product_id'])) {
    $productId = intval($_POST['product_id']);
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

$wishlistItems = queryAll('SELECT w.id, w.product_id, p.nama, p.harga, p.gambar FROM wishlist w LEFT JOIN produk p ON p.id = w.product_id WHERE w.user_id = ' . $userId . ' ORDER BY w.id DESC');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Wishlist - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <?php include 'includes/navbar.php'; ?>
    <main id="mainContent">
        <section class="page-hero">
            <div class="container">
                <h1 style="font-weight: 700; margin-bottom: 0.5rem;">Wishlist Saya</h1>
                <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Simpan produk favorit Anda untuk dibeli nanti.</p>
            </div>
        </section>

        <div class="container my-5">
            <?php if ($message): ?>
                <div class="alert alert-<?= htmlspecialchars($messageType, ENT_QUOTES, 'UTF-8') ?>"><?= htmlspecialchars($message, ENT_QUOTES, 'UTF-8') ?></div>
            <?php endif; ?>

            <div class="card shadow-lg p-4">
                <div class="row g-4">
                    <?php if ($wishlistItems && $wishlistItems->num_rows > 0): ?>
                        <?php while ($item = $wishlistItems->fetch_assoc()): ?>
                            <div class="col-md-6 col-lg-4">
                                <div class="card h-100">
                                    <img src="<?= htmlspecialchars($item['gambar']) ?>" class="card-img-top" alt="<?= htmlspecialchars($item['nama']) ?>" style="height: 220px; object-fit: cover;">
                                    <div class="card-body d-flex flex-column">
                                        <h5 class="card-title"><?= htmlspecialchars($item['nama']) ?></h5>
                                        <p class="text-muted">Rp <?= number_format($item['harga'], 0, ',', '.') ?></p>
                                        <div class="mt-auto d-flex gap-2">
                                            <a href="detail-produk.php?id=<?= intval($item['product_id']) ?>" class="btn btn-outline-primary btn-sm">Lihat</a>
                                            <a href="wishlist.php?action=remove&id=<?= intval($item['product_id']) ?>" class="btn btn-outline-danger btn-sm">Hapus</a>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        <?php endwhile; ?>
                    <?php else: ?>
                        <div class="col-12 text-center py-5">
                            <p class="text-muted">Wishlist Anda masih kosong.</p>
                        </div>
                    <?php endif; ?>
                </div>
            </div>
        </div>
    </main>
</body>
</html>

