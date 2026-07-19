<?php
require_once '../config/database.php';
if (!isAdminLoggedIn()) {
    header('Location: ../login.php');
    exit;
}

$adminName = $_SESSION['admin_user']['nama'] ?? 'Administrator';
$summary = [
    'Produk' => countRows('produk'),
    'Pesanan' => countRows('pesanan'),
    'Testimoni' => countRows('testimoni'),
    'Pengguna' => countRows('users'),
];

$recentOrders = queryAll('SELECT * FROM pesanan ORDER BY tanggal DESC LIMIT 5');
$popularProducts = queryAll('SELECT p.nama, p.harga, COUNT(dp.id) AS terjual FROM produk p LEFT JOIN detail_pesanan dp ON dp.id_produk = p.id GROUP BY p.id ORDER BY terjual DESC LIMIT 5');
$totalSales = queryOne('SELECT COALESCE(SUM(total), 0) AS total FROM pesanan');
$todayOrders = queryOne('SELECT COUNT(*) AS total FROM pesanan WHERE DATE(tanggal) = CURDATE()');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Admin Dashboard - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="../assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
<nav class="navbar navbar-expand-lg navbar-dark bg-dark">
    <div class="container-fluid">
        <a class="navbar-brand" href="dashboard.php">Admin Sneakerid</a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#adminNav">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="adminNav">
            <ul class="navbar-nav ms-auto">
                <li class="nav-item"><a class="nav-link active" href="dashboard.php">Dashboard</a></li>
                <li class="nav-item"><a class="nav-link" href="produk.php">Produk</a></li>
                <li class="nav-item"><a class="nav-link" href="pesanan.php">Pesanan</a></li>
                <li class="nav-item"><a class="nav-link" href="testimoni.php">Testimoni</a></li>
                <li class="nav-item"><a class="nav-link" href="../logout.php">Logout</a></li>
            </ul>
        </div>
    </div>
</nav>

<div class="container my-5">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h1>Dashboard Admin</h1>
            <p class="text-muted">Selamat datang, <?= htmlspecialchars($adminName, ENT_QUOTES, 'UTF-8') ?>. Kelola produk, pesanan, dan testimoni secara cepat.</p>
        </div>
        <span class="badge bg-warning text-dark">Admin Panel</span>
    </div>

    <div class="row g-4">
        <?php foreach ($summary as $label => $value): ?>
            <div class="col-md-3">
                <div class="card p-4 shadow-sm">
                    <h5><?= htmlspecialchars($label) ?></h5>
                    <p class="display-6 mb-0"><?= intval($value) ?></p>
                </div>
            </div>
        <?php endforeach; ?>
    </div>

    <div class="row g-4 mt-4">
        <div class="col-md-6">
            <div class="card p-4 shadow-sm">
                <h4>Ringkasan Admin</h4>
                <p>Jumlah penjualan hari ini dan total pendapatan yang sudah tercatat.</p>
                <ul class="list-unstyled mb-0">
                    <li><strong>Total Penjualan:</strong> Rp <?= number_format(intval($totalSales['total'] ?? 0), 0, ',', '.') ?></li>
                    <li><strong>Pesanan Hari Ini:</strong> <?= intval($todayOrders['total'] ?? 0) ?></li>
                    <li><strong>Produk Aktif:</strong> <?= intval($summary['Produk']) ?></li>
                </ul>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card p-4 shadow-sm">
                <h4>Produk Terlaris</h4>
                <ul class="list-group list-group-flush">
                    <?php if ($popularProducts && $popularProducts->num_rows > 0): ?>
                        <?php while ($product = $popularProducts->fetch_assoc()): ?>
                            <li class="list-group-item d-flex justify-content-between align-items-center">
                                <span><?= htmlspecialchars($product['nama']) ?></span>
                                <span class="badge bg-warning text-dark">Terjual <?= intval($product['terjual']) ?></span>
                            </li>
                        <?php endwhile; ?>
                    <?php else: ?>
                        <li class="list-group-item">Belum ada data penjualan.</li>
                    <?php endif; ?>
                </ul>
            </div>
        </div>
    </div>

    <div class="row g-4 mt-2">
        <div class="col-12">
            <div class="card p-4 shadow-sm">
                <h4>Pesanan Terbaru</h4>
                <div class="table-responsive">
                    <table class="table table-hover align-middle mb-0">
                        <thead>
                            <tr>
                                <th>#</th>
                                <th>Nama Pelanggan</th>
                                <th>Total</th>
                                <th>Status</th>
                                <th>Tanggal</th>
                            </tr>
                        </thead>
                        <tbody>
                            <?php while ($order = $recentOrders->fetch_assoc()): ?>
                                <tr>
                                    <td><?= intval($order['id']) ?></td>
                                    <td><?= htmlspecialchars($order['customer_name']) ?></td>
                                    <td>Rp <?= number_format($order['total'], 0, ',', '.') ?></td>
                                    <td><span class="badge bg-info text-dark"><?= htmlspecialchars($order['status']) ?></span></td>
                                    <td><?= htmlspecialchars($order['tanggal']) ?></td>
                                </tr>
                            <?php endwhile; ?>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>
</div>

<footer class="py-4">
    <div class="container d-flex justify-content-between align-items-center">
        <p class="mb-0">Admin Sneakerid - Panel manajemen data.</p>
        <a href="../index.php" class="text-warning">Lihat Halaman Publik</a>
    </div>
</footer>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
