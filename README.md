# Editor Extra Tools

A Unity package that bundles a collection of Editor productivity scripts to speed up your day-to-day workflow inside the Unity Editor.

## Features

### Scene View — Fast Object Placement (`FastObjectPlace`)
Keyboard and mouse shortcuts active in the Scene view:
- **Ctrl + Scroll Wheel** — Rotate selected objects on the Y axis.
- **Alt + Scroll Wheel** — Uniformly scale selected objects.
- **U** — Toggle interactive scaling mode for selected objects.
- **Alt + R** — Reset rotation of selected objects to identity.

### Transform Utilities (`EditorCopyTransformToClipboard`)
Available via the **Transform component context menu** (⋮ button in the Inspector):
- **Copy Transform To Clipboard** — Serializes local position, rotation, scale and world position/rotation to JSON and copies it to the system clipboard.
- **Paste From Clipboard (Local Transform)** — Applies the copied local position, rotation, and scale. Supports Undo.
- **Paste From Clipboard (World Transform)** — Applies the copied world position and rotation. Supports Undo.

### Randomize Transform (`RandomizeTransforms`)
Available via **CONTEXT/Transform/Randomize Transform**:
- Opens an Editor window to apply random offsets to position, rotation, and scale of the selected objects.
- Supports **Keep Aspect** mode for uniform scale randomization.
- OK / Cancel buttons with full revert support.

### Group Objects (`GroupObjects`)
Available via the **GameObject menu**:
- **GameObject → Group Objects** — Creates a parent `[Group]` object at the average position/rotation of the selection and re-parents all selected objects under it. Supports Undo.
- **GameObject → Wrap Selected With Rotation Pivot** — Wraps each selected object in a dedicated `_Pivot` parent aligned to the object's Y rotation.

### Prefab Utilities (`PrefabInstanceUtils`)
Available via **GameObject → Prefab**:
- **Instantiate…** — Opens Unity's Object Picker filtered to prefabs and places the chosen prefab at the scene view pivot or under the selected transform.
- **Revert Changes** — Reverts all overrides on the selected prefab instance to its original prefab state. Supports Undo.

### GameObject Renaming (`RenameGameObjectReplacer`)
Available via **GameObject → Name**:
- **Set Name** — Opens a window to batch-rename selected objects. Supports `<name>` and `<index>` / `<i>` tokens.
- **Organize** — Sorts selected objects alphabetically by renaming them with their sorted index.
- **Organize Inverted** — Same as Organize but in reverse alphabetical order.
- **Remove Duplicate Names** — Appends `.N` suffixes to duplicated names within the selection.
- **Replace Text** — Opens a find-and-replace window for object names. Supports `<index>` / `<i>` tokens.

### Copy Asset Path (`CopyPath`)
Available via **Assets → Copy full path**:
- Copies the absolute file-system path of the selected asset to the system clipboard.

### Import External File (`FileImporter`)
Available via **Assets → Import File…**:
- Opens a file picker and copies the chosen file into the currently selected project folder.
- Prompts before overwriting an existing file.

### Create Material from Texture (`MaterialFromTexture`)
Available via **Assets → Create → Material From Texture**:
- Creates a URP Lit material pre-assigned with the selected `Texture2D` and saves it next to the texture asset.

### Convert Textures to Terrain Layers (`TextureToTerrainLayer`)
Available via **Assets → Create → Terrain → Convert Textures to Terrain Layers**:
- Converts each selected `Texture2D` into a `.terrainlayer` asset saved alongside the texture (inside a `TerrainLayers` subfolder when it exists).

### Recalculate Skinned Mesh Bounds (`RecalculateSkinnedMeshBounds`)
Available via **CONTEXT/SkinnedMeshRenderer/Recalculate Bounds**:
- Bakes the current pose and recalculates the `localBounds` of the `SkinnedMeshRenderer`. Supports Undo.

### Recenter Box Collider (`RecenterCollider`)
Available via **CONTEXT/BoxCollider/Recenter**:
- Moves the GameObject to its collider's world-space center and resets the collider offset to zero.

### RectTransform Anchor Helpers (`RectTransformExtensions`)
Available via the **RectTransform component context menu**:
- **Set Anchors to Match Size (Maintain Visual)** — Converts the anchored-position offsets into anchor percentages so the element stretches correctly with its parent.
- **Set Anchors to Object Center** — Collapses both `anchorMin` and `anchorMax` to the element's visual center point.

## Requirements
- Unity 2020.3 or higher

## Installation

### Via Package Manager (Git URL)
1. Open your Unity project.
2. Navigate to **Window → Package Manager**.
3. Click **+** and select **Add package from Git URL**.
4. Enter: `https://github.com/AnderSystems/EditorExtraTools.git`

### Manual
1. Clone or download this repository.
2. Copy the package folder into your project's `Packages/` directory.

## License
This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

## Author
**Marco Matoso — Ander Systems**

