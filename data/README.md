# Data

The telemetry file shared by the tests and the samples. It is a normal Git file (no Git LFS), so a
plain clone has everything needed to build the repository and run every test.

| File | Contents | Used by |
|------|----------|---------|
| `roadatlanta_2025.ibt` | 6 second IBT file, 1 lap (454 KB) | every test project and the samples' launch profiles |

Keep files here small: anything in `data/` is downloaded by every clone and fork. To try a sample
on a longer session, pass the path of any IBT file from your own `Documents/iRacing/telemetry`
folder.
