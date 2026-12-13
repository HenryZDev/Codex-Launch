# Local icon assets

When available, the build reads the icon from your installed Codex desktop app
and generates `chatgpt.ico` and `launcher.ico` here. The executable embeds
the icon for use by shortcuts. Git ignores both files. If Codex or its icon
is missing, the launcher builds with the default executable icon.

To use an icon you supply yourself, run:

```powershell
.\scripts\make-icon.ps1 -IconPath 'C:\path\to\your-icon.ico'
.\scripts\build.ps1
```

OpenAI names, logos and icons belong to OpenAI. Their use is subject to
[OpenAI's brand guidelines](https://openai.com/brand/), separately from the
source-code license.
