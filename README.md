# Ctrl+V PNG

> Stop opening MS Paint just to save a meme.

**Ctrl+V PNG** is a tiny, zero-dependency Windows utility that lets you copy an image from your browser, press **`Ctrl + V`** inside any File Explorer folder (or on the Desktop), and immediately get a **Save As `.png`** dialog pointed at that exact folder.

Normal `Ctrl + V` for files, folders, and text keeps working like nothing ever happened.

---

## Why This Exists

Every Windows user knows the ritual:
1. Copy an image from the web.
2. Open File Explorer.
3. Press `Ctrl + V`.
4. Stare at the void. Nothing happens.
5. Sigh, open MS Paint, paste, press `Ctrl + S`, pick PNG, navigate to the folder you were *already* in, question your life choices.

We skipped steps 4 and 5.

## Features

- **Real `Ctrl + V` in any folder** — Works inside File Explorer and on the Desktop.
- **Mind-reading restraint** — Stays out of the way when you're renaming a file, typing in the address bar, using the search box, or pasting regular files/text.
- **Save As dialog, pre-filled** — Defaults to the folder you're looking at, `.png` format, and a timestamped filename (`image_YYYYMMDD_HHMMSS.png`).
- **System tray icon** — Right-click the tray icon in the bottom-right corner and hit **Exit** whenever you want a break.
- **Zero third-party dependencies** — Pure Windows (.NET / WinForms / `Shell.Application`). No AutoHotkey, no Electron, no 400 MB runtime.
- **Per-user install** — Installs to `%LOCALAPPDATA%\CtrlVPngWatcher` with no administrator rights needed.

---

## Folder Structure

```text
ctrlv-png/
├── README.md                           # You are here
├── LICENSE                             # MIT License
├── .gitignore                          # Keeps build clutter out of Git
├── src/
│   ├── CtrlVPngWatcher.cs              # Standalone C# logic (Windows hook + Save As PNG)
│   └── CtrlVPngWatcher.ps1             # Zero-build PowerShell runner
├── scripts/
│   ├── install.ps1                     # Per-user installer (supports local & -BaseUrl + -Uninstall)
│   ├── Install-CtrlVPngWatcher.bat     # Double-click installer wrapper
│   └── build.bat                       # Optional: compile to standalone .exe later
├── docs/
│   └── PUBLISHING.md                   # Repo setup & irm install guide (Winget section upcoming)
├── packaging/                          # Upcoming (Winget & Scoop templates parked for later)
└── .github/workflows/release.yml       # Upcoming (optional automated EXE release workflow)
```

---

## How to Install & Use on Windows

### Option 1: One-line PowerShell install *(Easiest — No Git needed)*
Uses only built-in Windows PowerShell. Open **PowerShell** from the Start menu and run:

```powershell
irm https://raw.githubusercontent.com/ragiharshithreddy/ctrlv-png/refs/heads/main/scripts/install.ps1 | iex
```

*(Always read scripts before running them from the internet—this one is short, plain text, and right there in `scripts/install.ps1`.)*

### Option 2: Download ZIP to Downloads *(No Git needed)*
1. On this GitHub repo page, click the green **`<> Code`** button → **Download ZIP** (it saves straight to your **Downloads** folder).
2. Open **Downloads**, right-click `ctrlv-png-main.zip`, and select **Extract All…**
3. Open the extracted `ctrlv-png-main` folder → open `scripts` → double-click **`Install-CtrlVPngWatcher.bat`**.
   *(Or open PowerShell inside that folder and run `powershell -ExecutionPolicy Bypass -File .\scripts\install.ps1`.)*
4. Done! You can safely delete the ZIP and extracted folder from Downloads afterward—the app is already installed to `%LOCALAPPDATA%\CtrlVPngWatcher`.

### Option 3: Clone with Git *(Requires Git installed)*
Only choose this option if you already have **Git** installed on Windows:

```powershell
git clone https://github.com/ragiharshithreddy/ctrlv-png.git
cd ctrlv-png
powershell -ExecutionPolicy Bypass -File .\scripts\install.ps1
```

### Option 4: Winget & Scoop *(Upcoming)*
Official `winget install` and `scoop install` support is planned as an upcoming update once the first tagged release is live. Template manifests are parked in `packaging/` for later.

---

## Install Once, Use Forever

**You only need to run the installer once.** It copies the app into `%LOCALAPPDATA%\CtrlVPngWatcher` and adds a shortcut to your Windows **Startup** folder, so it starts silently in the background every time you sign in—no need to keep running commands again and again.

- **To update later:** Just re-run Option 1 (it safely stops the old version and replaces it).
- **To pause for now:** Right-click the **Ctrl+V Image to PNG** icon in the system tray → **Exit** (it’ll come back next time you restart your PC).
- **To remove permanently:** See [Uninstall](#uninstall) below.

---

## Daily Usage

1. Right-click any image in Chrome, Edge, or Firefox → **Copy image**.
2. Click into any open folder in File Explorer (or click empty space on your Desktop).
3. Press **`Ctrl + V`**.
4. Pick a name (or mash Enter to accept the timestamped name) and hit **Save**.

---

## Uninstall

Clean removal (stops the background process, deletes the Startup shortcut, and removes `%LOCALAPPDATA%\CtrlVPngWatcher`):

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\install.ps1 -Uninstall
```

Or via batch:

```cmd
scripts\Install-CtrlVPngWatcher.bat /uninstall
```

To just pause it for the current session: right-click the **Ctrl+V Image to PNG** icon in the system tray → **Exit**.

---

## Troubleshooting

- **Nothing happens when pressing `Ctrl + V`?** Make sure the tray icon is running, that you copied an *image* (not just an image URL), and that your cursor isn't blinking inside the address bar or search box.
- **Want zero PowerShell windows or strict IT policy compatibility?** Run `scripts\build.bat` to compile `src\CtrlVPngWatcher.cs` into a standalone `dist\CtrlVPngWatcher.exe`, then run `scripts\install.ps1`—it automatically picks up the `.exe`.

## License

MIT — do cool stuff with it, just don't blame us when your `Downloads` folder fills up with 400 reaction PNGs.
