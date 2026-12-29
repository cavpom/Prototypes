# Prototypes

[Basswater](https://cavpom.github.io/Prototypes/Basswater/) runs the base-game executor in the browser with Blazor WebAssembly. `BigBassBonanza.Math.Core` contains the game logic used by the prototype. The Unity editor and batch simulator are kept in the main project.

[Basswater · Ways](https://cavpom.github.io/Prototypes/BasswaterWays/) is the separate ways prototype with colored markers. It uses its own snapshot of the game logic in `BasswaterWays.Math.Core`.

Pushes to `main` build both prototypes and deploy their static files to GitHub Pages via Actions.

Run locally with the .NET SDK selected by `global.json`:

```sh
dotnet run --project Basswater/BigBassBonanza.BlazorPrototype.csproj
dotnet run --project BasswaterWays/BasswaterWays.csproj
```
