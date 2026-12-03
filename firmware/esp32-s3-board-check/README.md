# Kiem tra ESP32-S3-N16R8 bang Arduino IDE

Sketch nay kiem tra ket noi USB Serial, dung luong Flash va PSRAM truoc khi gan
camera hoac dau doc ma vach.

## Cau hinh Arduino IDE

1. Cai board package `esp32 by Espressif Systems` trong Boards Manager.
2. Mo file `esp32-s3-board-check.ino`.
3. Chon board dung voi ten in tren bo mach. Neu bo khong co profile rieng, chon
   `ESP32S3 Dev Module`.
4. Dat `Flash Size` thanh `16MB`.
5. Dat `PSRAM` thanh `OPI PSRAM`.
6. Bat `USB CDC On Boot` neu nap va xem Serial qua cong USB native cua ESP32-S3.
7. Chon dung cong COM, bam Upload, sau do mo Serial Monitor o `115200 baud`.

Ket qua mong doi:

```text
Flash 16 MB : PASS
PSRAM 8 MB  : PASS
Board memory is ready for the next firmware step.
```

Neu khong thay cong COM, giu nut `BOOT`, bam nhanh `RESET`, tha `BOOT`, sau do
thu Upload lai.

## Thong tin can co cho buoc tiep theo

- Ten day du in tren board/module, vi du `ESP32-S3-DevKitC-1` hoac ten board camera.
- Camera/dau doc dang dung va cach ket noi (`OV2640`, UART, USB, ...).
- Firmware can chi tra cuu san pham hay con cap nhat nhap/xuat kho.
- Dia chi website/API ma ESP32 se ket noi.
