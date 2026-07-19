<?php
require_once 'config/database.php';

// Check if customer is logged in
if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$cart = isset($_SESSION['cart']) ? $_SESSION['cart'] : [];

if (isset($_GET['action'])) {
    $action = $_GET['action'];
    $id = isset($_GET['id']) ? intval($_GET['id']) : 0;
    if ($action === 'add' && $id > 0) {
        if (!isset($cart[$id])) {
            $cart[$id] = 1;
        } else {
            $cart[$id]++;
        }
        $_SESSION['cart'] = $cart;
        header('Location: keranjang.php');
        exit;
    }
    if ($action === 'remove' && $id > 0) {
        unset($cart[$id]);
        $_SESSION['cart'] = $cart;
        header('Location: keranjang.php');
        exit;
    }
    if ($action === 'update') {
        foreach ($_GET as $key => $value) {
            if (strpos($key, 'qty_') === 0) {
                $productId = intval(substr($key, 4));
                $quantity = max(1, intval($value));
                if ($quantity > 0) {
                    $cart[$productId] = $quantity;
                }
            }
        }
        $_SESSION['cart'] = $cart;
        header('Location: keranjang.php');
        exit;
    }
}

$items = [];
$grandTotal = 0;
if ($cart) {
    $ids = implode(',', array_map('intval', array_keys($cart)));
    $result = queryAll("SELECT * FROM produk WHERE id IN ($ids)");
    while ($row = $result->fetch_assoc()) {
        $row['quantity'] = $cart[$row['id']];
        $row['subTotal'] = $row['quantity'] * $row['harga'];
        $grandTotal += $row['subTotal'];
        $items[] = $row;
    }
}
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Sneakerid - Keranjang Belanja</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    
    <?php include 'includes/navbar.php'; ?>

    <main id="mainContent">
    <div class="container my-5">
    <div class="mb-5">
        <span class="section-title">Keranjang</span>
        <h1 style="font-weight: 700; margin-bottom: 0.5rem;">Keranjang Belanja</h1>
        <p style="color: var(--text-secondary); font-size: 1.1rem;">Review pesanan Anda sebelum melanjutkan ke checkout dengan lebih aman dan nyaman.</p>
    </div>
    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body">
                    <h6 class="fw-bold mb-1">⚠️ Checkout Aman</h6>
                    <p class="mb-0 text-muted small">Data pengiriman Anda selalu aman dan diproses dengan hati-hati.</p>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body">
                    <h6 class="fw-bold mb-1">✅ Proses Cepat</h6>
                    <p class="mb-0 text-muted small">Lanjutkan ke pembayaran dengan satu langkah yang sederhana.</p>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body">
                    <h6 class="fw-bold mb-1">🚚 Pengiriman Terjamin</h6>
                    <p class="mb-0 text-muted small">Pesanan dikemas rapih dan dikirim tepat waktu.</p>
                </div>
            </div>
        </div>
    </div>
    <?php if (empty($items)): ?>
        <div class="card shadow-lg" style="border: none;">
            <div class="card-body text-center py-5">
                <div style="font-size: 3rem; margin-bottom: 1rem;">ðŸ“¦</div>
                <h3 style="font-weight: 700; margin-bottom: 1rem;">Keranjang Anda Kosong</h3>
                <p style="color: var(--text-secondary); margin-bottom: 2rem;">Belum ada produk di keranjang. Mari mulai belanja sekarang!</p>
                <a href="koleksi.php" class="btn btn-primary btn-lg" style="font-weight: 700;">Lihat Koleksi Sepatu</a>
            </div>
        </div>
    <?php else: ?>
        <form method="get" action="keranjang.php" class="mb-4">
            <input type="hidden" name="action" value="update">
            <div class="table-responsive">
                <table class="table" style="background: transparent;">
                    <thead>
                        <tr style="border-bottom: 2px solid rgba(74, 144, 226, 0.2);">
                            <th style="font-weight: 700; color: var(--text);">Produk</th>
                            <th style="font-weight: 700; color: var(--text);">Harga</th>
                            <th style="font-weight: 700; color: var(--text);">Jumlah</th>
                            <th style="font-weight: 700; color: var(--text);">Total</th>
                            <th style="font-weight: 700; color: var(--text);">Aksi</th>
                        </tr>
                    </thead>
                    <tbody>
                        <?php foreach ($items as $item): ?>
                            <tr style="border-bottom: 1px solid rgba(74, 144, 226, 0.1);">
                                <td>
                                    <div class="d-flex align-items-center gap-3">
                                        <img src="<?= htmlspecialchars($item['gambar']) ?>" width="80" class="rounded-2" alt="<?= htmlspecialchars($item['nama']) ?>" style="object-fit: cover; height: 80px;">
                                        <div>
                                            <h6 style="font-weight: 700; margin-bottom: 0.3rem;"><?= htmlspecialchars($item['nama']) ?></h6>
                                            <p style="font-size: 0.85rem; color: var(--text-muted); margin-bottom: 0;">Kategori: <?= htmlspecialchars($item['kategori_id'] ? getCategoryName($item['kategori_id']) : 'Umum') ?></p>
                                        </div>
                                    </div>
                                </td>
                                <td style="color: var(--text-secondary);">Rp <?= number_format($item['harga'], 0, ',', '.') ?></td>
                                <td>
                                    <input id="quantity-<?= intval($item['id']) ?>" name="qty_<?= intval($item['id']) ?>" type="number" min="1" max="20" value="<?= intval($item['quantity']) ?>" class="form-control" style="max-width: 80px;" onchange="updateCartQuantity(<?= intval($item['id']) ?>)">
                                </td>
                                <td style="color: var(--accent); font-weight: 700;">Rp <span id="total-<?= intval($item['id']) ?>"><?= number_format($item['subTotal'], 0, ',', '.') ?></span></td>
                                <td>
                                    <button type="button" class="btn btn-outline-danger btn-sm" onclick="confirmDeleteItem(<?= intval($item['id']) ?>)" style="font-weight: 600;">Hapus</button>
                                </td>
                            </tr>
                        <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
            <div class="d-flex justify-content-between align-items-center mb-4 p-4 rounded-3" style="background: rgba(74, 144, 226, 0.08); border: 1px solid rgba(74, 144, 226, 0.15);">
                <button type="submit" class="btn btn-outline-light" style="font-weight: 700;">Perbarui Keranjang</button>
                <div style="text-align: right;">
                    <p style="color: var(--text-muted); margin-bottom: 0.3rem;">Total Harga:</p>
                    <h3 style="color: var(--accent); font-weight: 700; margin-bottom: 0;">Rp <span id="cartGrandTotal"><?= number_format($grandTotal, 0, ',', '.') ?></span></h3>
                </div>
            </div>
        </form>
        <a href="checkout.php" class="btn btn-primary btn-lg w-100" style="font-weight: 700; padding: 0.75rem;">Lanjut ke Checkout â†’</a>
        <div class="mt-3 text-center">
            <a href="koleksi.php" style="font-weight: 600; color: var(--text-secondary);">← Lanjut Belanja</a>
        </div>
    <?php endif; ?>
</div>
</main>

<div class="modal fade" id="deleteConfirmModal" tabindex="-1" aria-labelledby="deleteConfirmLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content bg-dark text-white">
            <div class="modal-header">
                <h5 class="modal-title" id="deleteConfirmLabel">Konfirmasi Hapus</h5>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body">Apakah Anda yakin ingin menghapus item ini dari keranjang?</div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Batal</button>
                <a id="confirmDeleteBtn" class="btn btn-danger" href="#">Hapus</a>
            </div>
        </div>
    </div>
</div>

<footer class="py-5" role="contentinfo">
    <div class="container">
        <div class="row g-4">
            <div class="col-md-6">
                <p style="margin-bottom: 0; color: var(--text-muted);">Review produk dengan teliti sebelum checkout untuk memastikan semua item sudah sesuai.</p>
            </div>
            <div class="col-md-6 text-md-end">
                <a href="koleksi.php" style="font-weight: 600;">â† Lanjut Belanja</a>
            </div>
        </div>
    </div>
</footer>

<button id="backToTop" class="btn btn-warning rounded-circle" onclick="scrollToTop()" title="Kembali ke atas">&uarr;</button>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="assets/js/scripts.js"></script>
</body>
</html>
