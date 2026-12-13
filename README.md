# Codex Launch

*Where stars converge, wisdom is born.*

A native Windows launcher for the Codex desktop app. In **Astra**, the default animation, a wide spiral turns above the handwritten verse. The pen pauses at the comma. As it writes “wisdom is born,” the lights gather into an eight-pointed star. The remaining stars keep orbiting through longer starts.

**Classic** keeps the original terminal mark and “Bring ideas to life.” greeting.

## Try it

Use Windows PowerShell 5.1 on Windows 10 or 11 x64 with .NET Framework 4.8. The build uses the included C# compiler. You can preview the animation without installing Codex.

```powershell
.\scripts\build.ps1
& '.\dist\Astra\Preview Astra.cmd'
```

With Codex installed, run `.\dist\Astra\Astra.exe` to launch it. To create a separate **Codex (Animated)** desktop shortcut, run `.\scripts\create-shortcut.ps1 -Desktop`. The script leaves existing shortcuts alone. It uses the executable's embedded icon, which the build obtains [locally](assets/README.md) when available.

An existing Codex window comes forward immediately. On a cold start, the splash expands to the app’s current bounds, keeps the artwork at a fixed size, then fades into the live window. The app keeps its own position and size. The launcher waits for a stable, responsive window. Codex may still be connecting when it appears.

Press **Esc** or **Skip animation** to dismiss the splash. Minimizing pauses playback. The launcher yields when you switch apps and restores coverage when Codex takes the foreground. Windows reduced motion shows the finished artwork immediately.

## Choose a design

| | Astra (default) | Classic |
| --- | --- | --- |
| Build | `.\scripts\build.ps1` | `.\scripts\build.ps1 -Classic` |
| Launcher | `dist\Astra\Astra.exe` | `dist\Codex-Launch\Codex Launch.exe` |
| Preview in that folder | `Preview Astra.cmd` | `Preview Animation.cmd` |
| Desktop shortcut | `.\scripts\create-shortcut.ps1 -Desktop` | `.\scripts\create-shortcut.ps1 -Classic -Desktop` |
| Introduction | 3.65 seconds | 2.5 seconds |

Both editions can coexist. Rebuilding keeps the `settings.json` beside each executable. New builds use the [Astra defaults](settings.json) or [Classic defaults](src/Scenes/Classic/settings.json). See [Usage and settings](docs/Usage.md) for timings, reduced motion and diagnostics.

**Upgrading from 1.4** · Your existing shortcut still opens Classic. If you already have a **Codex (Animated)** shortcut, rename it before creating the Astra shortcut or point it to `dist\Astra\Astra.exe`. The earlier `-Astra` switch still works.

## Development

The Windows host and handoff logic live in `src/`. [Astra](src/Scenes/Astra) and [Classic](src/Scenes/Classic) share that host. The first Astra build generates its sky locally from [Starlight.cs](tools/Astra/Starlight.cs) and embeds it in the executable. Playback needs no browser, video file or network service of its own.

```powershell
.\scripts\test.ps1
.\scripts\test-native.ps1
.\scripts\test-host.ps1
.\scripts\package.ps1 -SkipShortcut
```

The native and host tests briefly open disposable windows. Add `-Classic` to the build, core test, host test or package command to select Classic. Packaging writes a portable ZIP and SHA-256 checksum under `dist/`. Each archive uses the source defaults and excludes personal settings, logs and shortcuts.

Use `.\scripts\render-astra.ps1 -StillOnly` for a still. Omit `-StillOnly` to also export an eight-second, 60 fps MP4 with FFmpeg. The renderer defaults to blue-white. Use `-Palette Violet` for the violet-white preview or `-RebuildSky` to regenerate the cached sky.

## Credits and license

Developed with [OpenAI Codex](https://github.com/codex) as an AI coding co-author. The launch-animation idea was inspired by [dragon-codex-boot](https://github.com/yushua0808-cpu/dragon-codex-boot).

Source code is licensed under the [MIT License](LICENSE). OpenAI names and logos belong to OpenAI and are outside the project's license. This independent project has no affiliation with or endorsement from OpenAI.
