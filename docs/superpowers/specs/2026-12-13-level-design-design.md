# Bölüm Tasarımı: Çözülebilir Bölüm Üretici

Tarih: 2026-12-13

## Amaç

FerryPuzzle bir arrow puzzle. Güvertede 8×4 ızgara var, her yolcunun bir yönü var. Oyuncu bir yolcuya tıklıyor; baktığı yönde gemi kenarına kadar yol boşsa yolcu iner, doluysa kamera titrer ve can gider. Güverte boşalınca bölüm biter.

Bu tasarımın amacı: **her bölümün çözülebilir olmasını garanti etmek** ve bölümleri hızlı üretip elle düzeltebilmek.

## Temel kural (neden işe yarıyor)

Bir yolcunun inmesi yalnızca bir hücreyi boşaltır, kimsenin yolunu kapatmaz. Bu yüzden:

- Bölüm çözülebilirse, oyuncu hangi sırayla oynarsa oynasın çözülebilir kalır. Yanlış tıklama oyunu kilitlemez, yalnızca can götürür.
- Çözülebilirlik kontrolü açgözlü bir döngüdür: yolu boş tüm yolcuları sil, kimse silinmeyene kadar tekrarla. Güverte boşaldıysa çözülebilir.
- Kaç turda boşaldığı (**depth**) zorluk ölçüsüdür.

## Hedefler

- Editörde "Generate" ile garanti çözülebilir bölüm üretmek, dosyaya kaydetmek.
- Bölümü Inspector'da elle düzeltebilmek; "Validate" ile kilitli yolcuları görmek.
- Oyun açılınca bölüm dosyasını okuyup yolcuları `FerryGrid` slot'larına dizmek.
- Oyundaki "yol boş mu" kontrolünün üretici ile birebir aynı kuralı kullanması.

## Hedef dışı (bu iş değil)

- Can sistemi ve kazanma/kaybetme ekranı. Bu tasarım sadece "güverte boşaldı" olayını yayınlar; can mantığı sonraki iş.
- Bölüm sırası, ilerleme kaydı, bölüm seçme ekranı.
- Oyun içinde (runtime) bölüm üretme.

## Kaçınılacaklar (çalışsa bile başarısızlık sayılır)

