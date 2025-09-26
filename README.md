# WarRumble Unity Starter (Auth + Home)

This starter contains:
- **Net**: `NetworkSession`, `ApiClient`, `WsClient`
- **UI**: `LoginController`, `HomeScreenController`, `MenuButton`, `SceneLoader`
- **SO**: `HomeMockData` ScriptableObject
- **Editor**: `StarterGenerator` — generates **Login.unity**, **Home.unity**, and a **MenuButton** prefab with a single click.

## How to use
1. Download & unzip this folder.
2. Open Unity Hub → **Add project from disk** → select the unzipped folder.
3. When the project opens:
   - Go to **File → Build Settings** and add the generated scenes (after generation): `App`, `Login`, `Home`.
4. Generate the UI:
   - Menu **Tools → WarRumble → Generate Starter UI**.
   - This creates:
     - `Assets/Scenes/App.unity` (bootstrap with `NetworkSession`),
     - `Assets/Scenes/Login.unity` (username/password login UI),
     - `Assets/Scenes/Home.unity` (top bar, banner, grid menu),
     - `Assets/Prefabs/MenuButton.prefab`.
5. In **Project Settings → Player**:
   - **Active Input Handling**: *Input Manager (Old)*.
   - **ApiClient base URL**: set in **NetworkSession** component in `App.unity` (defaults included).
6. Press **Play** in Editor and use **mock data** toggle on the `HomeScreenController` to preview without the network.
7. Android note: If your API is HTTP (not HTTPS), set cleartext traffic in a custom manifest or switch to HTTPS.

> All UI is regular Unity UI (Canvas + TextMeshPro + Buttons), fully editable in the Editor.

## Folder layout
- `Assets/Scripts/Net` — networking
- `Assets/Scripts/UI` — gameplay UI logic
- `Assets/Scripts/SO` — ScriptableObjects (mock data)
- `Assets/Editor` — generator that builds the scenes & prefabs

Enjoy!
