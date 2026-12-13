# Codex Launch

Run the executable in this folder to open Codex with the animation. Double-click the preview script to watch the animation while Codex is already open. Press **Esc** to skip or close a preview.

| Edition | Launcher | Preview | Minimum introduction |
| --- | --- | --- | --- |
| Astra (default) | `Astra.exe` | `Preview Astra.cmd` | 3.65 seconds |
| Classic | `Codex Launch.exe` | `Preview Animation.cmd` | 2.5 seconds |

Each package contains one edition. Keep its files together. To make a desktop shortcut, right-click the executable and choose **Send to → Desktop (create shortcut)** under **Show more options**.

## How startup works

If Codex already has a window, the launcher brings it forward immediately. Otherwise the animation runs until a visible, responsive window has settled. Codex may still be connecting when it appears. Minimizing pauses the animation. Switching to another app releases foreground coverage.

## Settings

Edit `settings.json` beside the executable. Times are in seconds.

| Setting | Default | Purpose |
| --- | --- | --- |
| `ApplicationId` | `OpenAI.Codex_2p2nqsd0c76g0!App` | Installed Windows application identity |
| `MinimumAnimationSeconds` | See edition above | Minimum introduction before alignment |
| `StableWindowSeconds` | 0.75 | How long the app window must stay responsive and in place |
| `ExpansionSeconds` | 0.28 | Time to match the app's bounds |
| `TransitionSeconds` | 1.05 | Fade into the live app |
| `MaxWaitSeconds` | 120 | Time before the launcher exits and leaves Codex running |
| `WindowWidth`, `WindowHeight` | 960, 600 | Opening size in Windows logical units |
| `ReducedMotion` | false | Show the settled illustration and use a brief fade. Windows motion settings also apply. |

The launcher runs locally on Windows 10/11 x64 with .NET Framework 4.8. It leaves model selection to Codex. For troubleshooting, use `--diagnose` to write the detected package and window bounds to `diagnostics.json` without launching the app. Technical logs are in `logs\launcher.log`.

[Project and source code](https://github.com/HenryZDev/Codex-Launch) · [MIT license](LICENSE)
