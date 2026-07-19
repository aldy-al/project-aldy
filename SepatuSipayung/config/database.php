<?php
$sessionSavePath = __DIR__ . '/../tmp';
if (!is_dir($sessionSavePath) && !mkdir($sessionSavePath, 0777, true) && !is_dir($sessionSavePath)) {
    $sessionSavePath = sys_get_temp_dir();
}

if (function_exists('ob_start') && !ob_get_level()) {
    ob_start();
}

$secureCookie = !empty($_SERVER['HTTPS']) && $_SERVER['HTTPS'] !== 'off';

session_save_path($sessionSavePath);

$cookieSettings = [
    'lifetime' => 0,
    'path' => '/',
    'secure' => $secureCookie,
    'httponly' => true,
    'samesite' => 'Lax',
];

if (PHP_VERSION_ID >= 70300) {
    session_set_cookie_params($cookieSettings);
} else {
    session_set_cookie_params(
        $cookieSettings['lifetime'],
        $cookieSettings['path'],
        ini_get('session.cookie_domain') ?: '',
        $cookieSettings['secure'],
        $cookieSettings['httponly']
    );
}

if (!headers_sent()) {
    ini_set('session.use_only_cookies', 1);
    if ($secureCookie) {
        ini_set('session.cookie_secure', 1);
    }
}

define('APP_DEBUG', !empty($_GET['debug']) || getenv('APP_DEBUG') === '1');
if (APP_DEBUG) {
    ini_set('display_errors', 1);
    ini_set('display_startup_errors', 1);
    error_reporting(E_ALL);
} else {
    ini_set('display_errors', 0);
}

if (session_status() === PHP_SESSION_NONE) {
    if (!session_start()) {
        error_log('Session gagal dimulai.');
    }
}

if (!headers_sent()) {
    // Disable caching so pages requiring login cannot be accessed after logout via browser back button.
    header('Cache-Control: no-store, no-cache, must-revalidate, max-age=0');
    header('Cache-Control: post-check=0, pre-check=0', false);
    header('Pragma: no-cache');
    header('Expires: 0');
}

$host = getenv('DB_HOST') ?: '127.0.0.1';
$user = getenv('DB_USER') ?: 'root';
$pass = getenv('DB_PASS') ?: '';
$db = getenv('DB_NAME') ?: 'sepatusipayung';

// NOTE: Set DB_HOST, DB_USER, DB_PASS, DB_NAME as environment variables on your
// hosting provider (e.g. bersama.cloud) instead of hardcoding credentials here.
// Hardcoded production credentials were removed before publishing this repo.

mysqli_report(MYSQLI_REPORT_ERROR | MYSQLI_REPORT_STRICT);
try {
    $conn = new mysqli($host, $user, $pass, $db);
    $conn->set_charset('utf8mb4');
} catch (mysqli_sql_exception $e) {
    error_log('DB connection error: ' . $e->getMessage());
    die('Koneksi ke database gagal. Periksa pengaturan hosting dan kredensial database.');
}

$uploadDir = __DIR__ . '/../uploads/payment-proof';
$productUploadDir = __DIR__ . '/../uploads/products';

if (!is_dir($uploadDir)) {
    mkdir($uploadDir, 0777, true);
}

if (!is_dir($productUploadDir)) {
    mkdir($productUploadDir, 0777, true);
}

ensureDatabaseStructure();

