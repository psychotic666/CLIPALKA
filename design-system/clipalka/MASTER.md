# CLIPALKA — Турбо

Use the graphite canvas (#100F16), dark panels (#201E2A) and a lavender gradient (#DDCDFF, #C19FFF, #9969F4) with dark lettering. Use Segoe UI Black Italic for headings, top navigation and capture commands. Keep clip lists, settings fields and descriptive text in upright Segoe UI. The first-clip artwork lives in Themes/Editions.xaml.

The «Турбо» app mark uses a dark play triangle and two parallel speed lines on a lavender tile. The drawing in `Export-TurboIcon.ps1` uses wider lines at 16–24 px. Run `pwsh -STA -File design-system/clipalka/Export-TurboIcon.ps1` from the repository root to regenerate both `Assets/clipalka-icon.png` for the title bar and `Assets/clipalka.ico` for Windows, the tray and the installer.

## Capture and library

Center the three destinations in the draggable title bar. Keep the latest playable clip beside the three recent clips. Put save, record and microphone controls directly below the preview, with applied shortcuts and the live input level. The next row links to the capture source, audio device and clips directory. Separate each button from its neighbours at rest and on hover.

Use the 16° slant on the painted surfaces of primary actions and selected tabs. Keep text and controls aligned to the layout grid. Use the paired stripes and dark timecode segment on both the replay button and the replay notification. While exporting, keep a single passive notification visible. On completion, replace its spinner with a check mark and show the saved duration. Respect reduced motion and exclude overlays from capture.

Use real thumbnails and timestamps from the selected folder. Show the illustrated empty state before the first clip exists. Reserve demo clips for the render harness. Show the recording timer and stop action during capture, and the actual buffer status beside the heading.

## Settings and windows

Keep the settings categories and Save action above the scrollable form. Display the selected device, controller learning state, keyboard focus and validation errors. Minimize to the taskbar, hide to the tray on close, and retain the system high-contrast tray renderer.

## Verification

Use --render-ui to verify minimum, compact, wide and high-DPI layouts,
keyboard traversal, control bounds, hover and the actual device popup.
Verify the native capture module when packaging. Follow the Windows test
checklist for release and hardware acceptance.
