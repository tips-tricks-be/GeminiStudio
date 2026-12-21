
<img width="1901" height="1015" alt="Schermafbeelding 2026-12-21 112449" src="https://github.com/user-attachments/assets/c8cb6fca-cfc4-42fe-a75a-01fea1d9dd3d" />

[▶ Bekijk de demo-video van Gemini Studio op YouTube](https://www.youtube.com/watch?v=ILi8bdDNseo)<br>
[▶ Watch the Gemini Studio demo video on YouTube](https://www.youtube.com/watch?v=ILi8bdDNseo)
# Gemini Studio

AI Image, Video, Analysis & 3D Studio — bilingual (Dutch / English) desktop app.

> **Nederlands:** Tweetalige desktop-app (NL/EN) voor AI-beeld, analyse, video en 3D met een eigen API-sleutel.

---

## Features / Functies

- **NL / EN switcher** in the top-right bar (saved in user settings, not overwritten on reinstall).
- **Prompt builder & presets** for images, video, and 3D workflows.
- **Session telemetry** (calls, token counts, estimated cost, and bridge port status).
- **Bring Your Own Key (BYOK):** No developer API key is bundled in the source code or installer.

## API Key & User Data / API-sleutel & gebruikersdata

- Enter your own API key inside **Settings** (*Instellingen*).
- User configuration (API key, language preference, custom presets) is stored in:
  `%LocalAppData%\GeminiStudio\`
- Reinstalling or updating the app via the installer does **not** wipe your local key or settings.

## Repository Structure / Projectstructuur

```text
├── geministudia.App/     # Desktop UI & application code
├── core/                 # Core logic & API bridge
├── plugins/              # Optional extensions
├── locales/              # nl.json & en.json translation files
├── installer.iss         # Inno Setup script (no secrets)
├── make-icon.ps1         # Icon generation script
└── GeminiStudio.sln      # Solution file
