# MonsterCompanion: Game Design Document (v0.3)

## Goal and principles

MonsterCompanion makes focused work visible and satisfying. Time in work apps earns gems, which are spent on creatures.

- The game never steals keyboard focus, plays no sound by default and shows no pop-ups during work.
- Rewards are never taken away. A distraction only pauses earning.
- All data stays on the PC. No account and no real-money purchases.

## Core loop

Work in a Work app, earn gems, pull new residents during breaks and watch them enjoy your Hot Spring Café. It is there to be cozy and cute, with nothing to lose.

## Focus rules

- Each app is marked Work, Neutral or Distraction. New apps start as Neutral.
- Only Work apps earn. Switching away for under 60 seconds does not break a session.
- Earning pauses after 30 seconds without input, or when the PC is locked.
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

All designs are original. Creatures have no elements or weaknesses. Each has a Habit, shown in the Team window.

| Rarity | What you see | Coin bonus | Gifts |
| --- | --- | --- | --- |
| Common | Idle and sleep animations | None | No |
| Rare | Also a signature habit | +10% | Yes |
| Epic | Also a scene effect (lanterns, snow, fireflies) | +25% | Yes, special ones |

- Three stages: Baby, Rookie, Champion. Evolving needs shards.
- A collection book shows owned creatures and silhouettes of missing ones.
- First version: 3 creatures, one per rarity.

## Café coins

- The café earns 1 coin per focus minute, up to the daily 360 minute limit.
- Each owned Rare or Epic adds its bonus once (duplicates don't stack), up to +100% in total.
- Coins buy decorations and later features. They cannot buy pulls. Gems still come only from focus.

## Gifts

- After a completed 25 minute session, a Rare or Epic resident may bring a gift, opened on a break.
- Starting chance: 25%, at most one gift per day.
- Gifts are keepsakes kept in a scrapbook. Nothing expires or is lost.

## Hot Spring Café

A small window where owned creatures live. It replaces battles, teams and gold.

| While you are | Creatures |
| --- | --- |
| Working | Soak, float and doze quietly |
| On a break | Gather at the tea counter and can be petted |
| Distracted | Laze about and yawn |
| Away | Sleep |

- Nothing gets angry, wilts or runs out.
- First version: a simple background, with creatures bobbing, wandering and sleeping.

### Later: music room

While music plays (Windows media controls), one creature plays an instrument and the others sway.

### Later: post office

A Windows notification puts a letter in the mailbox, delivered at the next break. Only the arrival is noticed; content is never read or saved. Needs package identity and the user's permission.

## Mascot: Pip

Pip floats on the desktop, separate from the game windows. Pip is not in the gacha pool.

| What is happening | Pip's action | Gems |
| --- | --- | --- |
| Work app in front | Wears glasses and works | Earning |
| 25 unbroken minutes | Jumps and holds up a gem | Bonus |
| Neutral app | Looks around | Paused |
| Distraction app for over 60 seconds | Yawns | Paused |
| No input for 30 seconds, or PC locked | Sleeps | Paused |
| Tracking paused or app excluded | Covers its eyes | Paused |

- Reacts within 2 seconds, after any waiting time in the table.
- Never scolds, loses health or covers your work.
- Click to pet and see the current app, its category (editable) and today's focus minutes. Hold to drag.

## Screens

| Window | Shows | Opens from |
| --- | --- | --- |
| Hot Spring Café | Residents, buttons for Gacha, Team and Stats | Always open (until built: Pip's right-click menu) |
| Gacha | Pulls, drop rates, pity count | Gacha button |
| Team | Collection, shards, evolution | Team button |
| Stats | Focus time per app, app categories | Stats button |
| Mascot | Pip, status and dialogue | Always open |

## Milestones

1. Done: tracker, classifier, focus timer.
2. Done: gems, bonuses and saving (streak not yet).
3. Done: gacha, collection window, creature data files.
4. Hot Spring Café window.
5. Creature art, evolution, Stats window.
6. Music room, then post office.

## Success

Track the first week as a baseline. The app succeeds if average daily focus time is higher after four weeks of play.

## Open questions

- Which apps count as Work?
- Draw the creatures yourself or use free asset packs?
- How many hours a week can you spend building?