- Kilitli (çözülemez) bir bölümün oyuna girmesi.
- Oyundaki yol kontrolü ile üreticinin farklı sonuç vermesi (örneğin fizik raycast'ın, hareket eden yolcuyu görüp yanlış "dolu" demesi).

## Kısıtlar

- Izgara 8 satır × 4 sütun. `r = 0` ekranın üst ucu (Iskele_Ust tarafı), `r = 7` alt ucu, `c = 0` sol iskele (Iskele_Sol) tarafı. Hücre merkezleri Ferry.blend içindeki `Slot_r_c` empty'leri.
- Yolcular güverteden ekranın soluna, sağına ve altına çıkar; üst uç kapalı. Güverteden çıktıktan sonra iskeleye yürüme mevcut trigger akışıyla olur, ızgara mantığını ilgilendirmez. Yönler yalnızca **Down, Left, Right**.
  - Down: aynı sütunda `r+1 … rows-1` boş olmalı (ekranın altına doğru).
  - Left: aynı satırda `c-1 … 0` boş olmalı.
  - Right: aynı satırda `c+1 … cols-1` boş olmalı.
- Kod ve isimler İngilizce.

## Yaklaşımlar

1. **Elle tasarla + doğrula.** Tam kontrol, ama her bölüm emek ister.
2. **Oyun içinde rastgele üret.** Sonsuz bölüm, ama bölüm görülemez, zorluk eğrisi kontrolsüz.
3. **Editörde üret, kaydet, elle düzelt + doğrula.** Seçilen yaklaşım. Hızlı üretim, zorluk seçilebilir, elle değişiklikler de kontrol edilir.

## Tasarım

### Bölüm verisi: `LevelData` (ScriptableObject)

- `rows`, `cols` (varsayılan 8, 4)
- `cells`: `rows*cols` uzunluğunda `Direction` dizisi; `Direction { None, Down, Left, Right }`.
- Dosyalar: `Assets/Levels/Level_001.asset` …

### Çözücü / üretici: `LevelSolver` (saf C#, Unity'den bağımsız)

- `IsPathClear(grid, r, c)`: yukarıdaki yön kurallarına göre.
- `Solve(grid) -> (bool solvable, int depth, List<(r,c)> stuck)`: açgözlü döngü.
- `Generate(rows, cols, passengerCount, minDepth, maxDepth, seed) -> grid`:
  - **Ters yerleştirme**: boş ızgaraya yolcuları tek tek koy. Rastgele boş hücre ve rastgele yön seç; yeni yolcu ancak *o anki* ızgarada yolu boşsa yerleşir. Oyundaki çözüm bu sıranın tersidir, bu yüzden sonuç her zaman çözülebilir.
  - Hiçbir hücreye geçerli yön kalmazsa ya da depth aralık dışındaysa, yeni seed ile tekrar dene (deneme sınırı var). Sınırda depth'i hedefe en yakın sonucu döndür ve uyar.
  - Her üretimin sonunda yine de `Solve` çalıştırılır (kendi kendini doğrulama).
- EditMode testleri: bilinen kilitli düzen (karşı karşıya iki yolcu) çözülemez; boş ızgara çözülebilir; 100 farklı seed ile üretilen her bölüm çözülebilir ve istenen yolcu sayısında.

### Editör: `LevelDataEditor` (custom inspector)

- 8×4 buton ızgarası; her buton yolcunun yönünü gösterir (boş, ↓, ←, →). Tıklayınca sırayla değişir.
- Generate paneli: yolcu sayısı, min/max depth, seed (boşsa rastgele), "Generate" butonu.
- "Validate" sonucu her zaman görünür: "Çözülebilir, depth N" ya da "KİLİTLİ" ve kilitli hücreler kırmızı.
- Değişiklikler Undo ile geri alınabilir ve asset kaydedilir.

### Oyun içi: `LevelLoader` + mevcut script'lerde değişiklik

- `LevelLoader`: `LevelData level` ve `Passenger` prefab alanları. Start'ta her dolu hücre için yolcu üretir, `FerryGrid.Place` ile slot'a koyar, yönüne çevirir. Yön, komşu slot'ların dünya pozisyonlarından hesaplanır (eksen tahmini yok).
- Oyun açılırken `LevelSolver.Solve` ile bölüm bir kez daha doğrulanır; kilitliyse hata loglanır.
- `Passenger`: kendi `r, c, Direction` bilgisini tutar. `ChechForward` fizik raycast yerine `FerryGrid` üzerinden `LevelSolver.IsPathClear` kullanır. Yol boşsa önce ızgaradan çıkar (`FerryGrid.Remove`), sonra mevcut yürüme / `Right`-`Left` dönüşü / `Destroy` akışı aynen çalışır. Doluysa mevcut kamera titremesi.
- `FerryGrid`: güverte boşalınca `OnCleared` olayı (UnityEvent). Can ve kazanma ekranı ileride buna bağlanır.

## Builder'a bırakılanlar

- Deneme sınırı, varsayılan depth aralığı gibi sayısal varsayılanlar.
- Inspector'ın görsel düzeni.
- Yolcuların sahnede `Slot`'a mı yoksa ayrı bir kök objeye mi parent'lanacağı (yürürken slot'tan ayrılmaları gerekir).

## Kararlar (onaylandı)

- Yönler Down/Left/Right: yolcular güverteden sola, sağa ve ekranın altına çıkar (kullanıcı düzeltmesi).
- Yol kontrolü fizik raycast'tan ızgara mantığına taşınıyor; `hitLayers` artık bu kontrol için kullanılmıyor.
- Can sistemi bu işin dışında, sonraki adım.
