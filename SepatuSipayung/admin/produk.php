<?php
require_once '../config/database.php';
if (!isAdminLoggedIn()) {
    header('Location: ../login.php');
    exit;
}

$flash = getFlash();
$products = queryAll('SELECT p.*, k.nama AS kategori FROM produk p LEFT JOIN kategori k ON p.kategori_id = k.id ORDER BY p.id DESC');
$categories = queryAll('SELECT * FROM kategori ORDER BY id');
$editingProduct = null;

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $action = $_POST['action'] ?? 'save';

    if ($action === 'delete' && !empty($_POST['id'])) {
        $id = intval($_POST['id']);
        $stmt = $conn->prepare('DELETE FROM produk WHERE id = ?');
        $stmt->bind_param('i', $id);
        $stmt->execute();
        $stmt->close();
        setFlash('success', 'Produk berhasil dihapus.');
        header('Location: produk.php');
        exit;
    }

    $id = intval($_POST['id'] ?? 0);
    $kategoriId = intval($_POST['kategori_id'] ?? 0);
    $nama = trim($_POST['nama'] ?? '');
    $deskripsi = trim($_POST['deskripsi'] ?? '');
    $harga = intval($_POST['harga'] ?? 0);
    $stok = intval($_POST['stok'] ?? 0);
    $bahan = trim($_POST['bahan'] ?? '');
    $warna = trim($_POST['warna'] ?? '');
    $gambar = trim($_POST['gambar'] ?? '');
    $uploadedImage = '';

    if (isset($_FILES['gambar_file']) && $_FILES['gambar_file']['error'] !== UPLOAD_ERR_NO_FILE) {
        $uploadedImage = uploadProductImage($_FILES['gambar_file']);
    }

    if ($uploadedImage !== '') {
        $gambar = $uploadedImage;
    } elseif ($id > 0 && $gambar === '') {
        $existingProduct = getProductById($id);
        $gambar = $existingProduct['gambar'] ?? '';
    }

    if ($kategoriId <= 0 || $nama === '' || $deskripsi === '' || $harga <= 0 || $stok < 0 || $bahan === '' || $warna === '') {
        setFlash('danger', 'Semua field wajib diisi dengan benar.');
        header('Location: produk.php');
        exit;
    }

    if ($gambar === '') {
        $gambar = 'assets/images/default-product.jpg';
    }

    if ($id > 0) {
        $stmt = $conn->prepare('UPDATE produk SET kategori_id = ?, nama = ?, deskripsi = ?, harga = ?, stok = ?, bahan = ?, warna = ?, gambar = ? WHERE id = ?');
        $stmt->bind_param('issiisssi', $kategoriId, $nama, $deskripsi, $harga, $stok, $bahan, $warna, $gambar, $id);
        $stmt->execute();
        $stmt->close();
        setFlash('success', 'Produk berhasil diperbarui.');
    } else {
        $stmt = $conn->prepare('INSERT INTO produk (kategori_id, nama, deskripsi, harga, stok, bahan, warna, gambar) VALUES (?, ?, ?, ?, ?, ?, ?, ?)');
        $stmt->bind_param('issiisss', $kategoriId, $nama, $deskripsi, $harga, $stok, $bahan, $warna, $gambar);
        $stmt->execute();
        $stmt->close();
        setFlash('success', 'Produk baru berhasil ditambahkan.');
    }

    header('Location: produk.php');
    exit;
}

if (!empty($_GET['edit_id'])) {
    $editingProduct = getProductById($_GET['edit_id']);
}
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Admin Produk - Sneakerid</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="../assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
<nav class="navbar navbar-expand-lg navbar-dark bg-dark">
    <div class="container-fluid">
        <a class="navbar-brand" href="dashboard.php">Admin Produk</a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#adminNav2">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="adminNav2">
            <ul class="navbar-nav ms-auto">
                <li class="nav-item"><a class="nav-link" href="dashboard.php">Dashboard</a></li>
                <li class="nav-item"><a class="nav-link active" href="produk.php">Produk</a></li>
                <li class="nav-item"><a class="nav-link" href="pesanan.php">Pesanan</a></li>
                <li class="nav-item"><a class="nav-link" href="testimoni.php">Testimoni</a></li>
                <li class="nav-item"><a class="nav-link" href="../logout.php">Logout</a></li>
            </ul>
        </div>
    </div>
</nav>

