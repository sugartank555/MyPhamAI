#include <Arduino.h>

namespace {
constexpr uint8_t kRgbPin = 48;
constexpr uint8_t kBrightness = 24;
constexpr uint32_t kStateDurationMs = 2000;

enum class SignalState {
  Connecting,
  ProductFound,
  ProductNotFound,
  ServerError,
  Off
};

void setSignal(SignalState state) {
  switch (state) {
    case SignalState::Connecting:
      rgbLedWrite(kRgbPin, 0, 0, kBrightness);
      Serial.println("SIGNAL: Connecting - BLUE");
      break;
    case SignalState::ProductFound:
      rgbLedWrite(kRgbPin, 0, kBrightness, 0);
      Serial.println("SIGNAL: Product found - GREEN");
      break;
    case SignalState::ProductNotFound:
      rgbLedWrite(kRgbPin, kBrightness, 0, 0);
      Serial.println("SIGNAL: Product not found - RED");
      break;
    case SignalState::ServerError:
      rgbLedWrite(kRgbPin, kBrightness, kBrightness / 2, 0);
      Serial.println("SIGNAL: Server error - YELLOW");
      break;
    case SignalState::Off:
      rgbLedWrite(kRgbPin, 0, 0, 0);
      Serial.println("SIGNAL: Off");
      break;
  }
}
}  // namespace

void setup() {
  Serial.begin(115200);
  delay(500);
  Serial.println("ESP32-S3 RGB signal test on GPIO48");
}

void loop() {
  setSignal(SignalState::Connecting);
  delay(kStateDurationMs);

  setSignal(SignalState::ProductFound);
  delay(kStateDurationMs);

  setSignal(SignalState::ProductNotFound);
  delay(kStateDurationMs);

  setSignal(SignalState::ServerError);
  delay(kStateDurationMs);

  setSignal(SignalState::Off);
  delay(kStateDurationMs);
}
