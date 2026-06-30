# Monas Virtual Tour

Project Unity 3D berbasis desktop untuk menjelajahi kawasan Monumen Nasional (Monas) secara interaktif melalui pengalaman 360° virtual tour. Aplikasi ini dikembangkan sebagai proyek UAS Virtual Reality dengan fokus pada navigasi antar lokasi, hotspot interaktif, transisi visual, dan kontrol mouse yang sederhana.

## Ringkasan Proyek

Monas Virtual Tour adalah aplikasi non-VR yang memungkinkan pengguna melihat panorama 360° dari beberapa lokasi penting di kawasan Monas. Pengguna dapat:

- menjelajah antar lokasi dengan mouse,
- mengklik hotspot untuk berpindah ke lokasi lain,
- menggerakkan kamera untuk melihat panorama secara bebas,
- membaca informasi deskriptif setiap lokasi,
- menikmati transisi fade antar scene,
- menggunakan panel navigasi untuk berpindah ke lokasi tertentu.

## Fitur Utama

- 360° panorama untuk 9 lokasi utama di kawasan Monas
- Hotspot interaktif untuk navigasi antar lokasi
- Kontrol kamera berbasis drag mouse
- Auto-rotate saat idle
- Auto-advance antar lokasi
- UI informasi lokasi, tombol prev/next, dan panel navigasi
- Transisi fade in/out antar lokasi
- Arsitektur modular menggunakan ScriptableObject untuk data lokasi

## Teknologi yang Digunakan

- Unity 6000.4.7f1
- URP (Universal Render Pipeline) 17.4.0
- C# / .NET Standard 2.1
- Input System 1.19.0
- UGUI (Unity UI)

## Struktur Proyek

- Assets/Scenes: scene utama proyek
- Assets/Scripts/VirtualTour: script inti sistem virtual tour
- Assets/Resources/Locations: data lokasi dalam format ScriptableObject
- Assets/Textures/360Images: panorama equirektangular untuk tiap lokasi
- Assets/Prefabs/VirtualTour: prefab hotspot dan tombol navigasi
- Assets/Editor: script setup otomatis proyek

## Komponen Inti

### Script utama

- SceneController: mengatur alur navigasi, pemuatan lokasi, dan penyebaran hotspot
- LocationData: definisi lokasi dan link antar hotspot menggunakan ScriptableObject
- HotspotManager: mendeteksi klik dan hover hotspot dari kamera
- Hotspot: komponen interaktif untuk setiap titik navigasi
- UIManager: mengatur teks informasi lokasi dan tombol navigasi
- TransitionManager: mengatur efek fade antar lokasi
- SkyboxController: menerapkan panorama ke sphere visualisasi
- MouseLook: kontrol rotasi kamera dengan drag mouse
- AutoRotate: rotasi otomatis saat pengguna tidak bergerak
- AutoAdvance: perpindahan otomatis ke lokasi berikutnya
- NavigationPanel: panel daftar lokasi yang dapat dibuka dan ditutup

## Lokasi yang Tersedia

Proyek ini menampilkan 9 area utama Monas, yaitu:

1. Gerbang Utama Monas
2. Pintu Masuk
3. Pelataran Parkir
4. Halaman Parkir
5. Area Pedagang
6. Gerbang ke Monas
7. Pelataran Monas
8. Museum Bersejarah
9. Puncak Monas

## Cara Menjalankan

1. Buka proyek ini di Unity Hub dengan versi Unity 6000.4.7f1.
2. Buka scene utama di folder Assets/Scenes.
3. Jalankan scene untuk memulai virtual tour.
4. Gunakan mouse untuk:
   - menggerakkan pandangan,
   - mengklik hotspot,
   - menekan tombol navigasi di UI.

## Setup Otomatis

Proyek ini juga dilengkapi dengan editor setup yang bisa dijalankan dari menu Unity:

- Tools > Setup Virtual Tour

Script setup otomatis berada di Assets/Editor/SetupVirtualTour.cs.

## Catatan Pengembangan

- Proyek ini dibuat untuk target desktop Windows.
- Semua data lokasi disimpan sebagai ScriptableObject agar mudah dikembangkan.
- Tidak menggunakan VR, melainkan pengalaman mouse-driven 360°.
- Project dirancang agar dapat ditambahkan lokasi baru dengan mudah melalui data lokasi dan hotspot.

## Kontribusi

Proyek ini dibuat sebagai bagian dari pembelajaran dan pengembangan aplikasi interaktif berbasis Unity. Jika ingin dikembangkan lebih lanjut, area yang potensial adalah:

- penambahan audio ambient,
- penambahan thumbnail tiap lokasi,
- penambahan efek pencahayaan dan suasana,
- dukungan mobile atau web.

## Lisensi

Proyek ini dibuat untuk kebutuhan pembelajaran dan demonstrasi. Silakan sesuaikan lisensinya jika ingin digunakan untuk keperluan komersial.
