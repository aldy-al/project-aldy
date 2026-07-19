<?php
require_once '../config/database.php';
if (!isAdminLoggedIn()) {
    header('Location: ../login.php');
    exit;
}

$flash = getFlash();

if ($_SERVER['REQUEST_METHOD'] === 'POST' && ($_POST['action'] ?? '') === 'update_status') {
    $id = intval($_POST['id'] ?? 0);
    $status = trim($_POST['status'] ?? 'Diproses');
    $paymentStatus = trim($_POST['payment_status'] ?? '');

    if ($id > 0) {
        if ($paymentStatus !== '') {
            $stmt = $conn->prepare('UPDATE pesanan SET status = ?, payment_status = ? WHERE id = ?');
            $stmt->bind_param('ssi', $status, $paymentStatus, $id);
        } else {
            $stmt = $conn->prepare('UPDATE pesanan SET status = ? WHERE id = ?');
            $stmt->bind_param('si', $status, $id);
        }
        $stmt->execute();
        $stmt->close();
        setFlash('success', 'Status pesanan berhasil diperbarui.');
    } else {
        setFlash('danger', 'Data pesanan tidak valid.');
    }

    header('Location: pesanan.php');
    exit;
}

$orders = queryAll('SELECT * FROM pesanan ORDER BY tanggal DESC');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Admin Pesanan - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="../assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
<nav class="navbar navbar-expand-lg navbar-dark bg-dark">
    <div class="container-fluid">
        <a class="navbar-brand" href="dashboard.php">Admin Pesanan</a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#adminNav3">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="adminNav3">
            <ul class="navbar-nav ms-auto">
                <li class="nav-item"><a class="nav-link" href="dashboard.php">Dashboard</a></li>
                <li class="nav-item"><a class="nav-link" href="produk.php">Produk</a></li>
                <li class="nav-item"><a class="nav-link active" href="pesanan.php">Pesanan</a></li>
                <li class="nav-item"><a class="nav-link" href="testimoni.php">Testimoni</a></li>
                <li class="nav-item"><a class="nav-link" href="../logout.php">Logout</a></li>
            </ul>
        </div>
    </div>
</nav>

<div class="container my-5">
    <h1>Kelola Pesanan</h1>
    <p class="text-muted">Kelola status pesanan pelanggan dengan cepat.</p>

    <?php if ($flash): ?>
        <div class="alert alert-<?= htmlspecialchars($flash['type'], ENT_QUOTES, 'UTF-8') ?>"><?= htmlspecialchars($flash['message'], ENT_QUOTES, 'UTF-8') ?></div>
    <?php endif; ?>

    <div class="card p-4 shadow-sm">
        <div class="table-responsive">
            <table class="table table-dark table-hover align-middle">
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Nama Pelanggan</th>
                        <th>Email</th>
                        <th>Telepon</th>
                        <th>Total</th>
                        <th>Pembayaran</th>
                        <th>Bukti</th>
                        <th>Status</th>
                        <th>Tanggal</th>
                    </tr>
                </thead>
                <tbody>
                    <?php while ($order = $orders->fetch_assoc()): ?>
                        <tr>
                            <td><?= intval($order['id']) ?></td>
                            <td><?= htmlspecialchars($order['customer_name']) ?></td>
                            <td><?= htmlspecialchars($order['customer_email']) ?></td>
                            <td><?= htmlspecialchars($order['customer_phone']) ?></td>
                            <td>Rp <?= number_format($order['total'], 0, ',', '.') ?></td>
                            <td>
                                <form method="post" class="d-flex flex-column gap-2">
                                    <input type="hidden" name="action" value="update_status">
                                    <input type="hidden" name="id" value="<?= intval($order['id']) ?>">
                                    <select name="status" class="form-select form-select-sm">
                                        <?php foreach (['Diproses', 'Dikirim', 'Selesai', 'Dibatalkan'] as $statusOption): ?>
                                            <option value="<?= htmlspecialchars($statusOption, ENT_QUOTES, 'UTF-8') ?>" <?= $order['status'] === $statusOption ? 'selected' : '' ?>><?= htmlspecialchars($statusOption, ENT_QUOTES, 'UTF-8') ?></option>
                                        <?php endforeach; ?>
                                    </select>
                                    <select name="payment_status" class="form-select form-select-sm">
                                        <?php foreach (['Belum Bayar', 'Menunggu Konfirmasi', 'Lunas', 'Ditolak'] as $paymentOption): ?>
                                            <option value="<?= htmlspecialchars($paymentOption, ENT_QUOTES, 'UTF-8') ?>" <?= ($order['payment_status'] ?? 'Belum Bayar') === $paymentOption ? 'selected' : '' ?>><?= htmlspecialchars($paymentOption, ENT_QUOTES, 'UTF-8') ?></option>
                                        <?php endforeach; ?>
                                    </select>
                                    <button type="submit" class="btn btn-sm btn-warning">Simpan</button>
                                </form>
                            </td>
                            <td>
                                <?php if (!empty($order['payment_proof'])): ?>
                                    <a href="../<?= htmlspecialchars($order['payment_proof'], ENT_QUOTES, 'UTF-8') ?>" target="_blank" class="btn btn-sm btn-outline-light">Lihat Bukti</a>
                                <?php else: ?>
                                    <span class="text-muted">Belum ada</span>
                                <?php endif; ?>
                            </td>
                            <td><?= htmlspecialchars($order['tanggal']) ?></td>
                        </tr>
                    <?php endwhile; ?>
                </tbody>
            </table>
        </div>
    </div>
</div>

<footer class="py-4">
    <div class="container d-flex justify-content-between align-items-center">
        <p class="mb-0">Lihat detail pesanan dan proses pengiriman dari dashboard admin.</p>
        <a href="dashboard.php" class="text-warning">Kembali ke Dashboard</a>
    </div>
</footer>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
