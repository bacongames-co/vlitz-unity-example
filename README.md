# Vlitz Unity example

A small Unity project that integrates the [Vlitz Unity SDK](https://www.npmjs.com/package/com.vlitz.sdk) the way
the Vlitz integration guide says. Use it as a reference for your own game, or with the
[Vlitz skills](https://github.com/bacongames-co/vlitz-skills).

Unity 6000.3. The SDK and NativeWebSocket come from `Packages/manifest.json`; nothing is copied into `Assets/`.

## What it shows

| Part | Where | The rule |
| --- | --- | --- |
| The backend wall | `Assets/Example/Game`, `Assets/Example/Backend` | Only the backend assembly references the SDK. The game reads interfaces with null defaults, so it runs the same with no backend. |
| The loose-DLL guard | `VlitzExample.Game.asmdef` | `overrideReferences: true`, so a vendor's loose DLL cannot reach gameplay code. |
| The seam test | `Assets/Example/Tests/BackendSeamTests.cs` | Fails when the game assembly references a vendor assembly. |
| The boot | `Assets/Example/Backend/VlitzBoot.cs` | A runtime copy of the config, a timeout on each call, a retry ladder, a retry on reconnection, one session start at a time, warnings and never errors. |
| The config | `Assets/Vlitz/VlitzConfig.asset` | The hosted gateway, no platform or version override, and an empty `environmentId` for you to set. |

## Run it

1. Open the project in Unity 6000.3.
2. Sign in with **Vlitz ▸ Account**. Select your game and environment in the **Vlitz** toolbar dropdown, and click
   **Save to VlitzConfig**.
3. Open `Assets/Scenes/Bootstrap.unity` and enter Play mode. The top line says when a session opens, with the
   player's id.

With no `environmentId`, or with no network, the project plays as before and logs a warning.

**Vlitz ▸ Set Up Example Project** makes the config asset and the scene again in an empty project.

## Tests

Run the EditMode tests in the Test Runner window, or in batch mode:

```
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml
```
