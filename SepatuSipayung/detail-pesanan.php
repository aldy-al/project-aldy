<?php
require_once 'config/database.php';

if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$id = isset($_GET['id']) ? intval($_GET['id']) : 0;
$order = queryOne('SELECT * FROM pesanan WHERE id = ' . $id . ' AND customer_email = "' . $conn->real_escape_string($_SESSION['customer_user']['email']) . '"');

if (!$order) {
    header('Location: pesanan-saya.php');
    exit;
}

$details = queryAll('SELECT dp.*, p.nama, p.gambar FROM detail_pesanan dp LEFT JOIN produk p ON p.id = dp.id_produk WHERE dp.id_pesanan = ' . $id);
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Detail Pesanan - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <?php include 'includes/navbar.php'; ?>
    <main id="mainContent">
        <section class="page-hero">
            <div class="container">
                <h1 style="font-weight: 700; margin-bottom: 0.5rem;">Detail Pesanan #<?= intval($order['id']) ?></h1>
                <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Informasi lengkap pesanan Anda.</p>
            </div>
        </section>

        <div class="container my-5">
            <div class="row g-4">
                <div class="col-lg-7">
                    <div class="card shadow-lg p-4">
                        <h4 class="mb-3">Produk di Pesanan</h4>
                        <div class="table-responsive">
                            <table class="table align-middle">
                                <thead>
                                    <tr>
                                        <th>Produk</th>
                                        <th>Qty</th>
                                        <th>Subtotal</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <?php if ($details && $details->num_rows > 0): ?>
                                        <?php while ($item = $details->fetch_assoc()): ?>
                                            <tr>
                                                <td><?= htmlspecialchars($item['nama']) ?></td>
                                                <td><?= intval($item['qty']) ?></td>
                                                <td>Rp <?= number_format($item['subtotal'], 0, ',', '.') ?></td>
                                            </tr>
                                        <?php endwhile; ?>
                                    <?php else: ?>
                                        <tr><td colspan="3" class="text-center py-3">Data produk tidak ditemukan.</td></tr>
                                    <?php endif; ?>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="col-lg-5">
                    <div class="card shadow-lg p-4">
                        <h4 class="mb-3">Informasi Pesanan</h4>
                        <p><strong>Nama:</strong> <?= htmlspecialchars($order['customer_name']) ?></p>
                        <p><strong>Email:</strong> <?= htmlspecialchars($order['customer_email']) ?></p>
                        <p><strong>Telepon:</strong> <?= htmlspecialchars($order['customer_phone']) ?></p>
                        <p><strong>Alamat:</strong> <?= htmlspecialchars($order['customer_address']) ?></p>
                        <p><strong>Total:</strong> Rp <?= number_format($order['total'], 0, ',', '.') ?></p>
                        <p><strong>Status:</strong> <span class="badge bg-info text-dark"><?= htmlspecialchars($order['status']) ?></span></p>
                        <p><strong>Tanggal:</strong> <?= htmlspecialchars($order['tanggal']) ?></p>
                        <a href="pesanan-saya.php" class="btn btn-outline-primary">Kembali ke Pesanan Saya</a>
                    </div>
                </div>
            </div>
        </div>
    </main>
</body>
</html>

