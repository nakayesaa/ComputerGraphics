# Pengukuran performa

Target 60 FPS pada 1280 × 720. Pengukuran ini membandingkan build sebelum dan sesudah optimasi grafis, sebelum misi Sidang Pedang Kerajaan ditambahkan. Kedua build Unity 6000.2.10f1 diuji sebagai Windows Development Player dengan Direct3D 11 pada PC yang sama, Intel Core i5-10500H dan NVIDIA GeForce GTX 1650 Max-Q. Kamera tetap di tengah lorong Trial Hall, menghadap takhta dalam mode Senja. VSync dimatikan untuk mengukur throughput. Setiap build diambil 300 frame setelah 120 frame pemanasan.

| Statistik | Baseline | Optimized |
| --- | ---: | ---: |
| FPS rata-rata | 235.5 | 236.8 |
| Median frame time | 4.88 ms | 4.49 ms |
| P95 frame time | 6.48 ms | 6.36 ms |
| Median batches | 827 | 712 |
| Median draw calls | 837 | 720 |
| Median SetPass calls | 56 | 62 |
| Median triangles | 178361 | 220089 |
| Median partikel aktif | 336 | 192 |

Empat perubahan yang masuk ke versi akhir: penggabungan mesh tribun per material, ukuran tekstur properti sekunder maksimal 1024, jarak realtime shadow 50 → 40, dan emission partikel kontinu menjadi 65% dari setelan awal. Collider tribun masih terpisah sehingga susunan fisiknya tetap dapat digunakan.

Median batches turun 13.9% dan median partikel aktif turun 42.9%. Median frame time turun dari 4.88 ke 4.49 ms pada sudut uji. Versi akhir menambah mesh segel dan subdivisi kain, sehingga triangle count serta SetPass calls naik. Jarak bayangan yang lebih pendek dapat mengurangi detail bayangan di kejauhan, dan partikel kontinu terlihat lebih jarang. Angka ini adalah hasil gabungan versi akhir pada satu sudut kamera. Uji ini belum mengisolasi efek satu per satu dari empat optimasi.

Counter rendering dikumpulkan dengan ProfilerRecorder. FPS rata-rata dihitung dari 1000 dibagi rerata frame time dalam milidetik. File `frames.csv` dan `UnityProfiler.raw` ada di paket bukti, masing-masing di folder `Profiling/Baseline` dan `Profiling/Optimized`. Buka file .raw melalui Unity Profiler untuk meninjau timeline. [Referensi counter Unity](https://docs.unity.com/en-us/engine/6000.0/manual/analysis/profiler/counters-reference)

![Perbandingan render dan counter](Performance.png)
