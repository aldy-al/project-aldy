<?php
require_once 'config/database.php';
?>
<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Sneakerid - Profil Toko</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="assets/css/style.css" rel="stylesheet">
</head>
<body class="light-theme">
    <a class="skip-link" href="#mainContent">Lewati ke konten</a>
    <?php include 'includes/navbar.php'; ?>

<header class="page-hero" role="region" aria-labelledby="pageHeading">
    <div class="container">
        <span class="section-title">Profil Toko</span>
        <h1 id="pageHeading" style="font-weight: 700; margin-bottom: 0.5rem;">Profil Toko</h1>
        <p style="color: var(--text-secondary); font-size: 1.1rem; margin-bottom: 0;">Kenali visi, misi, dan komitmen Sneakerid dalam menghadirkan pengalaman belanja terbaik.</p>
    </div>
</header>

<div class="container my-5">
    <nav aria-label="breadcrumb" class="mb-5">
        <ol class="breadcrumb px-4 py-3">
            <li class="breadcrumb-item"><a href="index.php">Beranda</a></li>
            <li class="breadcrumb-item active" aria-current="page">Profil Toko</li>
        </ol>
    </nav>

    <div class="row g-4 align-items-center mb-5">
        <div class="col-lg-7">
            <div class="card p-5 shadow-lg">
                <div style="margin-bottom: 0.5rem;">
                    <span class="badge bg-primary" style="font-size: 0.85rem;">Tentang Kami</span>
                </div>
                <h2 style="font-weight: 700; margin-bottom: 1.5rem;">Sejarah Sneakerid</h2>
                <p style="margin-bottom: 1rem;">Sneakerid didirikan oleh sekelompok mahasiswa teknologi informasi dengan visi menggabungkan gaya, kenyamanan, dan kualitas dalam satu platform e-commerce yang mudah digunakan.</p>
                <p style="margin-bottom: 1rem;">Kami menyediakan sepatu dari berbagai kategori - sneakers, formal, olahraga, dan lifestyle - dengan setiap produk dikurasi berdasarkan material premium dan desain terkini yang mengikuti tren global.</p>
                <p style="margin-bottom: 1.5rem;">Visi kami adalah menjadi toko sepatu online terpercaya untuk generasi muda Indonesia, sementara misi kami adalah menawarkan produk berkualitas tinggi dengan harga terjangkau dan layanan pelanggan terbaik.</p>
                <div class="alert alert-info" role="alert" style="margin-bottom: 0;">
                    <strong>❤️ Komitmen Kami:</strong> Memberikan pengalaman belanja online yang aman, mudah, dan menyenangkan dengan produk original dan layanan support 24/7.
                </div>
            </div>
        </div>
        <div class="col-lg-5">
            <div class="card p-5 shadow-lg">
                <h3 style="font-weight: 700; margin-bottom: 1.5rem;">🛍️ Lokasi Toko</h3>
                <p style="margin-bottom: 0.5rem;"><strong>Alamat:</strong></p>
                <p style="color: var(--text-secondary); margin-bottom: 1.5rem;">Jl. Contoh No. 88, Kota Semarang, Jawa Tengah</p>
                <div class="ratio ratio-16x9 rounded-2 overflow-hidden mb-4">
                    <iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3954.123456789012!2d110.4200!3d-7.0095!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x2e708c6e2e4d9a67%3A0x7b1ce2b9fdfcfc93!2sSemarang!5e0!3m2!1sid!2sid!4v0000000000000" allowfullscreen="" loading="lazy" title="Lokasi Sneakerid"></iframe>
                </div>
                <div class="d-flex flex-wrap gap-2">
                    <span class="badge bg-primary">Buka Setiap Hari</span>
                    <span class="badge bg-success">Pengiriman Cepat</span>
                    <span class="badge bg-secondary">Support 24/7</span>
                </div>
            </div>
        </div>
    </div>

    <div class="row g-4 mb-5">
        <div class="col-lg-6">
            <div class="card p-5 shadow-lg">
                <div style="margin-bottom: 0.5rem;">
                    <span style="font-size: 1.5rem; margin-right: 0.5rem;">👟</span>
                </div>
                <h3 style="font-weight: 700; margin-bottom: 1.5rem;">Tips Memilih Sepatu Tepat</h3>
                <ul style="list-style: none; padding-left: 0;">
                    <li style="margin-bottom: 1rem;"><strong>✓ Ukuran Pas:</strong> Periksa panjang dan lebar kaki, setiap brand memiliki standar berbeda.</li>
                    <li style="margin-bottom: 1rem;"><strong>✓ Fungsi Aktivitas:</strong> Pilih tipe sepatu sesuai dengan kegiatan utama Anda.</li>
                    <li style="margin-bottom: 1rem;"><strong>✓ Kualitas Bahan:</strong> Bahan bernapas dan berkualitas menjamin kenyamanan jangka panjang.</li>
                    <li style="margin-bottom: 1rem;"><strong>✓ Perawatan Rutin:</strong> Simpan di tempat sejuk, bersihkan berkala, dan gunakan produk perawatan yang sesuai.</li>
                </ul>
            </div>
        </div>
        <div class="col-lg-6">
            <div class="card p-5 shadow-lg">
                <div style="margin-bottom: 0.5rem;">
                    <span style="font-size: 1.5rem; margin-right: 0.5rem;">🎬</span>
                </div>
                <h3 style="font-weight: 700; margin-bottom: 1.5rem;">Video Tutorial & Review</h3>
                <p style="margin-bottom: 1.5rem; color: var(--text-secondary);">Tonton koleksi video kami tentang review produk, tips styling, dan panduan merawat sepatu agar selalu terlihat sempurna.</p>
                <div class="ratio ratio-16x9 rounded-2 overflow-hidden">
                    <iframe src="https://www.youtube.com/embed/7pFHFRB8dws" title="Video Review Sepatu Sneakerid" allowfullscreen></iframe>
                </div>
            </div>
        </div>
    </div>

    <section class="mb-5">
        <div class="mb-5">
            <h2 style="font-weight: 700; margin-bottom: 0.5rem;">Bagaimana Kami Bekerja</h2>
            <p style="color: var(--text-secondary); font-size: 1.1rem;">Proses belanja yang mudah dengan dukungan penuh dari tim Sneakerid</p>
        </div>
        <div class="accordion" id="profileAccordion">
            <div class="accordion-item shadow-sm" style="border: 1px solid rgba(74, 144, 226, 0.12); margin-bottom: 1rem; border-radius: 0.8rem;">
                <h2 class="accordion-header" id="headingOne">
                    <button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#collapseOne" style="font-weight: 700;">
                        <span style="font-size: 1.5rem; margin-right: 1rem;">👟</span> Langkah 1: Pilih Produk
                    </button>
                </h2>
                <div id="collapseOne" class="accordion-collapse collapse show" data-bs-parent="#profileAccordion">
                    <div class="accordion-body" style="background: rgba(20, 31, 46, 0.5);">
                        Jelajahi koleksi lengkap sepatu kami, gunakan filter kategori dan harga untuk menemukan sepatu yang sempurna sesuai gaya dan budget Anda.
                    </div>
                </div>
            </div>
            <div class="accordion-item shadow-sm" style="border: 1px solid rgba(74, 144, 226, 0.12); margin-bottom: 1rem; border-radius: 0.8rem;">
                <h2 class="accordion-header" id="headingTwo">
                    <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseTwo" style="font-weight: 700;">
                        <span style="font-size: 1.5rem; margin-right: 1rem;">🛒</span> Langkah 2: Proses Checkout
                    </button>
                </h2>
                <div id="collapseTwo" class="accordion-collapse collapse" data-bs-parent="#profileAccordion">
                    <div class="accordion-body" style="background: rgba(20, 31, 46, 0.5);">
                        Tambahkan produk ke keranjang, isi data pengiriman lengkap dengan akurat, pilih metode pengiriman yang sesuai, dan konfirmasi pesanan Anda.
                    </div>
                </div>
            </div>
            <div class="accordion-item shadow-sm" style="border: 1px solid rgba(74, 144, 226, 0.12); margin-bottom: 1rem; border-radius: 0.8rem;">
                <h2 class="accordion-header" id="headingThree">
                    <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseThree" style="font-weight: 700;">
                        <span style="font-size: 1.5rem; margin-right: 1rem;">🚚</span> Langkah 3: Pengiriman & Dukungan
                    </button>
                </h2>
                <div id="collapseThree" class="accordion-collapse collapse" data-bs-parent="#profileAccordion">
                    <div class="accordion-body" style="background: rgba(20, 31, 46, 0.5);">
                        Produk Anda akan dikemas dengan hati-hati dan dikirim sesuai jadwal. Tim kami siap menjawab pertanyaan melalui halaman kontak atau WhatsApp 24/7.
                    </div>
                </div>
            </div>
        </div>
    </section>
</div>

<footer class="py-5" role="contentinfo">
    <div class="container">
        <div class="row g-4">
            <div class="col-md-6">
                <p style="margin-bottom: 0; color: var(--text-muted);">Sneakerid - Toko sepatu online profesional dan terpercaya untuk generasi muda Indonesia.</p>
            </div>
            <div class="col-md-6 text-md-end">
                <div class="footer-links">
                    <a href="index.php" class="me-4" style="font-weight: 600;">Beranda</a>
                    <a href="koleksi.php" class="me-4" style="font-weight: 600;">Koleksi</a>
                    <a href="kontak.php" style="font-weight: 600;">Kontak</a>
                </div>
            </div>
        </div>
    </div>
</footer>

<button id="backToTop" class="btn btn-warning rounded-circle" onclick="scrollToTop()" title="Kembali ke atas">&uarr;</button>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="assets/js/scripts.js"></script>
</body>
</html>
