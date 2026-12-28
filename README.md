# Prototypes

[Basswater](https://cavpom.github.io/Prototypes/Basswater/) runs the base-game executor in the browser with Blazor WebAssembly. `BigBassBonanza.Math.Core` contains the game logic used by the prototype. The Unity editor and batch simulator are kept in the main project.

Pushes to `main` build the prototype and deploy its static files to GitHub Pages via Actions.

Run locally with the .NET SDK selected by `global.json`:

```sh
dotnet run --project Basswater/BigBassBonanza.BlazorPrototype.csproj
```
