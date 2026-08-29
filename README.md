# Prototype 4

A small 2D Unity platformer about playing blind. You explore a level freely, then
record an eight-second run with your character hidden, and watch the replay to see if
you made it to the goal.

Built in Unity 6 (6000.0.47f1).

## Controls

| Input | Action |
|---|---|
| `A` / `D` | Move left / right |
| `Space` | Jump |
| On-screen button | Start Recording, Stop Recording, Stop Playback |

## How it works

Each level has three phases:

1. **Planning.** You can see your character and move freely. No timer. Learn the layout.
2. **Recording.** You snap back to spawn and your character disappears. You keep
   controlling it for eight seconds, but you can't see it.
3. **Playback.** Your run replays on a visible stand-in. The goal only counts here.
   Reach it and the level clears, otherwise you go back to Planning.

While recording, visual feedback tells you what's happening instead of showing you
your character:

- Lamps light up as you pass them and stay lit, so you can tell how far you've gotten.
- The screen flashes green when you jump.
- The sides of the screen glow red as you move, left edge for left, right edge for right.

## Level mechanics

- **Bounce pads** launch you straight up with a fixed impulse, regardless of your speed.
- **Acceleration pads** double your current velocity, so they only help if you're
  already moving.
- **Spikes** hinder your movement and cost you time.

## Running it

Open the repository as a project in Unity 6 (6000.0.47f1) and load
`Assets/Scenes/Level Select.unity`.
