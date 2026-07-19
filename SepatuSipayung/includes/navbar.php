<?php
/**
 * Navbar yang dinamis berdasarkan status login
 * Include file ini di setiap halaman dengan: <?php include 'includes/navbar.php'; ?>
 */
$isCustomerLoggedIn = !empty($_SESSION['customer_logged_in']) && $_SESSION['customer_logged_in'] === true;
$isAdminLoggedIn = !empty($_SESSION['admin_logged_in']) && $_SESSION['admin_logged_in'] === true;
$customerName = $isCustomerLoggedIn && !empty($_SESSION['customer_user']['nama']) ? htmlspecialchars($_SESSION['customer_user']['nama'], ENT_QUOTES, 'UTF-8') : 'Pelanggan';
?>
<nav class="navbar navbar-expand-lg navbar-dark bg-dark sticky-top">
    <div class="container" role="navigation" aria-label="Main navigation">
        <a class="navbar-brand d-flex align-items-center" href="<?= $isCustomerLoggedIn ? 'dashboard.php' : 'index.php' ?>">
            <img src="assets/images/logosneakerid.png" alt="Logo Sneakerid" width="36" height="36" class="me-2 rounded-circle" style="object-fit: cover;">
            <span>Sneakerid</span>
        </a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#mainNav">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="mainNav">
            <ul class="navbar-nav ms-auto">
                <?php if ($isCustomerLoggedIn): ?>
                    <!-- Menu untuk Customer yang sudah login -->
                    <li class="nav-item"><a class="nav-link" href="dashboard.php">Dashboard</a></li>
                    <li class="nav-item"><a class="nav-link" href="index.php">Beranda</a></li>
                    <li class="nav-item"><a class="nav-link" href="profile.php">Profil Toko</a></li>
                    <li class="nav-item"><a class="nav-link" href="koleksi.php">Koleksi Sepatu</a></li>
                    <li class="nav-item"><a class="nav-link" href="keranjang.php">Keranjang</a></li>
                    <li class="nav-item"><a class="nav-link" href="checkout.php">Checkout</a></li>
                    <li class="nav-item"><a class="nav-link" href="kontak.php">Kontak Kami</a></li>
                    <li class="nav-item dropdown">
                        <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown">
                            👤 <?= htmlspecialchars($_SESSION['customer_user']['nama']) ?>
                        </a>
                        <ul class="dropdown-menu dropdown-menu-dark">
                            <li><a class="dropdown-item" href="customer-profile.php">Profile Saya</a></li>
                            <li><hr class="dropdown-divider"></li>
                            <li><a class="dropdown-item" href="logout.php">Logout</a></li>
                        </ul>
                    </li>
                <?php elseif ($isAdminLoggedIn): ?>
                    <!-- Menu untuk Admin yang sudah login -->
                    <li class="nav-item"><a class="nav-link" href="admin/dashboard.php">Admin Dashboard</a></li>
                    <li class="nav-item"><a class="nav-link" href="logout.php">Logout</a></li>
                <?php else: ?>
                    <!-- Menu untuk Publik (belum login) -->
                    <li class="nav-item"><a class="nav-link" href="index.php">Beranda</a></li>
                    <li class="nav-item"><a class="nav-link" href="profile.php">Profil Toko</a></li>
                    <li class="nav-item"><a class="nav-link" href="koleksi.php">Koleksi Sepatu</a></li>
                    <li class="nav-item"><a class="nav-link" href="login.php">Masuk</a></li>
                    <li class="nav-item"><a class="nav-link btn btn-primary text-white ms-2" href="register.php">Daftar</a></li>
                <?php endif; ?>
            </ul>
        </div>
    </div>
</nav>

