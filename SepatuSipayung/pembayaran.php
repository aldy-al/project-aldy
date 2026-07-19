<?php
require_once 'config/database.php';

if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$customer = $_SESSION['customer_user'];
$orders = queryAll('SELECT id, customer_name, total, status, payment_status, payment_proof, tanggal FROM pesanan WHERE customer_email = "' . $conn->real_escape_string($customer['email']) . '" ORDER BY tanggal DESC');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Pembayaran - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <?php include 'includes/navbar.php'; ?>
    <main id="mainContent">
        <section class="page-hero">
            <div class="container">
                <h1 style="font-weight: 700; margin-bottom: 0.5rem;">Riwayat Pembayaran</h1>
                <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Pantau status pembayaran dan bukti transfer pesanan Anda.</p>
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
                                <th>Status Pesanan</th>
                                <th>Pembayaran</th>
                                <th>Bukti</th>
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
                                        <td>
                                            <?php
                                            $paymentStatus = $order['payment_status'] ?? 'Belum Bayar';
                                            $paymentBadge = 'secondary';
                                            if ($paymentStatus === 'Lunas') { $paymentBadge = 'success'; }
                                            elseif ($paymentStatus === 'Menunggu Konfirmasi') { $paymentBadge = 'warning'; }
                                            elseif ($paymentStatus === 'Ditolak') { $paymentBadge = 'danger'; }
                                            ?>
                                            <span class="badge bg-<?= $paymentBadge ?>"><?= htmlspecialchars($paymentStatus) ?></span>
                                        </td>
                                        <td>
                                            <?php if (!empty($order['payment_proof'])): ?>
                                                <a href="<?= htmlspecialchars($order['payment_proof'], ENT_QUOTES, 'UTF-8') ?>" target="_blank" class="btn btn-sm btn-outline-primary">Lihat</a>
                                            <?php else: ?>
                                                <span class="text-muted">Belum ada</span>
                                            <?php endif; ?>
                                        </td>
                                        <td>
                                            <a href="detail-pesanan.php?id=<?= intval($order['id']) ?>" class="btn btn-sm btn-outline-secondary">Detail</a>
                                        </td>
                                    </tr>
                                <?php endwhile; ?>
                            <?php else: ?>
                                <tr>
                                    <td colspan="7" class="text-center py-4">Belum ada riwayat pembayaran.</td>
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

