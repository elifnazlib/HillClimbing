# BCA605 - HW1: Hill Climbing

Hill Climbing algoritmasını simüle eden bir Unity 2D URP projesi.



## Algoritma hakkında

Birden fazla yerel maximum ve belirli bir global maximum üreten bir fonksiyon kullanıldı:

```
f(x) = sin(x) + 0.3 * sin(2.7x) - 0.1 * sin(7.9x)
```

Fonksiyon x = [0, 10] aralığında `pointCount = 100` ayrık noktaya bölündü ve `LineRenderer` bileşeni kullanılarak 2D düzlemde çizdirildi.

Algoritma ile mevcut indexin sadece sol (i - 1) ve sağ (i + 1) komşuları kontrol edilir. Yalnızca daha yüksek bir komşu bulunursa oraya geçilir, bulunamazsa tepeye ulaştığı varsayılıp durulur.

Tek rastgele başlangıçta rastgele tek bir noktadan başlar ve yerel bir tepeye tırmanıp orada takılır.
Birden fazla rastgele başlangıçta sabit bir seed üzerinden 20 farklı başlangıç noktasından bağımsız tırmanışlar yapılır. Ziyaret edilen her tepeye bir işaretçi (`peakMarker`) bırakılır ve ulaşılan global en yüksek tepe (`globalBestCircle`) yeşil çember ile gösterilir.



## Sonuçlar

> <img width="480" height="270" alt="landscape" src="https://github.com/user-attachments/assets/fb75c89c-f7d6-455a-8975-0e03346244fb"/>
>
> Landscape, yerel tepelerdeki işaretçiler ve global zirve



## Loglar

> <img width="480" height="270" alt="comparison" src="https://github.com/user-attachments/assets/eacddd67-b012-4ce7-8ea7-f24422d4a606" />
>
> Farklı zamanlarda çalıştırılan algoritmanın aynı seed değeriyle (seed = 569) aynı sonuçları üretmesi



## Projeyi çalıştırmak için

- Projeyi indirdikten sonra Unity Hub üzerinden açın ve Assets/Scenes klasöründeki MainScene'i açıp editörün üst kısmındaki `Play` butonuna basın.
- Algoritma çalışınca ekranda landscape çizilecek. Ve tek rastgele başlangıcı ve 20 rastgele yeniden başlatmayı tamamlayacak.
- Eğri üzerinde kırmızı işaret tekli başlatmayı, yıldız şeklindeki işaretler restart adımlarının durduğu yerleri ve yeşil işaret ise ulaşılan global maximumu gösterir.
- Konsolda her bir çalıştırmadaki sonuçları görebilirsiniz.
- Hiyerarşideki `Manager` objesine tıklayarak Inspector panelinden seed, restartCount veya pointCount gibi değerleri değiştirip farklı koşuları test edebilirsiniz.