<div class="container my-5">
    <h1>Kelola Produk</h1>
    <p class="text-white">Tambah, ubah, dan hapus produk dari toko.</p>

    <?php if ($flash): ?>
        <div class="alert alert-<?= htmlspecialchars($flash['type'], ENT_QUOTES, 'UTF-8') ?>"><?= htmlspecialchars($flash['message'], ENT_QUOTES, 'UTF-8') ?></div>
    <?php endif; ?>

    <div class="card p-4 shadow-sm mb-4">
        <h4 class="mb-3"><?= $editingProduct ? 'Ubah Produk' : 'Tambah Produk Baru' ?></h4>
        <form method="post" enctype="multipart/form-data">
            <input type="hidden" name="id" value="<?= intval($editingProduct['id'] ?? 0) ?>">
            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label">Nama Produk</label>
                    <input type="text" name="nama" class="form-control" value="<?= htmlspecialchars($editingProduct['nama'] ?? '', ENT_QUOTES, 'UTF-8') ?>" required>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Kategori</label>
                    <select name="kategori_id" class="form-select" required>
                        <option value="">Pilih kategori</option>
                        <?php while ($category = $categories->fetch_assoc()): ?>
                            <option value="<?= intval($category['id']) ?>" <?= (!empty($editingProduct['kategori_id']) && intval($editingProduct['kategori_id']) === intval($category['id'])) ? 'selected' : '' ?>><?= htmlspecialchars($category['nama'], ENT_QUOTES, 'UTF-8') ?></option>
                        <?php endwhile; ?>
                    </select>
                </div>
                <div class="col-md-12">
                    <label class="form-label">Deskripsi</label>
                    <textarea name="deskripsi" class="form-control" rows="3" required><?= htmlspecialchars($editingProduct['deskripsi'] ?? '', ENT_QUOTES, 'UTF-8') ?></textarea>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Harga</label>
                    <input type="number" name="harga" class="form-control" value="<?= intval($editingProduct['harga'] ?? 0) ?>" min="1" required>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Stok</label>
                    <input type="number" name="stok" class="form-control" value="<?= intval($editingProduct['stok'] ?? 0) ?>" min="0" required>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Bahan</label>
                    <input type="text" name="bahan" class="form-control" value="<?= htmlspecialchars($editingProduct['bahan'] ?? '', ENT_QUOTES, 'UTF-8') ?>" required>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Warna</label>
                    <input type="text" name="warna" class="form-control" value="<?= htmlspecialchars($editingProduct['warna'] ?? '', ENT_QUOTES, 'UTF-8') ?>" required>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Gambar Produk</label>
                    <?php if (!empty($editingProduct['gambar'])): ?>
                        <div class="mb-2">
                            <img src="../<?= htmlspecialchars($editingProduct['gambar'], ENT_QUOTES, 'UTF-8') ?>" alt="Preview gambar produk" class="img-fluid rounded" style="max-height: 180px; object-fit: cover;">
                        </div>
                    <?php endif; ?>
                    <input type="file" name="gambar_file" class="form-control" accept=".jpg,.jpeg,.png">
                    <div class="form-text">Upload file JPG/PNG. Kosongkan jika tidak ingin mengubah gambar.</div>
                </div>
            </div>
            <div class="mt-3 d-flex gap-2">
                <button type="submit" class="btn btn-warning">Simpan Produk</button>
                <?php if ($editingProduct): ?>
                    <a href="produk.php" class="btn btn-outline-light">Batal</a>
                <?php endif; ?>
            </div>
        </form>
    </div>

    <div class="card p-4 shadow-sm mb-4">
        <div class="row mb-3 align-items-center">
            <div class="col-12 col-md-6">
                <h4 class="mb-3 mb-md-0">Daftar Produk</h4>
            </div>
        </div>
        <div class="table-responsive">
            <table class="table table-dark table-striped align-middle">
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Nama</th>
                        <th>Kategori</th>
                        <th>Harga</th>
                        <th>Stok</th>
                        <th>Aksi</th>
                    </tr>
                </thead>
                <tbody>
                    <?php while ($product = $products->fetch_assoc()): ?>
                        <tr>
                            <td><?= intval($product['id']) ?></td>
                            <td><?= htmlspecialchars($product['nama']) ?></td>
                            <td><?= htmlspecialchars($product['kategori']) ?></td>
                            <td>Rp <?= number_format($product['harga'], 0, ',', '.') ?></td>
                            <td><?= intval($product['stok']) ?></td>
                            <td>
                                <div class="d-flex gap-2 flex-wrap">
                                    <a href="../detail-produk.php?id=<?= intval($product['id']) ?>" class="btn btn-sm btn-outline-light">Lihat</a>
                                    <a href="produk.php?edit_id=<?= intval($product['id']) ?>" class="btn btn-sm btn-outline-warning">Ubah</a>
                                    <form method="post" class="d-inline">
                                        <input type="hidden" name="action" value="delete">
                                        <input type="hidden" name="id" value="<?= intval($product['id']) ?>">
                                        <button type="submit" class="btn btn-sm btn-outline-danger" onclick="return confirm('Hapus produk ini?')">Hapus</button>
                                    </form>
                                </div>
                            </td>
                        </tr>
                    <?php endwhile; ?>
                </tbody>
            </table>
        </div>
    </div>
</div>

<footer class="py-4">
    <div class="container d-flex justify-content-between align-items-center">
        <p class="mb-0">Halaman manajemen produk untuk admin Sneakerid.</p>
        <a href="dashboard.php" class="text-warning">Kembali ke Dashboard</a>
    </div>
</footer>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
