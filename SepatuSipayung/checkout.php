<?php
require_once 'config/database.php';

// Check if customer is logged in
if (!isCustomerLoggedIn()) {
    header('Location: login.php');
    exit;
}

$cart = isset($_SESSION['cart']) ? $_SESSION['cart'] : [];
$orderSuccess = false;
$orderMessage = '';
$orderTotal = 0;
$items = [];
$customerName = $_SESSION['customer_user']['nama'] ?? '';
$customerEmail = $_SESSION['customer_user']['email'] ?? '';
$customerPhone = $_SESSION['customer_user']['telepon'] ?? '';
$customerAddress = $_SESSION['customer_user']['alamat'] ?? '';
if ($cart) {
    $ids = implode(',', array_map('intval', array_keys($cart)));
    $result = queryAll("SELECT * FROM produk WHERE id IN ($ids)");
    while ($row = $result->fetch_assoc()) {
        $row['quantity'] = $cart[$row['id']];
        $row['subTotal'] = $row['quantity'] * $row['harga'];
        $orderTotal += $row['subTotal'];
        $items[] = $row;
    }
}

if ($_SERVER['REQUEST_METHOD'] === 'POST' && !empty($items)) {
    $name = sanitize($_POST['customer_name']);
    $email = sanitize($_POST['customer_email']);
    $phone = sanitize($_POST['customer_phone']);
    $address = sanitize($_POST['customer_address']);
    $total = $orderTotal;
    $paymentProofPath = uploadPaymentProof($_FILES['payment_proof'] ?? []);
    $paymentStatus = $paymentProofPath ? 'Menunggu Konfirmasi' : 'Belum Bayar';

    $conn->begin_transaction();

    try {
        $stmt = $conn->prepare('INSERT INTO pesanan (customer_name, customer_email, customer_phone, customer_address, total, status, payment_status, payment_proof, tanggal) VALUES (?, ?, ?, ?, ?, ?, ?, ?, NOW())');
        $status = 'Diproses';
        $stmt->bind_param('ssssssss', $name, $email, $phone, $address, $total, $status, $paymentStatus, $paymentProofPath);
        if (!$stmt->execute()) {
            throw new Exception('Gagal menyimpan pesanan.');
        }

        $orderId = $stmt->insert_id;
        $stmt->close();

        foreach ($items as $item) {
            $productId = intval($item['id']);
            $quantity = intval($item['quantity']);
            $subtotal = intval($item['harga']) * $quantity;

            $detailStmt = $conn->prepare('INSERT INTO detail_pesanan (id_pesanan, id_produk, qty, subtotal) VALUES (?, ?, ?, ?)');
            $detailStmt->bind_param('iiii', $orderId, $productId, $quantity, $subtotal);
            if (!$detailStmt->execute()) {
                throw new Exception('Gagal menyimpan detail pesanan.');
            }
            $detailStmt->close();
        }

        $conn->commit();
        $_SESSION['cart'] = [];
        $orderSuccess = true;
        $orderMessage = $paymentProofPath
            ? 'Pesanan Anda telah diterima. Bukti pembayaran berhasil diunggah dan menunggu konfirmasi.'
            : 'Pesanan Anda telah diterima. Kami akan menghubungi Anda segera.';
    } catch (Exception $e) {
        $conn->rollback();
        $orderMessage = 'Terjadi kesalahan saat memroses pesanan. Silakan coba lagi.';
    }
}
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Sneakerid - Checkout</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    
    <?php include 'includes/navbar.php'; ?>

    <main id="mainContent">
    <div class="container my-5">
    <div class="mb-5">
        <span class="section-title">Checkout</span>
        <h1 style="font-weight: 700; margin-bottom: 0.5rem;">Checkout</h1>
        <p style="color: var(--text-secondary); font-size: 1.1rem;">Lengkapi data pengiriman dan kirim pesanan Anda dengan cepat dan aman.</p>
    </div>
    <div class="row g-4 mb-4">
        <div class="col-md-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body">
                    <h6 class="fw-bold mb-1">📦 Pengiriman Cepat</h6>
                    <p class="mb-0 text-muted small">Pesanan Anda dikemas rapih dan dikirim sesuai estimasi.</p>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body">
                    <h6 class="fw-bold mb-1">💳 Pembayaran Aman</h6>
                    <p class="mb-0 text-muted small">Unggah bukti pembayaran dan pantau status pesanan Anda.</p>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body">
                    <h6 class="fw-bold mb-1">⚠️ Garansi</h6>
                    <p class="mb-0 text-muted small">Layanan pelanggan siap membantu jika ada kendala setelah pesan.</p>
                </div>
            </div>
        </div>
    </div>
    <div class="row g-4">
        <div class="col-lg-5">
            <div class="card p-5 shadow-lg">
                <h2 style="font-weight: 700; margin-bottom: 1.5rem;">🔍 Ringkasan Pesanan</h2>
                <?php if (empty($items)): ?>
                    <div class="card p-4" style="background: rgba(239, 68, 68, 0.1); border: 1px solid rgba(239, 68, 68, 0.25);">
                        <p style="color: var(--text-secondary); margin-bottom: 0;">Keranjang Anda kosong. <a href="koleksi.php" style="color: var(--accent); font-weight: 600;">Lanjut belanja →</a></p>
                    </div>
                <?php else: ?>
                    <div style="max-height: 300px; overflow-y: auto; margin-bottom: 2rem;">
                        <?php foreach ($items as $item): ?>
                            <div style="display: flex; justify-content: space-between; padding: 1rem; border-bottom: 1px solid rgba(74, 144, 226, 0.1);">
                                <div>
                                    <p style="font-weight: 600; margin-bottom: 0.2rem; color: var(--text);"><?= htmlspecialchars($item['nama']) ?></p>
                                    <p style="font-size: 0.85rem; color: var(--text-muted); margin-bottom: 0;">Qty: <?= intval($item['quantity']) ?></p>
                                </div>
                                <p style="font-weight: 700; color: var(--accent);">Rp <?= number_format($item['subTotal'], 0, ',', '.') ?></p>
                            </div>
                        <?php endforeach; ?>
                    </div>
                    <div style="background: rgba(74, 144, 226, 0.08); padding: 1rem; border-radius: 0.8rem; border: 1px solid rgba(74, 144, 226, 0.15);">
                        <p style="color: var(--text-muted); margin-bottom: 0.3rem;">Total Harga</p>
                        <h2 style="color: var(--accent); font-weight: 700; margin-bottom: 0;">Rp <?= number_format($orderTotal, 0, ',', '.') ?></h2>
                    </div>
                    <div class="alert alert-info mt-4" role="alert" style="margin-bottom: 0;">
                        <strong>💡 Tips:</strong> Pastikan alamat dan nomor telepon sudah benar sebelum mengirimkan pesanan.
                    </div>
                <?php endif; ?>
            </div>
        </div>
        <div class="col-lg-7">
            <div class="card p-5 shadow-lg">
                <h2 style="font-weight: 700; margin-bottom: 1.5rem;">Informasi Pengiriman</h2>
                <?php if ($orderSuccess): ?>
                    <div class="alert alert-success" role="alert">
                        <h4 style="font-weight: 700; margin-bottom: 0.5rem;">✓ Pesanan Berhasil!</h4>
                        <p style="margin-bottom: 0;"><?= htmlspecialchars($orderMessage) ?></p>
                    </div>
                <?php elseif ($orderMessage): ?>
                    <div class="alert alert-danger" role="alert">
                        <strong>⚠️ Error:</strong> <?= htmlspecialchars($orderMessage) ?>
                    </div>
                <?php endif; ?>
                <form method="post" enctype="multipart/form-data" novalidate>
                    <div class="mb-4">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Nama Lengkap</label>
                        <input type="text" name="customer_name" class="form-control" placeholder="Masukkan nama lengkap Anda" value="<?= htmlspecialchars($customerName, ENT_QUOTES, 'UTF-8') ?>" required>
                    </div>
                    <div class="mb-4">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Email</label>
                        <input type="email" name="customer_email" class="form-control" placeholder="nama@email.com" value="<?= htmlspecialchars($customerEmail, ENT_QUOTES, 'UTF-8') ?>" required>
                    </div>
                    <div class="mb-4">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Nomor Telepon</label>
                        <input type="text" name="customer_phone" class="form-control" placeholder="0812-3456-7890" value="<?= htmlspecialchars($customerPhone, ENT_QUOTES, 'UTF-8') ?>" required>
                    </div>
                    <div class="mb-4">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Alamat Lengkap</label>
                        <textarea name="customer_address" class="form-control" rows="5" placeholder="Jalan, nomor rumah, kelurahan, kecamatan, kota, provinsi, kode pos" required><?= htmlspecialchars($customerAddress, ENT_QUOTES, 'UTF-8') ?></textarea>
                    </div>
                    <div class="mb-5">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Bukti Pembayaran</label>
                        <input type="file" name="payment_proof" class="form-control" accept=".jpg,.jpeg,.png,.pdf">
                        <div class="form-text">Unggah bukti transfer jika Anda sudah melakukan pembayaran. Format yang diterima: JPG, PNG, PDF.</div>
                    </div>
                    <button type="submit" class="btn btn-primary btn-lg w-100" style="font-weight: 700; padding: 0.75rem;" <?= empty($items) ? 'disabled' : '' ?>>✓ Kirim Pesanan</button>
                    <?php if (empty($items)): ?>
                        <p style="text-align: center; color: var(--text-muted); margin-top: 1rem; font-size: 0.9rem;">Tambahkan produk ke keranjang untuk checkout</p>
                    <?php endif; ?>
                </form>
            </div>
        </div>
    </div>
</div>
</main>

<footer class="py-5" role="contentinfo">
    <div class="container">
        <div class="row g-4">
            <div class="col-md-6">
                <p style="margin-bottom: 0; color: var(--text-muted);">Checkout aman dengan sistem pembayaran terpercaya dan pengiriman cepat ke seluruh Indonesia.</p>
            </div>
            <div class="col-md-6 text-md-end">
                <a href="keranjang.php" style="font-weight: 600; margin-right: 1rem;">← Kembali ke Keranjang</a>
                <a href="index.php" style="font-weight: 600;">Beranda</a>
            </div>
        </div>
    </div>
</footer>

<button id="backToTop" class="btn btn-warning rounded-circle" onclick="scrollToTop()" title="Kembali ke atas">&uarr;</button>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="assets/js/scripts.js"></script>
</body>
</html>
