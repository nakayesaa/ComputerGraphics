# The Trial Hall

Eksplorasi first-person dua ruang bergaya abad pertengahan. Trial Hall berisi dok terdakwa, tribun, dan podium tiga kursi hakim. Pintu lengkung menghubungkannya dengan Feast Hall. Dalam misi **Sidang Pedang Kerajaan**, pemain mencari barang bukti dan dapat meminta kesaksian tamu jamuan sebelum menghadap hakim. Komposisi ruang sidang mengacu pada adegan sidang di *Game of Thrones*, Season 4 Episode 6.

## Kelompok

Isi nama, NRP, dan kontribusi aktual setiap anggota sebelum dikumpulkan. Catat secara terbuka proses yang dibantu alat AI.

| Nama dan NRP | Kontribusi |
|---|---|
| Isi anggota | Isi pekerjaan yang benar-benar dilakukan |

## Menjalankan project

Impor folder project dari Unity Hub dengan Unity **6000.2.10f1**. Buka `Assets/Scenes/Throne_Room_Scene.unity` dan tekan Play. Project menggunakan URP 17.2.0.

| Kontrol | Aksi |
|---|---|
| WASD dan mouse | Bergerak dan melihat |
| Space | Lompat |
| L | Ganti Senja atau Malam |
| E | Bicara, gunakan dok terdakwa, atau duduk dan berdiri di Iron Throne |
| F | Ambil atau kembalikan pedang di pedestal Feast Hall |
| 1, 2, dan 3 | Pilih pembelaan saat sidang |
| Tab | Tunda sidang dan lanjutkan pencarian bukti |
| E dan R setelah putusan | Kembali eksplorasi atau ulangi sidang |
| Esc dan klik kiri | Lepas kursor, lalu klik Game View untuk aktifkan kontrol |

