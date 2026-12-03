#include <Arduino.h>
#include <ArduinoJson.h>
#include <HTTPClient.h>
#include <WiFi.h>
#include <WiFiClientSecure.h>

namespace {
constexpr char kWifiSsid[] = "TEN_WIFI";
constexpr char kWifiPassword[] = "MAT_KHAU_WIFI";
constexpr char kServerBaseUrl[] = "https://TEN-WEBSITE-AZURE";
constexpr char kDeviceId[] = "esp32-kho-01";
constexpr char kDeviceApiKey[] = "THAY_BANG_KHOA_IOT";

constexpr uint8_t kRgbPin = 48;
constexpr uint8_t kBrightness = 24;
constexpr uint32_t kPollIntervalMs = 1000;
constexpr uint32_t kSignalDurationMs = 2500;
constexpr uint32_t kWifiRetryIntervalMs = 10000;

WiFiClientSecure secureClient;
uint32_t lastPollMs = 0;
uint32_t lastWifiAttemptMs = 0;
uint32_t signalUntilMs = 0;
long long lastSequence = -1;
bool firstResponse = true;
bool showingError = false;

void setRgb(uint8_t red, uint8_t green, uint8_t blue) {
  rgbLedWrite(kRgbPin, red, green, blue);
}

void showTemporarySignal(const char* state) {
  if (strcmp(state, "TimThay") == 0) {
    setRgb(0, kBrightness, 0);
    Serial.println("SCAN: Product found - GREEN");
  } else if (strcmp(state, "KhongTimThay") == 0) {
    setRgb(kBrightness, 0, 0);
    Serial.println("SCAN: Product not found - RED");
  } else {
    return;
  }

  showingError = false;
  signalUntilMs = millis() + kSignalDurationMs;
}

void showServerError(const String& message) {
  if (!showingError) {
    Serial.println(message);
    setRgb(kBrightness, kBrightness / 2, 0);
    showingError = true;
  }
}

void connectWifi() {
  Serial.printf("Connecting to Wi-Fi: %s\n", kWifiSsid);
  setRgb(0, 0, kBrightness);
  WiFi.mode(WIFI_STA);
  WiFi.begin(kWifiSsid, kWifiPassword);
  lastWifiAttemptMs = millis();
}

void pollServer() {
  const String url = String(kServerBaseUrl) +
                     "/api/iot/thiet-bi/trang-thai?maThietBi=" + kDeviceId;
  HTTPClient http;
  if (!http.begin(secureClient, url)) {
    showServerError("SERVER: Cannot start HTTPS request");
    return;
  }

  http.addHeader("X-Device-Key", kDeviceApiKey);
  const int statusCode = http.GET();
  if (statusCode != HTTP_CODE_OK) {
    showServerError("SERVER: HTTP " + String(statusCode));
    http.end();
    return;
  }

  JsonDocument json;
  const DeserializationError jsonError = deserializeJson(json, http.getString());
  http.end();
  if (jsonError) {
    showServerError("SERVER: Invalid JSON response");
    return;
  }

  const long long sequence = json["phien"] | 0;
  const char* state = json["trangThai"] | "Cho";
  const char* barcode = json["maVach"] | "";

  if (showingError) {
    showingError = false;
    setRgb(0, 0, 0);
  }

  if (firstResponse) {
    firstResponse = false;
    lastSequence = sequence;
    Serial.printf("SERVER: Connected, current sequence=%lld\n", sequence);
    return;
  }

  if (sequence > lastSequence) {
    lastSequence = sequence;
    Serial.printf("SERVER: New scan, barcode=%s, state=%s\n", barcode, state);
    showTemporarySignal(state);
  }
}
}  // namespace

void setup() {
  Serial.begin(115200);
  delay(500);

  // Prototype mode: HTTPS is encrypted but the server certificate is not verified.
  // Add the Azure root CA with setCACert() before production use.
  secureClient.setInsecure();
  connectWifi();
}

void loop() {
  const uint32_t nowMs = millis();

  if (WiFi.status() != WL_CONNECTED) {
    if (nowMs - lastWifiAttemptMs >= kWifiRetryIntervalMs) {
      WiFi.disconnect();
      connectWifi();
    }
    delay(10);
    return;
  }

  if (signalUntilMs != 0 && static_cast<int32_t>(nowMs - signalUntilMs) >= 0) {
    signalUntilMs = 0;
    setRgb(0, 0, 0);
  }

  if (nowMs - lastPollMs >= kPollIntervalMs) {
    lastPollMs = nowMs;
    pollServer();
  }

  delay(10);
}
