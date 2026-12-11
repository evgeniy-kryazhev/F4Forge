# Dear Modding UI

This optional native module connects at F4SE `kPostPostLoad` to an installed
`DearModdingUI.dll` exposing ABI 2.2, as in Dear Modding UI 0.2.5. It uses the
public C ABI and the shared F4Forge channel. Neither the Dear Modding UI DLL nor
its MCM bridge is included in F4Forge.

## Channel contract

| Method | Arguments |
| --- | --- |
| `dmui.status` | `null`; returns `available`, `state`, `registrationOpen`, and the negotiated `abi` when connected |
| `dmui.client.register` | `owner`, `label`, optional `icon` |
| `dmui.category.register` | `owner`, `id`, `label`, optional `order`, `icon` |
| `dmui.page.register` | `owner`, `id`, `label`, optional `category`, `summary`, `order`, `icon`, `fields` |
| `dmui.page.update` | `owner`, `id`, `fields`; replaces the page's controls and values |
| `dmui.client.release` | `owner`; disables the owner's pages and discards pending registration and edits |

Successful mutation requests return `true`. Register the client first and its
categories before pages that reference them. A page without a category appears
under its client without a category. IDs use ASCII letters, digits, `.`, `_` or
`-`. Category and page IDs are scoped to the client. Labels can use UTF-8.

Registration requests sent before `kPostPostLoad` are queued. The module submits
them in client, category, then page order. New registrations are possible only
while the host registration window is open. Existing page contents can be
updated after the window closes. Re-registering an existing ID requires the
same metadata. DMUI retains registered pages for the process lifetime; releasing
a client leaves its pages inactive until they receive new contents.

Example `dmui.page.register` arguments:

```json
{
  "owner": "my-plugin",
  "id": "general",
  "category": "gameplay",
  "label": "General",
  "fields": [
    { "id": "enabled", "label": "Enabled", "type": "bool", "value": true },
    { "id": "limit", "label": "Limit", "type": "int", "value": 10, "min": 1, "max": 20 },
    {
      "id": "mode",
      "label": "Mode",
      "type": "choice",
      "value": "normal",
      "options": [
        { "id": "normal", "label": "Normal" },
        { "id": "fast", "label": "Fast" }
      ]
    }
  ]
}
```

Controls support `bool`, signed 32-bit `int` sliders, `float` sliders, and
single `choice` selections by option ID. `int` and `float` sliders require
`min` and `max` within half the type's numeric range. The `dmui.setting.changed`
notification is published on the game thread with `owner`, `page`, `setting`,
and `value`. Replacing page contents or releasing the client discards edits
that have not yet been delivered. Persistence remains the owner's responsibility.
