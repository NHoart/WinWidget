# Contributing to WinWidget

Thanks for your interest. Contributions are welcome – as a proposal: only what
the maintainer merges is adopted. WinWidget is not an open-source project; usage
rights are defined in [`LICENSE`](LICENSE).

## Process

1. **Open an issue** (for larger changes, please do so first) so it is clear
   whether the proposal fits the app.
2. **Fork** and work on your own branch – not directly on `main`.
3. **Open a pull request** against `main`. Small, focused PRs are much faster
   to review than large mixed changes.
4. **Wait for the review.** The maintainer may accept, reject or request
   changes. A PR is a proposal, not a claim to be merged.

Only what the maintainer merges is adopted: a pull request is a proposal, and
merging is done exclusively by the maintainer. Changes to `main` are made only
by accounts with write access – that is, the maintainer.

## What makes a good PR

- The project builds with `scripts\Build.ps1` (.NET 10 SDK, Windows 11 x64)
  without new warnings.
- Existing style and structure are preserved; no unnecessary rewrites.
- No new dependencies without prior agreement.
- App data stays local; no data is sent to third parties.
- English is used for code, comments, commit messages and documentation.

## Live board check

The medium System widget has two layouts: three values and four values with
the battery. To check the rendered card after a change, install the current
build and run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Test-BoardRendering.ps1
```

The script needs Windows 11 with the Widgets Board, the app installed, and the
System widget pinned in medium size and visible on the board. CPU, RAM and
GPU must be available; the four-value capture additionally needs a battery.
Without a battery the script skips that capture and checks the three-value
layout only. The script writes the
value selection, restarts the provider that serves the board (a running
desktop host is left alone), opens the board, captures the requested
layouts to `artifacts\board-check`, restores the previous selection and
closes the board. The previous selection is kept as
`system-widget.before.json` in the output directory.

If the board shows no System card, add it via **+ → Eigene Widgets → System**
and set it to medium. If **Eigene Widgets** does not appear in the picker yet,
wait a few seconds and reopen the board with Win+W; Windows enumerates the
provider on open. The script stops with that hint instead of capturing an
empty board.

The script checks that the provider starts; the PNGs are the actual check.
Review `system-3values.png`, and `system-4values.png` when a battery is
present:

- four values: four rings, the battery state, GPU memory as `x GB`;
- three values: three rings, GPU memory as `x GB VRAM`, no battery;
- about 300 px card width at 100% scaling, no clipped labels.

The check needs an interactive desktop and is not part of CI. `-Values 3,4`
controls the order; `-OutputDirectory` writes the captures elsewhere.

## Rights to submitted contributions

By submitting a pull request (or a patch by other means) you grant the rights
holder of WinWidget an unlimited, irrevocable, worldwide, royalty-free and
transferable right to use, reproduce, modify, distribute and relicense your
contribution – including under terms other than those of this repository.

This means:

- **You keep your copyright.** It is a grant of rights, not an assignment.
- **You confirm** that you hold the rights to your contribution and can grant
  this right effectively – no third-party content, no code snippets copied from
  projects with an incompatible license.
- **Until it is merged** your contribution remains your proposal; the project
  is not obliged to use it.
- For extensive contributions, a signed Contributor License Agreement (CLA) may
  additionally be required.

If you do not agree with this, please do not submit a pull request – an issue
describing the problem still helps.

## What is not allowed

- Taking code from projects whose license does not permit it.
- Using the project's trademarks, names or design for your own publications.
- Publishing or distributing your own builds of the app (see `LICENSE`).

## Security issues

Please do not report them as a public issue, but directly to the maintainer
(github.com/NHoart).
