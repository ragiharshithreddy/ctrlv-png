# Publishing & `irm` Setup Guide

Right now, this repo is set up for **direct GitHub + PowerShell `irm` install** with zero extra release overhead. **Winget** (and Scoop) are parked as **upcoming** and can be added whenever you're ready.

## Step 1: Create your GitHub repo & push
1. Create a new public repository on GitHub (for example, `ctrlv-png`).
2. Open PowerShell inside this folder (`C:\Users\rhr\Documents\winget`) and run:

```powershell
git init
git add .
git commit -m "Initial commit: Ctrl+V PNG"
git branch -M main
git remote add origin https://github.com/ragiharshithreddy/ctrlv-png.git
git push -u origin main
```

## Step 2: Set up the `irm` one-liner
1. Copy the raw file URL of `scripts/install.ps1` from your GitHub repo (using the **Raw** button on GitHub) and the raw base URL of the repo root (without a trailing slash).
2. In `scripts/install.ps1`, optionally put that raw repo base URL as the default value of `-BaseUrl`:
   ```powershell
   [string]$BaseUrl = "<your-raw-repo-base-url>"
   ```
3. Commit and push the update.
4. Put the exact `irm` one-liner in `README.md` so anyone can run it in PowerShell:
   ```powershell
   irm <your-raw-install.ps1-url> | iex
   ```

*(Tip: once everything is stable, create a git tag like `v1.0.0` and point the `irm` URL at the tag instead of `main` so installs stay predictable.)*

## Step 3: Winget & Scoop (Upcoming)
When you're ready to add `winget install` (no raw URL needed at all):
1. Build `dist\CtrlVPngWatcher.exe` by running `scripts\build.bat` (or push a `v1.0.0` tag so `.github/workflows/release.yml` builds it for you).
2. Publish a GitHub Release with `CtrlVPngWatcher.exe` and `CtrlVPngWatcher.exe.sha256`.
3. Paste the release URL and SHA-256 hash into the templates already waiting in `packaging/winget/` and `packaging/scoop/`.
4. Validate with `winget validate --manifest .\packaging\winget` and submit a PR to `microsoft/winget-pkgs`.
