# ESP32-S3 bao hieu ket qua quet ma vach

## Luong hoat dong

1. Nhan vien quet ma vach bang camera dien thoai tai trang tra cuu, nhap kho
   hoac xuat kho.
2. Website phat trang thai `TimThay` hoac `KhongTimThay` cho thiet bi
   `esp32-kho-01`.
3. ESP32 goi API moi giay va dieu khien LED WS2812 tren GPIO48.

Trang thai LED:

- Xanh duong: dang ket noi Wi-Fi.
- Xanh la trong 2,5 giay: tim thay san pham.
- Do trong 2,5 giay: khong tim thay san pham.
- Vang: khong goi duoc API.

## Cau hinh website

Khong luu khoa IoT that trong Git. O may phat trien, chay:

```powershell
dotnet user-secrets set "IoT:ApiKey" "TAO-MOT-KHOA-DAI-KHO-DOAN" --project .\MyPhamAI\MyPhamAI.csproj
```

Tren Azure App Service, tao Application setting:

```text
IoT__ApiKey=TAO-MOT-KHOA-DAI-KHO-DOAN
```

Co the doi ma thiet bi bang setting `IoT__DefaultDeviceId`. Gia tri nay phai
giong `kDeviceId` trong firmware.

## Cau hinh Arduino

1. Cai thu vien `ArduinoJson` trong Library Manager.
2. Mo `firmware/esp32-s3-myphamai-signal/esp32-s3-myphamai-signal.ino`.
3. Thay `kWifiSsid`, `kWifiPassword`, `kServerBaseUrl` va `kDeviceApiKey`.
4. `kDeviceApiKey` phai giong `IoT__ApiKey` tren website.
5. Nap code qua cong `COM`, mo Serial Monitor o 115200 baud.

Firmware dang dung `setInsecure()` de don gian hoa thu nghiem HTTPS. Truoc khi
dua vao su dung that, can gan root CA cua may chu Azure bang `setCACert()`.

## API thiet bi

```http
GET /api/iot/thiet-bi/trang-thai?maThietBi=esp32-kho-01
X-Device-Key: <IoT ApiKey>
```

API tra ve `phien`, `trangThai`, `maVach` va `thoiDiem`. ESP32 chi phat LED khi
`phien` tang, vi vay mot ket qua quet khong bi bao lai nhieu lan.

## Cac man hinh da ho tro bao hieu

- `/Admin/QuetMaVachs`: xanh khi tim thay, do khi ma khong ton tai.
- `/Admin/PhieuNhaps/Tao`: xanh khi san pham duoc chon de nhap kho, do khi ma
  khong hop le hoac san pham khong duoc phep nhap.
- `/Admin/PhieuXuats/Tao`: xanh khi san pham co ton kha dung, do khi khong the
  chon san pham de xuat.
- Man hinh xuat kho don hang: xanh cho moi don vi san pham duoc chap nhan; do
  khi ma khong thuoc don hoac da quet du so luong.
