# Lantern Tale

**Lantern Tale** is a labyrinth game that require the player to watch out the oil lamb because the the labyrinth eats everything in the darkness

**Controls:** WASD or arrow keys = move, R = restart after the game ends

## Roles

- **Main character** = `LanternBearer` (MonoBehaviour): the box the player moves with the keyboard. It has `[SerializeField] private` values (speed, max oil, start oil, burn rate, light), and its start values are set in `Start()`
- **Protected value** = `Oil`: its setter uses `Mathf.Clamp` to keep it between 0 and `MaxOil`. Calculated properties (get only): `IsLit`, `OilPercent`, `IsPlaying`
- **Decreases it** = `Shadow` (enemy, drains 20 oil on contact) and time (3 oil per second)
- **Increases it** = `OilFlask` (pickup, +25 oil)
- **Data class** = `LanternStats(name, maxOil, burnPerSecond)`, a normal C# class created in `LanternBearer.Start()` with `new LanternStats(...)`

# Lantern Tale

**Lantern Tale** is a C# console game built with object-oriented programming. You carry an old lantern through a dark dungeon and must reach the exit (`X`) before the lantern goes out. Every step burns oil, your light radius gets smaller as the oil runs low, shadows (`S`) hunt you and drain your lantern, and oil flasks (`o`) on the floor refill it.

**Controls:** WASD or arrow keys = move, Space = wait, Q = quit

## Roles

- **Main character** = `LanternBearer`: the lantern bearer (`@`) that the player moves with the keyboard
- **Protected value** = `Oil`: its setter keeps it between 0 and `MaxOil`. It cannot go below the minimum or above the maximum. Calculated properties (get only): `IsLit` (oil > 0) and `LightRadius`
- **Decreases it** = `Shadow` (enemy, drains 20 oil on contact) and time (every step burns 2 oil)
- **Increases it** = `OilFlask` (pickup, +25 oil)
- **Data class** = `LanternStats(name, maxOil, burnPerStep, maxLightRadius)`, created in `Game` with `new LanternStats("Eski Fener", 100, 2, 7)`

## OOP structure

- `Entity` (abstract base class) -> `Shadow`, `OilFlask`: inheritance and polymorphism through the overridden `Touch()` and `TakeTurn()` methods
- `Map` reads the level from text, `Position` is a small value type (struct), and `Game` runs the game loop
- There are no public fields. Every class uses private fields with properties.

## Files

| File | Purpose |
|---|---|
| `Program.cs` | Entry point, starts the game |
| `Game.cs` | Game loop: input, turns, drawing |
| `LanternBearer.cs` | Main character with the protected `Oil` value |
| `LanternStats.cs` | Data class (normal C# class with a constructor) |
| `Entity.cs` | Abstract base class for map objects |
| `Shadow.cs` | Enemy that decreases oil |
| `OilFlask.cs` | Pickup that increases oil |
| `Map.cs` | Level layout and walls |
| `Position.cs` | Grid position (x, y) |

## Run

```
dotnet run
