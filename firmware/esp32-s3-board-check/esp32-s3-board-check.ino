#include <Arduino.h>

namespace {
constexpr uint32_t kSerialBaudRate = 115200;
constexpr uint32_t kSerialWaitMs = 3000;
constexpr uint32_t kHeartbeatIntervalMs = 5000;
constexpr size_t kExpectedFlashBytes = 16U * 1024U * 1024U;
constexpr size_t kExpectedPsramBytes = 8U * 1024U * 1024U;

uint32_t lastHeartbeatMs = 0;

void printSize(const char* label, size_t bytes) {
  Serial.printf("%-12s: %.2f MB (%u bytes)\n",
                label,
                static_cast<double>(bytes) / (1024.0 * 1024.0),
                static_cast<unsigned int>(bytes));
}

void printBoardReport() {
  Serial.println();
  Serial.println("=== MyPhamAI ESP32-S3 board check ===");
  Serial.printf("Chip        : %s, revision %d, %d core(s)\n",
                ESP.getChipModel(),
                ESP.getChipRevision(),
                ESP.getChipCores());
  Serial.printf("CPU         : %u MHz\n", ESP.getCpuFreqMHz());

  const size_t flashBytes = ESP.getFlashChipSize();
  const size_t psramBytes = ESP.getPsramSize();
  printSize("Flash", flashBytes);
  printSize("PSRAM", psramBytes);
  printSize("Free heap", ESP.getFreeHeap());
  printSize("Free PSRAM", ESP.getFreePsram());

  const bool flashOk = flashBytes >= kExpectedFlashBytes;
  const bool psramOk = psramBytes >= kExpectedPsramBytes;
  Serial.printf("Flash 16 MB : %s\n", flashOk ? "PASS" : "WARN");
  Serial.printf("PSRAM 8 MB  : %s\n", psramOk ? "PASS" : "WARN");

  if (!flashOk || !psramOk) {
    Serial.println("Check Tools > Flash Size and Tools > PSRAM in Arduino IDE.");
  } else {
    Serial.println("Board memory is ready for the next firmware step.");
  }
  Serial.println("=====================================");
}
}  // namespace

void setup() {
  Serial.begin(kSerialBaudRate);

  const uint32_t waitStartedMs = millis();
  while (!Serial && millis() - waitStartedMs < kSerialWaitMs) {
    delay(10);
  }

  printBoardReport();
  lastHeartbeatMs = millis();
}

void loop() {
  const uint32_t nowMs = millis();
  if (nowMs - lastHeartbeatMs >= kHeartbeatIntervalMs) {
    lastHeartbeatMs = nowMs;
    Serial.printf("RUNNING | uptime=%lu s | free_heap=%u | free_psram=%u\n",
                  static_cast<unsigned long>(nowMs / 1000U),
                  static_cast<unsigned int>(ESP.getFreeHeap()),
                  static_cast<unsigned int>(ESP.getFreePsram()));
  }

  delay(10);
}
