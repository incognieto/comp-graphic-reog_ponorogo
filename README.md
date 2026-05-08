# [KG2025_2A_D4_2023] ETS 019 — Computer Graphics Project

> **Mata Kuliah:** Komputer Grafika (KG2025)  
> **Kelas:** 2A D4  
> **NIM:** 231524019  
> **Nama:** Nieto Salim Maula  
> **Engine:** Godot 4.3 (C#)

---

## 📋 Deskripsi

Project ini merupakan implementasi konsep-konsep dasar **Komputer Grafika** menggunakan **Godot 4.3** dengan bahasa pemrograman **C#**. Aplikasi ini menampilkan berbagai karya grafis berbasis algoritma primitif dan transformasi geometri yang diimplementasikan secara manual (tanpa menggunakan fungsi drawing bawaan engine).

---

## 🗂️ Struktur Direktori

```
[KG2025_2A_D4_2023]_ETS_019/
│
├── Assets/                     # Aset visual (font, gambar, background)
│   ├── ThaleahFat.ttf          # Font kustom utama
│   ├── noonbackground.png      # Gambar latar
│   ├── ramadhan.jpg            # Gambar dekoratif
│   ├── si_juki_*.png           # Karakter maskot (berbagai ekspresi)
│   └── Preview 1-2.png         # Screenshot preview karya
│
├── Audio/                      # Aset audio (12 trek musik latar)
│   └── pixel1.mp3 – pixel12.mp3
│
├── Scenes/                     # Scene Godot (.tscn)
│   ├── Welcome.tscn            # Halaman utama / menu navigasi
│   ├── Karya1.tscn             # Scene Karya 1: Primitif & Transformasi
│   ├── Karya2.tscn             # Scene Karya 2: Singo Barong
│   ├── Karya3.tscn             # Scene Karya 3 (reserved)
│   ├── Karya4.tscn             # Scene Karya 4 (reserved)
│   ├── Karya_Temp.tscn         # Scene template / percobaan
│   ├── About.tscn              # Halaman informasi pembuat
│   ├── Guide.tscn              # Halaman panduan penggunaan
│   └── bgmplayer.tscn          # Node pemain musik latar
│
├── Scripts/                    # Script C# utama
│   ├── Welcome.cs              # Navigasi antar scene dari menu utama
│   ├── Karya1.cs               # Implementasi Karya 1
│   ├── Karya2.cs               # Implementasi Karya 2 (Singo Barong)
│   ├── Karya3.cs               # Implementasi Karya 3 (reserved)
│   ├── Primitif.cs             # Algoritma garis DDA & Bresenham, konversi koordinat
│   ├── bentukdasar.cs          # Bentuk geometri dasar (segitiga, trapesium, lingkaran, elips)
│   ├── Transformasi.cs         # Transformasi geometri (3×3 matrix, manual)
│   ├── TransformasiFast.cs     # Transformasi geometri (4×4 matrix via System.Numerics)
│   ├── Bgmplayer.cs            # Manajemen musik latar (autoplay & loop)
│   ├── BtnBack.cs              # Tombol kembali ke menu
│   ├── About.cs                # Script scene About
│   ├── Guide.cs                # Script scene Guide
│   ├── convertFunction.cs      # Fungsi bantu konversi
│   └── Utils/                  # Utilitas pendukung
│       ├── ScreenUtils.cs      # Konstanta & helper dimensi layar / margin
│       ├── GraphicUtils.cs     # Helper grafis umum
│       ├── TextUtils.cs        # Helper untuk label & teks
│       └── FlowerUtils.cs      # Helper untuk pola bunga (Karya 3)
│
├── project.godot               # File konfigurasi project Godot
└── README.md                   # Dokumentasi ini
```

---

## 🎨 Fitur & Karya

### Karya 1 — Primitif & Transformasi Geometri
Menampilkan berbagai bentuk dasar di empat kuadran bidang kartesius beserta animasi transformasi:

| Kuadran | Bentuk | Transformasi |
|---------|--------|--------------|
| I       | Segitiga Siku-Siku | Rotasi (clockwise) |
| II (kiri) | Trapesium Siku-Siku | Translasi |
| II (kanan) | Elips | Scaling |
| III     | Segitiga Sama Kaki | Scaling + Translasi |
| IV (kiri) | Trapesium Sama Kaki | Scaling |
| IV (kanan) | Lingkaran | Rotasi (clockwise) |

**Fitur interaktif:**
- Toggle **Cartesian Axis** (tampilkan/sembunyikan sumbu X-Y)
- Toggle **Margin** (tampilkan/sembunyikan batas gambar)
- Tombol **Prev / Next** untuk mengganti gaya garis: `Dashed → Dotted → Dash-Dot → Solid`

### Karya 2 — Singo Barong
Menggambar kerangka tokoh **Singo Barong** menggunakan bentuk-bentuk geometri dasar:
- Alas → `IsoscelesTrapezoid`
- Muka → `CircleMidpoint`
- Mulut → `RightTrapezoid`
- Mata → `EllipsMidpoint` (2 buah)
- Rumbai Bulu → `IsoscelesTriangle` (diulang)
- Mahkota → `IsoscelesTriangle`

### Karya 3 — (Reserved)
Scene telah tersedia namun implementasi masih dalam tahap pengembangan. Berdasarkan kode yang telah disiapkan, karya ini akan menampilkan animasi bunga (flower pattern) dalam tiga cincin (inner, middle, outer) dengan efek rotasi, scaling, translasi, dan teks fade-in/fade-out bertema Ramadan.

---

## ⚙️ Algoritma yang Diimplementasikan

### Algoritma Garis (`Primitif.cs`)
| Algoritma | Fungsi |
|-----------|--------|
| **DDA (Digital Differential Analyzer)** | `LineDDA()` |
| **Bresenham** | `LineBresenham()` |

Kedua algoritma mendukung gaya garis: `solid`, `dashed`, `dotted`, `dash-dot`.

### Bentuk Geometri (`bentukdasar.cs`)
- `RightTriangle` — Segitiga siku-siku
- `IsoscelesTriangle` — Segitiga sama kaki
- `RightTrapezoid` — Trapesium siku-siku
- `IsoscelesTrapezoid` — Trapesium sama kaki
- `CircleMidpoint` — Lingkaran (Midpoint Circle Algorithm)
- `EllipsMidpoint` — Elips (Midpoint Ellipse Algorithm)
- `CartesianAxis` — Sumbu kartesius
- `Margin` — Batas/kotak margin

### Transformasi Geometri

#### `Transformasi.cs` — Matriks 3×3 (Manual)
| Fungsi | Keterangan |
|--------|-----------|
| `Translation()` | Translasi dengan matriks homogen |
| `Scaling()` | Scaling dengan pivot point |
| `RotationClockwise()` | Rotasi searah jarum jam |
| `RotationCounterClockwise()` | Rotasi berlawanan jarum jam |
| `Shearing()` | Geser (shear) |
| `ReflectionToX()` | Refleksi terhadap sumbu X |
| `ReflectionToY()` | Refleksi terhadap sumbu Y |
| `ReflectionToOrigin()` | Refleksi terhadap titik asal |

#### `TransformasiFast.cs` — Matriks 4×4 (`System.Numerics.Matrix4x4`)
Implementasi yang lebih efisien menggunakan pre-multiplication. Digunakan aktif di **Karya 1**.

---

## 🎵 Sistem Audio

Aplikasi menggunakan sistem musik latar (BGM) yang dikelola oleh `Bgmplayer.cs`:
- **12 trek musik** dalam format MP3 (`pixel1.mp3` s/d `pixel12.mp3`) bertemakan musik pixel/chiptune
- Trek diputar secara **acak** dan **otomatis** dengan loop
- Node BGM bersifat **persistent** antar scene (autoload / singleton)

---

## 🚀 Cara Menjalankan

### Prasyarat
- [Godot Engine 4.3](https://godotengine.org/download) (versi yang mendukung C# / .NET)
- [.NET SDK 6.0+](https://dotnet.microsoft.com/en-us/download)

### Langkah
1. Clone / download repository ini.
2. Buka **Godot 4.3**, pilih **Import Project**.
3. Arahkan ke folder project dan buka file `project.godot`.
4. Tunggu proses import selesai.
5. Tekan tombol **▶ Play** (F5) untuk menjalankan.

---

## 🖥️ Navigasi Aplikasi

```
Welcome Screen
├── Karya 1  →  Bentuk Dasar + Transformasi Animasi
├── Karya 2  →  Singo Barong
├── Karya 3  →  (reserved)
├── Guide    →  Panduan penggunaan
├── About    →  Informasi pembuat
└── Exit     →  Keluar aplikasi
```

Untuk kembali ke menu utama dari setiap scene, gunakan tombol **Back** yang tersedia.

---

## 👤 Pembuat

| Informasi | Detail |
|-----------|--------|
| **Nama** | Nieto Salim Maula |
| **NIM** | 231524019 |
| **Kelas** | 2A D4 — Teknik Informatika |
| **Institusi** | Politeknik Negeri Bandung (POLBAN) |
| **Mata Kuliah** | Komputer Grafika (KG2025) |

---

## 📌 Catatan Teknis

- Semua operasi menggambar dilakukan secara **manual** melalui `DrawRect()` dengan ukuran `1×1` pixel (fungsi `PutPixel`), **bukan** menggunakan fungsi drawing primitif bawaan Godot.
- Koordinat menggunakan **sistem kartesius** (Y positif ke atas) yang dikonversi ke koordinat layar Godot (Y positif ke bawah) menggunakan `Primitif.ConvertToCartesian()`.
- `TransformasiFast.cs` menggunakan **pre-multiplication** sehingga urutan penulisan transformasi sesuai dengan urutan eksekusi.
- Karya 3 memiliki kode yang telah disiapkan penuh namun saat ini di-*comment out* dan belum diaktifkan.