function ensureDatabaseStructure() {
    global $conn;

    $conn->query("CREATE TABLE IF NOT EXISTS users (
        id INT AUTO_INCREMENT PRIMARY KEY,
        username VARCHAR(50) NOT NULL UNIQUE,
        password VARCHAR(255) NOT NULL,
        role ENUM('admin','customer') NOT NULL DEFAULT 'customer',
        nama VARCHAR(100) NOT NULL,
        email VARCHAR(100) NULL,
        telepon VARCHAR(30) NULL,
        alamat TEXT NULL,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    $conn->query("CREATE TABLE IF NOT EXISTS kategori (
        id INT AUTO_INCREMENT PRIMARY KEY,
        nama VARCHAR(100) NOT NULL,
        deskripsi TEXT NULL
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    $conn->query("CREATE TABLE IF NOT EXISTS produk (
        id INT AUTO_INCREMENT PRIMARY KEY,
        kategori_id INT NOT NULL,
        nama VARCHAR(150) NOT NULL,
        deskripsi TEXT NOT NULL,
        harga INT NOT NULL,
        stok INT NOT NULL,
        bahan VARCHAR(100) NOT NULL,
        warna VARCHAR(100) NOT NULL,
        gambar VARCHAR(255) NOT NULL,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
        FOREIGN KEY (kategori_id) REFERENCES kategori(id) ON DELETE CASCADE
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    $conn->query("CREATE TABLE IF NOT EXISTS keranjang (
        id INT AUTO_INCREMENT PRIMARY KEY,
        user_id INT NULL,
        produk_id INT NOT NULL,
        quantity INT NOT NULL DEFAULT 1,
        added_at DATETIME DEFAULT CURRENT_TIMESTAMP,
        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL,
        FOREIGN KEY (produk_id) REFERENCES produk(id) ON DELETE CASCADE
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    $conn->query("CREATE TABLE IF NOT EXISTS pesanan (
        id INT AUTO_INCREMENT PRIMARY KEY,
        customer_name VARCHAR(150) NOT NULL,
        customer_email VARCHAR(150) NOT NULL,
        customer_phone VARCHAR(50) NOT NULL,
        customer_address TEXT NOT NULL,
        total INT NOT NULL,
        status VARCHAR(50) NOT NULL DEFAULT 'Diproses',
        payment_status VARCHAR(30) NOT NULL DEFAULT 'Belum Bayar',
        payment_proof VARCHAR(255) NULL,
        tanggal DATETIME DEFAULT CURRENT_TIMESTAMP
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    $conn->query("CREATE TABLE IF NOT EXISTS testimoni (
        id INT AUTO_INCREMENT PRIMARY KEY,
        nama VARCHAR(100) NOT NULL,
        ulasan TEXT NOT NULL,
        rating TINYINT NOT NULL DEFAULT 5,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    $conn->query("CREATE TABLE IF NOT EXISTS wishlist (
        id INT AUTO_INCREMENT PRIMARY KEY,
        user_id INT NOT NULL,
        product_id INT NOT NULL,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
        UNIQUE KEY unique_wishlist (user_id, product_id),
        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
        FOREIGN KEY (product_id) REFERENCES produk(id) ON DELETE CASCADE
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    $conn->query("CREATE TABLE IF NOT EXISTS detail_pesanan (
        id INT AUTO_INCREMENT PRIMARY KEY,
        id_pesanan INT NOT NULL,
        id_produk INT NOT NULL,
        qty INT NOT NULL DEFAULT 1,
        subtotal INT NOT NULL,
        FOREIGN KEY (id_pesanan) REFERENCES pesanan(id) ON DELETE CASCADE,
        FOREIGN KEY (id_produk) REFERENCES produk(id) ON DELETE CASCADE
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

    ensureDefaultAccounts();
    ensureDefaultCategories();
}

function ensureDefaultAccounts() {
    global $conn;
    $result = $conn->query("SELECT COUNT(*) AS total FROM users WHERE role = 'admin'");
    $row = $result ? $result->fetch_assoc() : null;
    if (!$row || intval($row['total']) === 0) {
        $passwordHash = password_hash('admin123', PASSWORD_DEFAULT);
        $stmt = $conn->prepare('INSERT INTO users (username, password, role, nama, email, telepon, alamat) VALUES (?, ?, ?, ?, ?, ?, ?)');
        $role = 'admin';
        $username = 'admin';
        $nama = 'Administrator';
        $email = 'admin@sepatusipayung.com';
        $telepon = '081234567890';
        $alamat = 'Kantor Pusat SepatuSipayung';
        $stmt->bind_param('sssssss', $username, $passwordHash, $role, $nama, $email, $telepon, $alamat);
        $stmt->execute();
        $stmt->close();
    }

    $result = $conn->query("SELECT COUNT(*) AS total FROM users WHERE role = 'customer'");
    $row = $result ? $result->fetch_assoc() : null;
    if (!$row || intval($row['total']) === 0) {
        $passwordHash = password_hash('customer123', PASSWORD_DEFAULT);
        $stmt = $conn->prepare('INSERT INTO users (username, password, role, nama, email, telepon, alamat) VALUES (?, ?, ?, ?, ?, ?, ?)');
        $role = 'customer';
        $username = 'customer';
        $nama = 'Pelanggan';
        $email = 'customer@example.com';
        $telepon = '081987654321';
        $alamat = 'Jl. Contoh No. 88';
        $stmt->bind_param('sssssss', $username, $passwordHash, $role, $nama, $email, $telepon, $alamat);
        $stmt->execute();
        $stmt->close();
    }
}

function ensureDefaultCategories() {
    global $conn;
    $result = $conn->query('SELECT COUNT(*) AS total FROM kategori');
    $row = $result ? $result->fetch_assoc() : null;
    if (!$row || intval($row['total']) === 0) {
        $categories = [
            ['Sneakers', 'Sepatu kasual dan street style'],
            ['Formal', 'Sepatu resmi untuk acara dan kantor'],
            ['Sport', 'Sepatu olahraga dan latihan'],
            ['Outdoor', 'Sepatu gunung dan petualangan'],
        ];
        $stmt = $conn->prepare('INSERT INTO kategori (nama, deskripsi) VALUES (?, ?)');
        foreach ($categories as $category) {
            $stmt->bind_param('ss', $category[0], $category[1]);
            $stmt->execute();
        }
        $stmt->close();
    }
}

function ensureColumnExists($table, $column, $definition) {
    global $conn;
    $result = $conn->query("SHOW COLUMNS FROM `{$table}` LIKE '{$column}'");
    if ($result && $result->num_rows === 0) {
        $conn->query("ALTER TABLE `{$table}` ADD COLUMN `{$column}` {$definition}");
    }
}

function uploadPaymentProof($file) {
    if (!isset($file['tmp_name']) || !is_uploaded_file($file['tmp_name'])) {
        return '';
    }

    if ($file['error'] !== UPLOAD_ERR_OK || intval($file['size']) <= 0) {
        return '';
    }

    $allowedExtensions = ['jpg', 'jpeg', 'png', 'pdf'];
    $extension = strtolower(pathinfo($file['name'], PATHINFO_EXTENSION));
    if (!in_array($extension, $allowedExtensions, true)) {
        return '';
    }

    $targetDir = __DIR__ . '/../uploads/payment-proof';
    if (!is_dir($targetDir)) {
        mkdir($targetDir, 0777, true);
    }

    $fileName = 'proof-' . time() . '-' . bin2hex(random_bytes(4)) . '.' . $extension;
    $targetPath = $targetDir . '/' . $fileName;

    if (move_uploaded_file($file['tmp_name'], $targetPath)) {
        return 'uploads/payment-proof/' . $fileName;
    }

    return '';
}

function uploadProductImage($file) {
    if (!isset($file['tmp_name']) || !is_uploaded_file($file['tmp_name'])) {
        return '';
    }

    if ($file['error'] !== UPLOAD_ERR_OK || intval($file['size']) <= 0) {
        return '';
    }

    $allowedExtensions = ['jpg', 'jpeg', 'png'];
    $extension = strtolower(pathinfo($file['name'], PATHINFO_EXTENSION));
    if (!in_array($extension, $allowedExtensions, true)) {
        return '';
    }

    $targetDir = __DIR__ . '/../uploads/products';
    if (!is_dir($targetDir)) {
        mkdir($targetDir, 0777, true);
    }

    $fileName = 'product-' . time() . '-' . bin2hex(random_bytes(4)) . '.' . $extension;
    $targetPath = $targetDir . '/' . $fileName;

    if (move_uploaded_file($file['tmp_name'], $targetPath)) {
        return 'uploads/products/' . $fileName;
    }

    return '';
}

function isAdminLoggedIn() {
    return !empty($_SESSION['admin_logged_in'])
        && $_SESSION['admin_logged_in'] === true
        && !empty($_SESSION['admin_user']['role'])
        && $_SESSION['admin_user']['role'] === 'admin';
}

function setFlash($type, $message) {
    $_SESSION['flash'] = [
        'type' => $type,
        'message' => $message,
    ];
}

function getFlash() {
    if (!empty($_SESSION['flash'])) {
        $flash = $_SESSION['flash'];
        unset($_SESSION['flash']);
        return $flash;
    }

    return null;
}

function authenticateAdmin($username, $password) {
    global $conn;

    $stmt = $conn->prepare('SELECT id, username, password, role, nama FROM users WHERE username = ? LIMIT 1');
    $stmt->bind_param('s', $username);
    $stmt->execute();
    $result = $stmt->get_result();
    $user = $result->fetch_assoc();
    $stmt->close();

    if (!$user || $user['role'] !== 'admin') {
        return false;
    }

    $storedPassword = $user['password'];
    $passwordOk = false;

    if ($storedPassword === $password) {
        $passwordOk = true;
    } elseif (password_verify($password, $storedPassword)) {
        $passwordOk = true;
    }

    if ($passwordOk && $storedPassword === $password) {
        $newHash = password_hash($password, PASSWORD_DEFAULT);
        $updateStmt = $conn->prepare('UPDATE users SET password = ? WHERE id = ?');
        $updateStmt->bind_param('si', $newHash, $user['id']);
        $updateStmt->execute();
        $updateStmt->close();
    }

    if ($passwordOk) {
        $_SESSION['admin_logged_in'] = true;
        $_SESSION['admin_user'] = [
            'id' => $user['id'],
            'username' => $user['username'],
            'nama' => $user['nama'],
            'role' => $user['role'],
        ];
    }

    return $passwordOk;
}

function isCustomerLoggedIn() {
    return !empty($_SESSION['customer_logged_in'])
        && $_SESSION['customer_logged_in'] === true
        && !empty($_SESSION['customer_user']['role'])
        && $_SESSION['customer_user']['role'] === 'customer';
}

function authenticateCustomer($username, $password) {
    global $conn;

    $stmt = $conn->prepare('SELECT id, username, password, role, nama, email, telepon, alamat FROM users WHERE username = ? LIMIT 1');
    $stmt->bind_param('s', $username);
    $stmt->execute();
    $result = $stmt->get_result();
    $user = $result->fetch_assoc();
    $stmt->close();

    if (!$user || $user['role'] !== 'customer') {
        return false;
    }

    $storedPassword = $user['password'];
    $passwordOk = false;

    if ($storedPassword === $password) {
        $passwordOk = true;
    } elseif (password_verify($password, $storedPassword)) {
        $passwordOk = true;
    }

    if ($passwordOk && $storedPassword === $password) {
        $newHash = password_hash($password, PASSWORD_DEFAULT);
        $updateStmt = $conn->prepare('UPDATE users SET password = ? WHERE id = ?');
        $updateStmt->bind_param('si', $newHash, $user['id']);
        $updateStmt->execute();
        $updateStmt->close();
    }

    if ($passwordOk) {
        $_SESSION['customer_logged_in'] = true;
        $_SESSION['customer_user'] = [
            'id' => $user['id'],
            'username' => $user['username'],
            'nama' => $user['nama'],
            'email' => $user['email'],
            'telepon' => $user['telepon'],
            'alamat' => $user['alamat'],
            'role' => $user['role'],
        ];
    }

    return $passwordOk;
}

function registerCustomer($data) {
    global $conn;

    $username = trim($data['username'] ?? '');
    $password = trim($data['password'] ?? '');
    $nama = trim($data['nama'] ?? '');
    $email = trim($data['email'] ?? '');
    $telepon = trim($data['telepon'] ?? '');
    $alamat = trim($data['alamat'] ?? '');

    if ($username === '' || $password === '' || $nama === '' || $email === '') {
        return false;
    }

    $checkStmt = $conn->prepare('SELECT id FROM users WHERE username = ? LIMIT 1');
    $checkStmt->bind_param('s', $username);
    $checkStmt->execute();
    $checkResult = $checkStmt->get_result();
    $exists = $checkResult->fetch_assoc();
    $checkStmt->close();

    if ($exists) {
        return false;
    }

    $hashedPassword = password_hash($password, PASSWORD_DEFAULT);
    $stmt = $conn->prepare('INSERT INTO users (username, password, role, nama, email, telepon, alamat) VALUES (?, ?, ?, ?, ?, ?, ?)');
    $role = 'customer';
    $stmt->bind_param('sssssss', $username, $hashedPassword, $role, $nama, $email, $telepon, $alamat);
    $success = $stmt->execute();
    $stmt->close();

    return $success;
}

function queryAll($sql) {
    global $conn;
    $result = $conn->query($sql);
    if ($result === false) {
        error_log('DB query failed: ' . $conn->error . ' SQL: ' . $sql);
    }
    return $result;
}

function queryOne($sql) {
    global $conn;
    $result = $conn->query($sql);
    return $result ? $result->fetch_assoc() : null;
}

function sanitize($value) {
    global $conn;
    return htmlspecialchars($conn->real_escape_string(trim($value)));
}

function getProductById($id) {
    $id = intval($id);
    return queryOne("SELECT p.*, k.nama AS kategori FROM produk p LEFT JOIN kategori k ON p.kategori_id = k.id WHERE p.id = $id");
}

function getCategoryName($id) {
    $id = intval($id);
    $row = queryOne("SELECT nama FROM kategori WHERE id = $id");
    return $row ? $row['nama'] : 'Umum';
}

function getProductImage(array $product) {
    $image = trim($product['gambar'] ?? '');
    if ($image !== '') {
        return $image;
    }

    $category = strtolower(trim($product['kategori'] ?? ''));
    $name = strtolower(trim($product['nama'] ?? ''));

    if (strpos($category, 'formal') !== false || strpos($name, 'formal') !== false) {
        return 'assets/images/sepatuformal.png';
    }
    if (strpos($category, 'sport') !== false || strpos($name, 'running') !== false || strpos($name, 'sport') !== false) {
        return 'assets/images/sepaturunning.jpg';
    }
    if (strpos($category, 'outdoor') !== false || strpos($name, 'outdoor') !== false || strpos($name, 'hiking') !== false) {
        return 'assets/images/sepatuoutdoor.png';
    }
    if (strpos($category, 'sneakers') !== false || strpos($name, 'sneakers') !== false || strpos($name, 'urban') !== false || strpos($name, 'retro') !== false) {
        return 'assets/images/sepatusneaker1.jpg';
    }

    return 'assets/images/sepatusneaker1.jpg';
}

function countRows($table) {
    global $conn;
    $result = $conn->query("SELECT COUNT(*) AS total FROM $table");
    return $result ? intval($result->fetch_assoc()['total']) : 0;
}
