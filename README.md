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

### Option 1: From the repo folder (PowerShell — quickest right now)
Clone or download the repo, open PowerShell inside the folder, and run:

```powershell
git clone https://github.com/ragiharshithreddy/ctrlv-png.git
cd ctrlv-png
powershell -ExecutionPolicy Bypass -File .\scripts\install.ps1
```

Or just double-click **`scripts\Install-CtrlVPngWatcher.bat`**.

### Option 2: Direct PowerShell `irm` one-liner (once pushed to GitHub)
After pushing this repo to GitHub, open `scripts\install.ps1`, set your repo's raw URL as the default `-BaseUrl`, and share this one-liner in your README:

```powershell
irm <your-raw-install.ps1-url> | iex
```

Or pass `-BaseUrl` directly without editing `install.ps1`:

```powershell
$u = "<your-raw-repo-base-url>"; & ([scriptblock]::Create((irm "$u/scripts/install.ps1"))) -BaseUrl $u
```

*(Always read scripts before running them from the internet—this one is short, plain text, and right there in `scripts/install.ps1`.)*

### Option 3: Winget & Scoop *(Upcoming)*
Official `winget install` and `scoop install` support is planned as an upcoming update once the repo and first tagged release are live. Template manifests are parked in `packaging/` for when we're ready to submit.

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
