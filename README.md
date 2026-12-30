# Always Night

A Gorilla Tag PC mod that keeps the game at midnight and removes its 144 FPS cap. Only you see the change.

- The game's real clock keeps running, so anything shared with other players is unaffected.
- Movement physics isn't sped up.
- In a headset, SteamVR still limits you to the headset's refresh rate.

## Install

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) for Gorilla Tag on PC.
2. Download `AlwaysNight.dll` from [Releases](../../releases/latest) and put it in `Gorilla Tag\BepInEx\plugins`.
3. Start the game.

## Build it yourself

```powershell
dotnet build -c Release -o build
```

If your game isn't in the default Steam folder, add `-p:GamePath="your folder"`.

Fan-made. Not affiliated with or endorsed by Another Axiom.
