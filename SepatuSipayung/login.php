<?php
if (function_exists('ob_start')) {
    ob_start();
}
require_once 'config/database.php';

if (isCustomerLoggedIn()) {
    header('Location: dashboard.php');
    exit;
}

if (isAdminLoggedIn()) {
    header('Location: admin/dashboard.php');
    exit;
}

$error = '';
$usernameValue = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $usernameValue = trim($_POST['username'] ?? '');
    $password = trim($_POST['password'] ?? '');

    if (authenticateCustomer($usernameValue, $password)) {
        header('Location: dashboard.php');
        exit;
    }

    if (authenticateAdmin($usernameValue, $password)) {
        header('Location: admin/dashboard.php');
        exit;
    }

    $error = 'Username atau password salah.';
}
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Masuk - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    <?php include 'includes/navbar.php'; ?>
    <main id="mainContent">
        <div class="container py-5">
            <div class="row justify-content-center align-items-center min-vh-100">
                <div class="col-lg-5 col-md-7">
                    <div class="card shadow-lg border-0" style="border-radius: 1rem; overflow: hidden;">
                        <div class="card-body p-4 p-lg-5 form-card-light">
                            <div class="text-center mb-4">
                                <div class="rounded-circle bg-warning text-dark d-flex align-items-center justify-content-center mx-auto mb-3" style="width: 48px; height: 48px; font-size: 1.2rem;">👟</div>
                                <h2 class="mb-2 fw-bold">Masuk ke Akun</h2>
                                <p class="mb-0 opacity-75">Selamat datang kembali di Sneakerid</p>
                            </div>
                            <?php if ($error): ?>
                                <div class="alert alert-danger border-0 mb-3"><?= htmlspecialchars($error, ENT_QUOTES, 'UTF-8') ?></div>
                            <?php endif; ?>
                            <form method="post">
                                <div class="mb-3">
                                    <label class="form-label">Username</label>
                                    <input type="text" name="username" class="form-control form-control-lg" value="<?= htmlspecialchars($usernameValue, ENT_QUOTES, 'UTF-8') ?>" required>
                                </div>
                                <div class="mb-3">
                                    <label class="form-label">Password</label>
                                    <input type="password" name="password" class="form-control form-control-lg" required>
                                </div>
                                <button type="submit" class="btn btn-warning btn-lg w-100 fw-bold">Masuk</button>
                            </form>
                            <p class="mt-3 mb-0 text-center opacity-80">Belum punya akun? <a href="register.php" class="text-warning fw-bold">Daftar sekarang</a></p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</body>
</html>