Unduh [ThroneRoom-Windows.zip](https://github.com/nakayesaa/ComputerGraphics/releases/download/v1.0/ThroneRoom-Windows.zip), ekstrak seluruh isinya, lalu buka `ThroneRoom.exe`. Lihat juga [halaman release The Trial Hall v1.0](https://github.com/nakayesaa/ComputerGraphics/releases/tag/v1.0).

## Sidang Pedang Kerajaan

1. Tekan **E** dekat penjaga di Trial Hall. Ikuti penanda ke gerbang di belakang posisi awal.
2. Di Feast Hall, tekan **F** di pedestal untuk membawa pedang. Tekan **E** dekat Mira yang duduk di samping meja untuk memperoleh kesaksiannya.
3. Ambil surat mutasi bersegel di meja tulis di ujung lorong Feast Hall. Bawa ke penjaga di Trial Hall dan tekan **E** untuk mengesahkan segelnya.
4. Kembali ke dok terdakwa dan tekan **E**. Tekan **1** untuk menunjukkan pedang dan menunda sidang, **2** untuk menyertakan kesaksian Mira dan dibebaskan, atau **3** jika kesaksian dan surat yang disahkan tersedia. Opsi 3 membebaskan terdakwa dan membuka penyelidikan terhadap kepala penjaga. Semua putusan memicu suara palu dan percikan.
5. Tekan **Tab** saat sidang atau setelah putusan tunda untuk mencari bukti tambahan dengan progres yang sama. Setelah putusan bebas, temui Mira lagi untuk mendengar penutupnya.

## Implementasi

- `CourtCase.cs` mengatur objektif, dialog, kamera sidang, dan tiga hasil sidang. `SwordDisplay.cs` menangani pengambilan dan penyerahan pedang. Model penjaga, Mira, dan hakim dapat dibuka di `ArtSource/CourtFigures.blend`.
- Unity memakai 18 pasang lightmap untuk cahaya dasar. Tombol L mengganti skybox, intensitas dan warna lampu utama, serta color grade pada Global Volume. Kedua suasana memakai lightmap yang sama. Obor memiliki dua sistem partikel looping. Transisi ke Malam memicu burst 38 partikel sekali di salah satu obor ruang sidang.
- **Post-processing.** Global Volume menggunakan Tonemapping dan Bloom dengan threshold 1 dan intensity 0,25. Mode Malam menambahkan override Color Adjustments dengan Post Exposure −0,55 EV dan filter kebiruan.
- **Royal Seal Pulse** mengalikan warna emission dengan gelombang sinus. Material mengekspos Glow Color, Glow Strength, dan Pulse Speed. **Court Banner Wave** mendeformasi mesh kain yang sudah disubdivisi. Amplitudo dikecilkan ke nol di bagian atas kain dan dikendalikan lewat Wave Amplitude dan Wave Speed.
- **Aset Blender.** `ArtSource/CourtSeal.blend` menyimpan komponen segel, modifier bevel, UV, material, dan tekstur kayu yang dipaketkan di file. `ArtSource/royal_seal.py` mendokumentasikan prosedur pembuatannya. Asset Unity hasil ekspor berada di `Assets/Models/TrialCourt/Finish/CourtSeal.fbx`. Catat kontribusi anggota pada aset ini sesuai proses yang benar-benar dilakukan.
- **Material PBR.** Tiga map sumber untuk tanah, dinding, dan lambang dikemas ulang dalam tekstur linear. Kanal merah berisi metallic, hijau occlusion, dan alpha smoothness hasil inversi roughness. Material dinding Trial Hall memakai scalar smoothness dan AO yang dikoreksi.
- **Kamera demo.** Hierarchy **Demo Cameras (disabled)** menyimpan tiga sudut untuk dok, Trial Hall, dan Feast Hall. Pilih satu kameranya untuk melihat preview pada waktu editing.

## Optimasi

Target demo **60 FPS pada 1280 × 720** di PC dengan Intel Core i5-10500H dan GTX 1650 Max-Q. Empat perubahan yang diterapkan:

1. Gabungkan mesh visual tribun per material dan tetap pakai collider terpisah.
2. Batasi tekstur properti makan dan chandelier menjadi 1024.
3. Kurangi jarak realtime shadow pada renderer PC dari 50 menjadi 40 unit.
4. Kurangi emission kontinu pada sistem api dan percikan menjadi 65% dari baseline.

Lihat [hasil profiling](Docs/Performance.md) untuk angka, pengaturan benchmark, dan dampak visual. Screenshot [Game View Stats](Docs/Unity-Stats.png) diambil terpisah di Editor. Gunakan dua capture Windows Player untuk angka perbandingan.

## Bukti visual

- [Mira di Feast Hall](Docs/Gameplay-Mira.png), [surat mutasi bersegel](Docs/Gameplay-Surat.png), dan [sudut kamera sidang](Docs/Gameplay-Sidang.png).
- [Senja](Docs/Senja.png) dan [Malam](Docs/Malam.png) dari sudut yang sama.
- [Royal Seal Pulse](<Docs/Royal Seal Pulse Graph.png>) dan [Court Banner Wave](<Docs/Court Banner Wave Graph.png>) di Shader Graph Editor.
- [Efek burst](Docs/VFX-Burst.png) serta timeline Profiler [baseline](Docs/Baseline-Profiler.png) dan [optimized](Docs/Optimized-Profiler.png).

## Kredit dan sumber

- **AllSky Free** oleh Richard Whitelock memasok Deep Dusk dan Cold Night. Dokumen paket dan ketentuan lisensi ada di folder AllSkyFree. [Unity Asset Store](https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014)
- **ThroneRoom.fbx**, tekstur ruangan, dan sumber tekstur api sudah tersedia di arsip awal. Metadata FBX menyebut Blender 3.4.1 dan file `ThroneRoom_Finaly.blend`. Pembuat asli, sumber unduhan, dan lisensi aset dasar masih harus dikonfirmasi sebelum dipublikasikan.
- **Iron Throne** dibuat sebagai mesh baru dengan referensi prop serial HBO. Referensi tata ruang berasal dari adegan persidangan S4E6. [Referensi prop Iron Throne](https://georgerrmartin.com/grrm_merch/14-iron-throne-replica/) · [Episode HBO](https://www.hbomax.com/show/4f6b4985-2dc9-4ab6-ac79-d60f0860b0ac/s4/e6-laws-of-gods-and-men/57ee1b92-ae23-4dc4-886c-b25413d60c86)
