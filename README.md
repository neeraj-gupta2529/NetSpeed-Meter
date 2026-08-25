# NetSpeed-Meter
A lightweight, always-on-top Windows network speed monitor. Features a customizable, draggable UI designed to fit perfectly into the Windows Taskbar. Built with C# and WPF.
# Network Speed Widget

A standalone desktop utility for Windows that provides a real-time display of your current download and upload speeds. Designed to be lightweight and unobtrusive, it can be dragged anywhere on the screen and locked seamlessly into the Windows Taskbar.

## Features

* **Live Monitoring:** Accurately tracks download and upload speeds with a 1-second update interval to perfectly sync with Windows network statistics.
* **Customizable UI:** Borderless, transparent design with adjustable background and text colors. 
* **Taskbar Integration:** Compact visual footprint optimized to sit cleanly inside the standard Windows Taskbar.
* **Persistent Settings:** Remembers its physical screen coordinates and user preferences across reboots.
* **Smart Window Management:** Includes an "Always on Top" toggle, a draggable interface, and a position lock to prevent accidental movement.
* **Background Operation:** Integrates into the system tray and supports launching automatically with Windows.
* **Single Instance:** Enforces a system-wide Mutex to prevent multiple copies from running simultaneously.

## Tech Stack

* **Language:** C#
* **Framework:** .NET 8 
* **UI:** WPF (Windows Presentation Foundation)
* **System APIs:** Windows Registry (Startup), System.Net.NetworkInformation, and Windows Forms (NotifyIcon)

## Installation & Usage

1. Navigate to the **Releases** tab on the right side of this repository.
2. Download and run the `setup.exe` or `.msi` file.
3. Launch **Speed Widget** from your Windows Start Menu.
4. **Click and drag** the widget to your desired location (e.g., the bottom right of your Taskbar).
5. **Right-click** the widget directly (or the system tray icon) to open the Settings menu and lock its position.

## Building from Source

To compile this project yourself, you will need **Visual Studio 2022** with the following components installed:
* `.NET desktop development` workload.
* `Microsoft Visual Studio Installer Projects` extension.

Open the `.sln` file, set the build configuration to **Release**, and build the setup project to generate the installation files.
