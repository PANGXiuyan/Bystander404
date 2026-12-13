# Echoes of Keyboards — showcase website

Static, single-page project showcase for the Bystander 404 / Echoes of Keyboards
serious game (CSS5190). Plain HTML, CSS and JavaScript with no build step and no
third-party dependencies.

## Preview locally

From this `website/` directory run any static file server, for example:

```bash
python -m http.server 5173
```

Then open <http://localhost:5173>.

## Structure

- `index.html` — page content and sections.
- `css/style.css` — theme, layout and responsive rules.
- `js/main.js` — mobile navigation, scroll spy and reveal-on-scroll.
- `assets/` — screenshots, game artwork and favicon.

## Netlify (new site)

- Base directory: `website`
- Publish directory: `website`
- Build command: *(leave empty — no build step)*

The playable game remains a separate deployment at
<https://bystander404.netlify.app>.
