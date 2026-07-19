<?php
require_once 'config/database.php';
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Sneakerid - Kontak Kami</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
<?php include 'includes/navbar.php'; ?>

<header class="page-hero" role="region" aria-labelledby="pageHeading">
    <div class="container">
        <h1 id="pageHeading" style="font-weight: 700; margin-bottom: 0.5rem;">Hubungi Kami</h1>
        <p style="color: var(--text-secondary); font-size: 1.1rem;">Tim kami siap membantu menjawab semua pertanyaan dan kebutuhan Anda</p>
    </div>
</header>

<div class="container my-5">
    <div class="row g-5">
        <div class="col-lg-6">
            <div class="card p-5 shadow-lg">
                <h2 style="font-weight: 700; margin-bottom: 1rem;">Kirim Pesan</h2>
                <p style="color: var(--text-secondary); margin-bottom: 2rem;">Silakan isi formulir di bawah dan tim kami akan merespons secepatnya.</p>
                <form id="contactForm" onsubmit="return validateContact();">
                    <div class="mb-3">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Nama Lengkap</label>
                        <input type="text" name="name" class="form-control" placeholder="Masukkan nama Anda" required>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Email</label>
                        <input type="email" name="email" class="form-control" placeholder="nama@email.com" required>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Nomor Telepon</label>
                        <div class="input-group">
                            <span class="input-group-text" style="background: rgba(74, 144, 226, 0.1); border: 1px solid rgba(74, 144, 226, 0.15);">+62</span>
                            <input type="text" name="phone" class="form-control" placeholder="8123456789" required>
                        </div>
                    </div>
                    <div class="mb-4">
                        <label class="form-label" style="font-weight: 600; margin-bottom: 0.5rem;">Pesan Anda</label>
                        <textarea name="message" class="form-control" rows="6" placeholder="Tulis pesan atau pertanyaan Anda di sini..." required></textarea>
                    </div>
                    <button type="submit" class="btn btn-primary w-100" style="font-weight: 700; padding: 0.75rem;">Kirim Pesan</button>
                </form>
            </div>
        </div>
        <div class="col-lg-6">
            <div class="card p-5 shadow-lg mb-4">
                <div class="d-flex align-items-center gap-2 mb-3">
                    <span class="badge bg-primary">Fast Response</span>
                    <span class="badge bg-success">24/7 Support</span>
                </div>
                <h2 style="font-weight: 700; margin-bottom: 1.5rem;">📌 Informasi Kontak</h2>
                <ul class="list-unstyled" style="line-height: 2;">
                    <li style="margin-bottom: 1.5rem;">
                        <strong style="color: var(--accent);">🛍️ Alamat</strong><br>
                        <span style="color: var(--text-secondary);">Jl. Contoh No. 88, Kota Semarang, Jawa Tengah</span>
                    </li>
                    <li style="margin-bottom: 1.5rem;">
                        <strong style="color: var(--accent);">☎️ Telepon</strong><br>
                        <span style="color: var(--text-secondary);">0812-3456-7890</span>
                    </li>
                    <li style="margin-bottom: 1.5rem;">
                        <strong style="color: var(--accent);">✉️ Email</strong><br>
                        <span style="color: var(--text-secondary);">support@Sneakerid.com</span>
                    </li>
                    <li style="margin-bottom: 1.5rem;">
                        <strong style="color: var(--accent);">🕒 Jam Operasional</strong><br>
                        <span style="color: var(--text-secondary);">Senin - Minggu: 09:00 - 20:00</span>
                    </li>
                </ul>
            </div>
            <div class="card p-5 shadow-lg">
                <h3 style="font-weight: 700; margin-bottom: 1.5rem;">🎬 Video Promosi</h3>
                <p style="color: var(--text-secondary); margin-bottom: 1.5rem;">Saksikan video promosi dan penawaran khusus dari Sneakerid.</p>
                <div class="ratio ratio-16x9 rounded-2 overflow-hidden mb-4">
                    <iframe src="https://www.youtube.com/embed/7pFHFRB8dws" title="Video Promo Sneakerid" allowfullscreen></iframe>
                </div>
                <div class="audio-toolbar">
                    <audio id="storeAudio" src="assets/audio/notification.mp3" preload="none"></audio>
                    <button class="btn btn-primary btn-sm" onclick="playAudio()" style="font-weight: 700;">▶ Putar</button>
                    <button class="btn btn-outline-light btn-sm" onclick="pauseAudio()" style="font-weight: 600;">⏸ Pause</button>
                </div>
            </div>
        </div>
    </div>

    <div class="mt-5 card p-5 shadow-lg">
        <h2 style="font-weight: 700; margin-bottom: 1.5rem;">🛍️ Lokasi Toko Kami</h2>
        <p style="color: var(--text-secondary); margin-bottom: 2rem;">Kunjungi toko fisik kami untuk pengalaman belanja langsung yang lebih personal.</p>
        <div class="ratio ratio-16x9 rounded-3 overflow-hidden">
            <iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3954.123456789012!2d110.4200!3d-7.0095!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x2e708c6e2e4d9a67%3A0x7b1ce2b9fdfcfc93!2sSemarang!5e0!3m2!1sid!2sid!4v0000000000000" allowfullscreen="" loading="lazy" title="Lokasi Sneakerid"></iframe>
        </div>
    </div>
</div>

<footer class="py-5" role="contentinfo">
    <div class="container">
        <div class="row g-4">
            <div class="col-md-6">
                <p style="margin-bottom: 0; color: var(--text-muted);">Terima kasih telah memilih Sneakerid sebagai toko sepatu pilihan Anda.</p>
            </div>
            <div class="col-md-6 text-md-end">
                <a href="index.php" style="font-weight: 600;">← Kembali ke Beranda</a>
            </div>
        </div>
    </div>
</footer>

<button id="backToTop" class="btn btn-warning rounded-circle" onclick="scrollToTop()" title="Kembali ke atas">&uarr;</button>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="assets/js/scripts.js"></script>
</body>
</html>
