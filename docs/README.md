# Bystander 404 — WebGL build directory

This folder is what GitHub Pages serves at:

`https://pangxiuyan.github.io/Bystander404/`

`index.html` is a minimal loader that fills the browser viewport and displays the
Unity WebGL game directly (no landing page or Play button).

## Expected contents

After exporting the Unity WebGL build and copying its output here, this folder
should contain:

```
docs/
  index.html                 <- this loader page (keep as-is)
  README.md
  Build/
    Bystander404.loader.js
    Bystander404.framework.js
    Bystander404.data        (plus .data.br / .data.gz if compression is enabled)
    Bystander404.wasm        (plus .wasm.br / .wasm.gz if compression is enabled)
  StreamingAssets/           <- only if the game uses Streaming Assets
```

## How to build in Unity

1. Open the project with Unity 6000.6.1f1.
2. `File > Build Settings` → select **WebGL** → **Switch Platform**.
3. `Player Settings > Player > Product Name` → set to `Bystander404` (no spaces)
   so the generated file names match `BUILD_NAME` in `index.html`.
4. Build to a **temporary folder**, not directly into `docs/`, so Unity's default
   template does not overwrite this custom `index.html`.
5. Copy the generated `Build/` folder (and `StreamingAssets/`, if present) into
   this `docs/` folder. Leave `index.html` and `README.md` as-is.
6. Confirm `docs/Build/Bystander404.loader.js` exists and matches `BUILD_NAME`.

If the build uses a different product name, either rename the generated files to
match `BUILD_NAME`, or edit `BUILD_NAME` in `index.html`.

## Publishing

Option A — branch deploy (no workflow):

- GitHub repo → **Settings → Pages** → **Source: Deploy from a branch**,
  **Branch: main**, **Folder: /docs** → **Save**.
- Push this `docs/` folder. The site goes live at the URL above.

Option B — GitHub Actions:

- Set **Settings → Pages → Source** to **GitHub Actions**.
- Push `docs/` together with `.github/workflows/pages.yml` (already prepared).
