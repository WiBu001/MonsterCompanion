# MonsterCompanion: Game Design Document (v0.1)

## Goal and principles

MonsterCompanion makes focused work visible and satisfying. Time in work apps earns gems, which are spent on creatures.

- The game never steals keyboard focus, plays no sound by default and shows no pop-ups during work.
- Rewards are never taken away. A distraction only pauses earning.
- All data stays on the PC. No account and no real-money purchases.

## Core loop

Work in a Work app, earn gems, pull creatures during breaks, evolve your team and watch it battle.

## Focus rules

- Each app is marked Work, Neutral or Distraction. New apps start as Neutral.
- Only Work apps earn. Switching away for under 60 seconds does not break a session.
- Earning pauses after 3 minutes without input, or when the PC is locked.
- A pause tracking button and an excluded apps list are available.
- Later: classify browser tabs by window title.

## Rewards (starting values)

| Event | Gems |
| --- | --- |
| Each minute of focus | 1 |
| 25 unbroken minutes | 15 bonus |
| First 25 minute session of the day | 30 bonus |

- Per-minute earning stops after 360 minutes a day.
- A streak counts days with at least 50 focus minutes. One missed day per week is forgiven.

## Gacha

- One pull costs 100 gems, ten pulls cost 900.
- Drop rates are shown in the app: Common 70%, Rare 25%, Epic 5%.
- An Epic is guaranteed within 30 pulls.
- The pool holds creatures only. Duplicates become shards used to evolve that creature.
- Pulling is only available in the Gacha window, during breaks.

## Creatures

All designs are original. Digimon is the reference for evolution, Pokémon for types and collecting.

- Types: Fire beats Plant, Plant beats Water, Water beats Fire.
- Stages: Baby, Rookie, Champion. Evolving needs a level and shards.
- You choose one starter. The rest come from the gacha.
- A collection book shows owned creatures and silhouettes of missing ones.
- First version: 9 creatures, 3 of each type (27 sprites plus animations).

## Battle

A team of up to 3 creatures walks and fights automatically and earns gold. Gold buys upgrades. Gems come only from focus.

## Mascot: Pip

Pip floats on the desktop, separate from the game windows. Pip is not in the gacha pool.

| What is happening | Pip's action | Gems |
| --- | --- | --- |
| Work app in front | Wears glasses and works | Earning |
| 25 unbroken minutes | Jumps and holds up a gem | Bonus |
| Neutral app | Looks around | Paused |
| Distraction app for over 60 seconds | Yawns | Paused |
| No input for 3 minutes, or PC locked | Sleeps | Paused |
| Tracking paused or app excluded | Covers its eyes | Paused |

- Reacts within 2 seconds, after any waiting time in the table.
- Never scolds, loses health or covers your work.
- Click to pet and see the current app, its category (editable) and today's focus minutes. Hold to drag.

## Screens

| Window | Shows | Opens and closes |
| --- | --- | --- |
| Battle (about 250 px wide) | Battle, gems, focus time, three buttons | Always open, starts bottom right |
| Team | Team, levels, evolution, collection | Team button and close button |
| Gacha | Pulls, drop rates, pity count | Gacha button and close button |
| Stats | Focus time per app, app categories | Stats button and close button |
| Mascot | Pip and a status bubble | Always open |

## Milestones

1. Tracker: detect the foreground app, classify it, count minutes.
2. Gems, streak and daily summary.
3. Pip and the battle window with one team creature and one enemy.
4. Collection, evolution and gacha.
5. Two weeks of daily use, then tune the numbers.

## Success

Track the first week as a baseline. The app succeeds if average daily focus time is higher after four weeks of play.

## Open questions

- Which apps count as Work?
- Draw the creatures yourself or use free asset packs?
- How many hours a week can you spend building?
