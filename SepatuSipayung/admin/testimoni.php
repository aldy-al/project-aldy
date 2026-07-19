<?php
require_once '../config/database.php';
if (!isAdminLoggedIn()) {
    header('Location: ../login.php');
    exit;
}

$flash = getFlash();

if ($_SERVER['REQUEST_METHOD'] === 'POST' && ($_POST['action'] ?? '') === 'delete_testimoni') {
    $id = intval($_POST['id'] ?? 0);
    if ($id > 0) {
        $stmt = $conn->prepare('DELETE FROM testimoni WHERE id = ?');
        $stmt->bind_param('i', $id);
        $stmt->execute();
        $stmt->close();
        setFlash('success', 'Testimoni berhasil dihapus.');
    } else {
        setFlash('danger', 'Data testimoni tidak valid.');
    }

    header('Location: testimoni.php');
    exit;
}

$testimonials = queryAll('SELECT * FROM testimoni ORDER BY created_at DESC');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Admin Testimoni - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="../assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
<nav class="navbar navbar-expand-lg navbar-dark bg-dark">
    <div class="container-fluid">
        <a class="navbar-brand" href="dashboard.php">Admin Testimoni</a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#adminNav4">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="adminNav4">
            <ul class="navbar-nav ms-auto">
                <li class="nav-item"><a class="nav-link" href="dashboard.php">Dashboard</a></li>
                <li class="nav-item"><a class="nav-link" href="produk.php">Produk</a></li>
                <li class="nav-item"><a class="nav-link" href="pesanan.php">Pesanan</a></li>
                <li class="nav-item"><a class="nav-link active" href="testimoni.php">Testimoni</a></li>
                <li class="nav-item"><a class="nav-link" href="../logout.php">Logout</a></li>
            </ul>
        </div>
    </div>
</nav>

<div class="container my-5">
    <h1>Kelola Testimoni</h1>
    <p class="text-white">Tinjau dan hapus ulasan pelanggan yang masuk.</p>

    <?php if ($flash): ?>
        <div class="alert alert-<?= htmlspecialchars($flash['type'], ENT_QUOTES, 'UTF-8') ?>"><?= htmlspecialchars($flash['message'], ENT_QUOTES, 'UTF-8') ?></div>
    <?php endif; ?>

    <div class="row g-4">
        <?php while ($review = $testimonials->fetch_assoc()): ?>
            <div class="col-md-6">
                <div class="card p-4 shadow-sm" style="background-color: #007bff;">
                    <div class="d-flex justify-content-between align-items-start gap-2">
                        <div>
                            <h5><?= htmlspecialchars($review['nama']) ?></h5>
                            <p class="small mb-1 text-white">Rating: <?= intval($review['rating']) ?> / 5</p>
                        </div>
                        <form method="post">
                            <input type="hidden" name="action" value="delete_testimoni">
                            <input type="hidden" name="id" value="<?= intval($review['id']) ?>">
                            <button type="submit" class="btn btn-sm btn-outline-light" onclick="return confirm('Hapus testimoni ini?')">Hapus</button>
                        </form>
                    </div>
                    <p><?= htmlspecialchars($review['ulasan']) ?></p>
                    <p class="text-white mb-0">Tanggal: <?= htmlspecialchars($review['created_at']) ?></p>
                </div>
            </div>
        <?php endwhile; ?>
    </div>
</div>

<footer class="py-4">
    <div class="container d-flex justify-content-between align-items-center">
        <p class="mb-0">Ulasan pelanggan membantu meningkatkan kepercayaan dan layanan kami.</p>
        <a href="dashboard.php" class="text-warning">Kembali ke Dashboard</a>
    </div>
</footer>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
