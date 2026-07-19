<?php
require_once 'config/database.php';

if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$customer = $_SESSION['customer_user'];
$orders = queryAll('SELECT * FROM pesanan WHERE customer_email = "' . $conn->real_escape_string($customer['email']) . '" ORDER BY tanggal DESC');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Pesanan Saya - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <?php include 'includes/navbar.php'; ?>
    <main id="mainContent">
        <section class="page-hero">
            <div class="container">
                <h1 style="font-weight: 700; margin-bottom: 0.5rem;">Pesanan Saya</h1>
                <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Pantau status dan riwayat pesanan Anda di sini.</p>
            </div>
        </section>

        <div class="container my-5">
            <div class="card shadow-lg p-4">
                <div class="table-responsive">
                    <table class="table align-middle">
                        <thead>
                            <tr>
                                <th>#</th>
                                <th>Tanggal</th>
                                <th>Total</th>
                                <th>Status</th>
                                <th>Aksi</th>
                            </tr>
                        </thead>
                        <tbody>
                            <?php if ($orders && $orders->num_rows > 0): ?>
                                <?php while ($order = $orders->fetch_assoc()): ?>
                                    <tr>
                                        <td><?= intval($order['id']) ?></td>
                                        <td><?= htmlspecialchars($order['tanggal']) ?></td>
                                        <td>Rp <?= number_format($order['total'], 0, ',', '.') ?></td>
                                        <td><span class="badge bg-info text-dark"><?= htmlspecialchars($order['status']) ?></span></td>
                                        <td><a href="detail-pesanan.php?id=<?= intval($order['id']) ?>" class="btn btn-sm btn-outline-primary">Lihat Detail</a></td>
                                    </tr>
                                <?php endwhile; ?>
                            <?php else: ?>
                                <tr>
                                    <td colspan="5" class="text-center py-4">Belum ada pesanan yang dibuat.</td>
                                </tr>
                            <?php endif; ?>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </main>
</body>
</html>

