<?php
require_once 'config/database.php';

// Check if customer is logged in
if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$customer = $_SESSION['customer_user'];
$message = '';
$messageType = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $nama = trim($_POST['nama'] ?? '');
    $email = trim($_POST['email'] ?? '');
    $telepon = trim($_POST['telepon'] ?? '');
    $alamat = trim($_POST['alamat'] ?? '');

    if ($nama && $email) {
        $stmt = $conn->prepare('UPDATE users SET nama = ?, email = ?, telepon = ?, alamat = ? WHERE id = ?');
        $stmt->bind_param('ssssi', $nama, $email, $telepon, $alamat, $customer['id']);
        
        if ($stmt->execute()) {
            // Update session
            $_SESSION['customer_user']['nama'] = $nama;
            $_SESSION['customer_user']['email'] = $email;
            $_SESSION['customer_user']['telepon'] = $telepon;
            $_SESSION['customer_user']['alamat'] = $alamat;
            $customer = $_SESSION['customer_user'];
            
            $message = 'Profil berhasil diperbarui!';
            $messageType = 'success';
        } else {
            $message = 'Gagal memperbarui profil.';
            $messageType = 'danger';
        }
        $stmt->close();
    } else {
        $message = 'Nama dan email tidak boleh kosong.';
        $messageType = 'warning';
    }
}
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Profil Saya - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    
    <?php include 'includes/navbar.php'; ?>
    
    <main id="mainContent">
        <section class="page-hero" role="region" aria-labelledby="pageHeading">
            <div class="container">
                <h1 id="pageHeading" style="font-weight: 700; margin-bottom: 0.5rem;">Profil Saya</h1>
                <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Kelola informasi akun dan data pribadi Anda</p>
            </div>
        </section>

        <div class="container my-5">
            <div class="row justify-content-center">
                <div class="col-lg-6">
                    <div class="card shadow-lg p-4">
                        <h3 style="font-weight: 700; margin-bottom: 2rem;">Edit Profil</h3>
                        
                        <?php if ($message): ?>
                            <div class="alert alert-<?= htmlspecialchars($messageType, ENT_QUOTES, 'UTF-8') ?> alert-dismissible fade show" role="alert">
                                <?= htmlspecialchars($message, ENT_QUOTES, 'UTF-8') ?>
                                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                            </div>
                        <?php endif; ?>

                        <form method="post">
                            <div class="mb-3">
                                <label class="form-label" style="font-weight: 600;">Nama Lengkap</label>
                                <input type="text" name="nama" class="form-control" value="<?= htmlspecialchars($customer['nama'], ENT_QUOTES, 'UTF-8') ?>" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label" style="font-weight: 600;">Email</label>
                                <input type="email" name="email" class="form-control" value="<?= htmlspecialchars($customer['email'], ENT_QUOTES, 'UTF-8') ?>" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label" style="font-weight: 600;">Telepon</label>
                                <input type="text" name="telepon" class="form-control" value="<?= htmlspecialchars($customer['telepon'] ?: '', ENT_QUOTES, 'UTF-8') ?>">
                            </div>
                            <div class="mb-3">
                                <label class="form-label" style="font-weight: 600;">Alamat</label>
                                <textarea name="alamat" class="form-control" rows="3"><?= htmlspecialchars($customer['alamat'] ?: '', ENT_QUOTES, 'UTF-8') ?></textarea>
                            </div>
                            <div class="d-flex gap-2">
                                <button type="submit" class="btn btn-primary" style="font-weight: 700;">Simpan Perubahan</button>
                                <a href="dashboard.php" class="btn btn-outline-secondary">Batal</a>
                            </div>
                        </form>
                    </div>

                    <!-- Account Info -->
                    <div class="card shadow-lg p-4 mt-4">
                        <h4 style="font-weight: 700; margin-bottom: 1.5rem;">Informasi Akun</h4>
                        <div class="mb-3">
                            <label class="text-muted small">Username</label>
                            <p style="font-weight: 600;"><?= htmlspecialchars($customer['username'], ENT_QUOTES, 'UTF-8') ?></p>
                        </div>
                        <div class="mb-3">
                            <label class="text-muted small">Bergabung Sejak</label>
                            <p style="font-weight: 600;">2024</p>
                        </div>
                        <div class="d-grid">
                            <a href="logout.php" class="btn btn-outline-danger" style="font-weight: 700;">Logout</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>

    <footer style="background-color: var(--dark); color: var(--text-light); margin-top: 4rem; padding: 2rem 0;">
        <div class="container text-center" style="font-size: 0.85rem; color: var(--text-secondary);">
            <p>&copy; 2024 Sneakerid. Semua hak cipta dilindungi.</p>
        </div>
    </footer>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
    <script src="assets/js/scripts.js"></script>
</body>
</html>

