# 🧭 GPS Marker for The Long Dark

A professional-grade navigation enhancement for **The Long Dark**, bringing a modern GPS experience to the frozen wasteland. This mod unlocks and repurposes the hidden internal tracking system to provide real-time location and orientation on your map.

---

### 🌟 Features

* **📍 Real-Time Tracking**: Displays a high-visibility player icon on your region map.
* **🧭 Orientation Sensing**: The icon rotates dynamically to show exactly which direction you are facing.
* **🔍 Auto-Center**: Automatically focuses the map on your current position the moment you open it.
* **🏠 Indoor Smart-Hide**: Automatically hides the GPS marker when you are inside buildings to preserve immersion.
* **🗺️ Regional Focus**: Intelligently disables tracking while viewing the World Map to avoid UI clutter.
* **🎨 Fully Customizable**: Change colors, scale, and toggle features via an in-game menu.

---

### 🛠️ Requirements

To run this mod, you must have the following installed:

1.  **[MelonLoader](https://melonwiki.xyz/)**: The universal mod loader for Unity games.
2.  **[ModSettings](https://github.com/DigitalzombieTLD/ModSettings/releases/)**: Required for the in-game configuration menu.

---

### 🚀 Installation

1.  Ensure **MelonLoader** is installed in your *The Long Dark* directory.
2.  Download the `GPSMarker.dll`.
3.  Place the `.dll` file into your game's `Mods` folder.
4.  Launch the game!

---

### ⚙️ Configuration

Access the settings by navigating to:
**Options** ➔ **Mod Settings** ➔ **GPS Marker Settings**

| Setting | Description |
| :--- | :--- |
| **Enable GPS** | Master switch to turn the marker on or off. |
| **Icon Scale** | Adjust the size of the player arrow (Default: 1.2). |
| **Marker Color** | Choose between Cyan, Green, Red, Yellow, White, or Magenta. |
| **Auto-Center** | Toggle whether the map snaps to your location on open. |
| **Hide Indoors** | Toggle GPS visibility in indoor environments. |

---

### 📜 Technical Details

This mod utilizes **Harmony Patches** to hook into the game's `Panel_Map` system. It leverages internal methods like `WorldPositionToMapPosition` to ensure pixel-perfect accuracy across all regions, including DLC areas.

---

### 👤 Author
Created with ❄️ by **BisterSelim**
