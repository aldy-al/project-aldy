<?php
require_once 'config/database.php';

if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$message = '';
$messageType = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $nama = trim($_POST['nama'] ?? '');
    $ulasan = trim($_POST['ulasan'] ?? '');
    $rating = intval($_POST['rating'] ?? 5);

    if ($nama !== '' && $ulasan !== '') {
        $stmt = $conn->prepare('INSERT INTO testimoni (nama, ulasan, rating, created_at) VALUES (?, ?, ?, NOW())');
        $stmt->bind_param('ssi', $nama, $ulasan, $rating);
        $stmt->execute();
        $stmt->close();
        $message = 'Testimoni berhasil dikirim.';
        $messageType = 'success';
    } else {
        $message = 'Nama dan ulasan wajib diisi.';
        $messageType = 'warning';
    }
}

$testimonials = queryAll('SELECT * FROM testimoni ORDER BY created_at DESC LIMIT 10');
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Testimoni - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <?php include 'includes/navbar.php'; ?>
    <main id="mainContent">
        <section class="page-hero">
            <div class="container">
                <h1 style="font-weight: 700; margin-bottom: 0.5rem;">Testimoni Pelanggan</h1>
                <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Bagikan pengalaman Anda setelah berbelanja.</p>
            </div>
        </section>

        <div class="container my-5">
            <?php if ($message): ?>
                <div class="alert alert-<?= htmlspecialchars($messageType, ENT_QUOTES, 'UTF-8') ?>"><?= htmlspecialchars($message, ENT_QUOTES, 'UTF-8') ?></div>
            <?php endif; ?>

            <div class="row g-4">
                <div class="col-lg-5">
                    <div class="card shadow-lg p-4">
                        <h4 class="mb-3">Tulis Testimoni</h4>
                        <form method="post">
                            <div class="mb-3">
                                <label class="form-label">Nama</label>
                                <input type="text" name="nama" class="form-control" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Rating</label>
                                <select name="rating" class="form-select">
                                    <option value="5">â­â­â­â­â­</option>
                                    <option value="4">â­â­â­â­â˜†</option>
                                    <option value="3">â­â­â­â˜†â˜†</option>
                                    <option value="2">â­â­â˜†â˜†â˜†</option>
                                    <option value="1">â­â˜†â˜†â˜†â˜†</option>
                                </select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Ulasan</label>
                                <textarea name="ulasan" class="form-control" rows="4" required></textarea>
                            </div>
                            <button type="submit" class="btn btn-primary">Kirim Testimoni</button>
                        </form>
                    </div>
                </div>
                <div class="col-lg-7">
                    <div class="card shadow-lg p-4">
                        <h4 class="mb-3">Ulasan Pelanggan</h4>
                        <div class="d-grid gap-3">
                            <?php if ($testimonials && $testimonials->num_rows > 0): ?>
                                <?php while ($item = $testimonials->fetch_assoc()): ?>
                                    <div class="border rounded p-3">
                                        <div class="d-flex justify-content-between align-items-center">
                                            <strong><?= htmlspecialchars($item['nama']) ?></strong>
                                            <span class="text-warning"><?= str_repeat('â˜…', intval($item['rating'])) ?></span>
                                        </div>
                                        <p class="mt-2 mb-0"><?= htmlspecialchars($item['ulasan']) ?></p>
                                    </div>
                                <?php endwhile; ?>
                            <?php else: ?>
                                <p class="text-muted">Belum ada testimoni.</p>
                            <?php endif; ?>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</body>
</html>

