# ESP32-S3 RGB signal test

Sketch tests the onboard WS2812 RGB LED connected to GPIO48.

Expected sequence, two seconds per state:

1. Blue: connecting.
2. Green: product found.
3. Red: product not found.
4. Yellow: server error.
5. Off.

Use the same Arduino IDE settings as the board-check sketch:

- Board: `ESP32S3 Dev Module`
- Flash Size: `16MB`
- Flash Mode: `QIO 80MHz`
- PSRAM: `OPI PSRAM`
- Serial Monitor: `115200 baud`

The `COM` USB-C port is intended for uploading and Serial Monitor. The `USB`
port connects directly to the ESP32-S3 and is useful later for USB OTG/HID.
