<?php
require_once 'config/database.php';

if (isCustomerLoggedIn()) {
    header('Location: dashboard.php');
    exit;
}

$message = '';
$messageType = '';

$usernameValue = '';
$namaValue = '';
$emailValue = '';
$teleponValue = '';
$alamatValue = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $usernameValue = trim($_POST['username'] ?? '');
    $namaValue = trim($_POST['nama'] ?? '');
    $emailValue = trim($_POST['email'] ?? '');
    $teleponValue = trim($_POST['telepon'] ?? '');
    $alamatValue = trim($_POST['alamat'] ?? '');

    $success = registerCustomer($_POST);
    if ($success) {
        $message = 'Pendaftaran berhasil. Silakan masuk.';
        $messageType = 'success';
    } else {
        $message = 'Pendaftaran gagal. Username mungkin sudah dipakai.';
        $messageType = 'danger';
    }
}
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Daftar - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    <?php include 'includes/navbar.php'; ?>
    <main id="mainContent">
        <div class="container py-5">
            <div class="row justify-content-center align-items-center min-vh-100">
                <div class="col-lg-7 col-md-9">
                    <div class="card shadow-lg border-0" style="border-radius: 1rem; overflow: hidden;">
                        <div class="card-body p-4 p-lg-5 form-card-light">
                    <div class="text-center mb-4">
                        <div class="rounded-circle bg-warning text-dark d-flex align-items-center justify-content-center mx-auto mb-3" style="width: 48px; height: 48px; font-size: 1.2rem;">📝</div>
                        <h2 class="mb-2 fw-bold">Daftar Akun</h2>
                        <p class="mb-0 opacity-75">Buat akun untuk belanja lebih cepat dan aman</p>
                    </div>
                    <?php if ($message): ?>
                        <div class="alert alert-<?= htmlspecialchars($messageType, ENT_QUOTES, 'UTF-8') ?> border-0 mb-3"><?= htmlspecialchars($message, ENT_QUOTES, 'UTF-8') ?></div>
                    <?php endif; ?>
                    <form method="post">
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label">Username</label>
                                <input type="text" name="username" class="form-control form-control-lg" value="<?= htmlspecialchars($usernameValue, ENT_QUOTES, 'UTF-8') ?>" required autocomplete="username">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Password</label>
                                <input type="password" name="password" class="form-control form-control-lg" required autocomplete="new-password">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Nama Lengkap</label>
                                <input type="text" name="nama" class="form-control form-control-lg" value="<?= htmlspecialchars($namaValue, ENT_QUOTES, 'UTF-8') ?>" required autocomplete="name">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Email</label>
                                <input type="email" name="email" class="form-control form-control-lg" value="<?= htmlspecialchars($emailValue, ENT_QUOTES, 'UTF-8') ?>" required autocomplete="email">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Telepon</label>
                                <input type="text" name="telepon" class="form-control form-control-lg" value="<?= htmlspecialchars($teleponValue, ENT_QUOTES, 'UTF-8') ?>" autocomplete="tel">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Alamat</label>
                                <input type="text" name="alamat" class="form-control form-control-lg" value="<?= htmlspecialchars($alamatValue, ENT_QUOTES, 'UTF-8') ?>" autocomplete="street-address">
                            </div>
                        </div>
                        <button type="submit" class="btn btn-warning btn-lg w-100 mt-4 fw-bold">Daftar</button>
                    </form>
                    <p class="mt-3 mb-0 text-center opacity-80">Sudah punya akun? <a href="login.php" class="text-warning fw-bold">Masuk di sini</a></p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</body>
</html>

