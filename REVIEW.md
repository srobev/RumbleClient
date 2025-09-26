# Unity Home Screen Gap Analysis

## Summary
This document captures the key functional gaps in the current Unity home screen implementation compared to the Ebiten/Go client.

## Missing or Incomplete Features
1. **Settings entry point** – `HomeScreenController` serializes a `settingsBtn` but never wires it to any behaviour, so players cannot open the system/settings panel that exists on the Go client. Hook this button up to whatever modal/scene your Ebiten build exposes (e.g. audio toggles, account management, logout).
2. **Menu actions** – The Play/Armies/Decks/Shop/Replays buttons only receive static labels and icons from the theme; no click callbacks are assigned. They need to trigger the same flows as the Go client (scene loads, dialogs, or network requests).
3. **Dynamic home spec** – The Go client drives layout, banner, menu badges, and news feed from server-side data. The Unity client should request the equivalent home-spec payload after login and call into `HomeApplier` (or similar) instead of relying on a baked ScriptableObject.
4. **News ticker data** – `HomeScreenController.Apply` supports a scrolling ticker but the Unity client never calls it with live data. Fetch the news lines returned alongside the home spec and populate `NewsTicker`.
5. **Hero banner art** – Only theme-provided sprites are used at the moment. If the Go client rotates banner art from CDN URLs you need to extend `LoadImages` to pull a banner sprite, not just the avatar.
6. **Badge counts / notifications** – `MenuButton.Setup` can surface badge text, yet no badge strings are supplied. Surface the same unread counts (quests ready, new deck items, unclaimed rewards) that the Go client shows.
7. **WebSocket handling** – Incoming messages are assumed to be `PlayerProfile` JSON. The Go client likely receives other home updates (news refresh, store timers). Add a message envelope/dispatcher so non-profile payloads do not get dropped.
8. **Theme/runtime styling** – `HomeApplier` and `ApplyTheme` only run in-editor right now. Load the theme palette/fonts that the Go client uses (or include them in the home spec) and apply them during play mode so Unity matches the shipped visuals.
9. **Graceful network error UX** – Failures from `GetProfileAsync` only log errors; the home screen never surfaces reconnect prompts or offline messaging. Mirror the Go client’s retry/backoff UX so players can recover.
10. **Session persistence** – Ensure JWT/profile survive app restarts the same way the Go version persists session cookies (PlayerPrefs/secure storage) so users stay logged in.

## Suggested Next Steps
- Expose an authenticated `/home` (or similar) endpoint on the server that returns profile + home spec + news in one call, and hydrate the Unity scene with it.
- Introduce a small presenter/service layer that owns home state (profile, news, buttons) and feeds both the UI and WebSocket handlers, keeping the MonoBehaviours lightweight.
- Parity-test every widget against the Go client: text copy, iconography, animation speed, button order, hover states.