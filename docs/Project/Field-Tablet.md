[Home](../Home.md) / [Project](../Project.md) / Field Tablet <!-- wikidown:breadcrumb -->

# Field Tablet

The CUBOT TAB KingKong 2 is the reference Android tablet for testing TenTrees in the field.

## Physical tablet

| Specification | CUBOT TAB KingKong 2 |
| --- | --- |
| Operating system | Android 14 (API 34) |
| Display | 10.95-inch IPS capacitive touchscreen, 1200 × 1920 pixels in portrait and 1920 × 1200 in landscape |
| Processor | MediaTek Helio G99, eight cores |
| Memory | 8 GB physical RAM with up to 8 GB of extended memory |
| Storage | 256 GB internal storage with microSD support via the shared SIM slot |
| Battery | 20,400 mAh, with a 33 W charger |
| Cameras | 32 MP front, 64 MP rear |
| Positioning | GPS, GLONASS, Galileo, BeiDou, and assisted GPS |
| Connectivity | 4G LTE, 2.4 GHz and 5 GHz Wi-Fi, Bluetooth 5.2 |
| Sensors | Accelerometer, gyroscope, compass, and light sensor |
| Size and weight | 273.8 × 181.4 × 16.8 mm, 1,055 g |

Source: [CUBOT’s official TAB KingKong 2 specifications](https://cubot.net/tablet/TAB-KingKong-2-specs?l=en-us).

## Emulator and field testing

For Android Studio layout and location-flow tests, use an Android 14 tablet AVD with a 1200 × 1920 display, 213 dpi as an approximation, 8 GB RAM, and simulated GPS. The local test AVD ran with six virtual CPU cores and an 8 GB data partition. Test portrait and landscape and check the browser's actual CSS viewport, which depends on display scaling and browser controls.

Use simulated coordinates to test location permissions, saving, and the garden map. Check GPS acquisition time and reported accuracy outdoors on the physical tablet. See [Garden Location Mapping](../Specifications/Garden-Location-Mapping.md).
