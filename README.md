# Lantern Tale

**Lantern Tale** is a labyrinth game that require the player to watch out the oil lamb because the the labyrinth eats everything in the darkness

**Controls:** WASD or arrow keys = move, R = restart after the game ends

## Roles

- **Main character** = `LanternBearer` (MonoBehaviour): the box the player moves with the keyboard. It has `[SerializeField] private` values (speed, max oil, start oil, burn rate, light), and its start values are set in `Start()`
- **Protected value** = `Oil`: its setter uses `Mathf.Clamp` to keep it between 0 and `MaxOil`. Calculated properties (get only): `IsLit`, `OilPercent`, `IsPlaying`
- **Decreases it** = `Shadow` (enemy, drains 20 oil on contact) and time (3 oil per second)
- **Increases it** = `OilFlask` (pickup, +25 oil)
- **Data class** = `LanternStats(name, maxOil, burnPerSecond)`, a normal C# class created in `LanternBearer.Start()` with `new LanternStats(...)`

There are no public fields. Everything uses private fields and properties.
