# DECISIONS

3-5 lines per week: what I asked the agent, what it got wrong, what I changed and why.
Lines marked TODO are things only I can write (playtest, phone tests). Do not leave TODO in the final upload.

## Week 10 - Three enemy types
- 2026-11-12  Added Beetle (Patrol/Chase/Windup/Strike), Boar (Idle/Windup/Dash/Stunned/Return) and Wisp (Idle/Aim/Fire/Cooldown) with a shared 2D Raycast sight check (EnemySight2D).
- 2026-12-03  Review with an AI chat: Boar never read BoarStats, so windup/speed/vision were 0 and it never attacked. Beetle kept all numbers in code. Fixed: both now copy every value from their Stats asset in Awake.
- TODO  Playtest on phone: tester names, tries, which 2+ numbers I changed (old -> new).

## Week 11 - Data and saves
- 2026-11-19  SaveManager with JsonUtility + try/catch + default fallback, saves on level end / settings / OnApplicationPause.
- 2026-12-03  Review: Health hp, Boss HP, boss attack timings, kill height and Bomb/Spawner values were still magic numbers. Moved them into PlayerStats, BossStats and LevelData (killY).
- 2026-12-03  Review: LevelLoader array order was Level 1, 2, 4, 3, so the "Level 3" button loaded Level_04. Reordered to match levelNumber.
- 2026-12-03  Reset progress now asks for confirmation (Yes/No panel) before wiping save.json. Play continues from the furthest unlocked level.

## Week 12 - Sound
- 2026-11-26  AudioMixer (Master/Music/SFX + Normal/Paused snapshots), MusicManager with crossfade, volumes in dB (Log10 x 20).
- 2026-12-03  Review: enemy wind-up/fire sounds existed but were never called; the Paused snapshot was never triggered; menu slider used the old AudioSource.volume + PlayerPrefs; no UI click on buttons. Fixed all four (menu slider now goes through MusicManager and save.json, UIButtonSound auto-attaches to every Button).
- TODO  Fill the sound sources and licenses table in README.md.

## Week 13 - Juice
- 2026-12-01  JuiceManager: particles, shake, hit stop (restores time in OnDisable/OnDestroy), vignette pulse; SpriteHitFlash Shader Graph via MaterialPropertyBlock.
- 2026-12-03  Shooter cooldown from PlayerStats was never enforced; now it is.
- TODO  FPS on phone with all effects on, Profiler screenshot, anything I tuned (bloom / shake values).

## Week 14
2026-12-08  Started release sprint. Added keystore files to .gitignore before creating any key, because the repo is public.
2026-12-08 Add AdsManager, Banner in menus only, Interstitial between levels, Game over panel + rewarded revive
2026-12-08 Added privacy policy, added as page in github
2026-12-09 Agent created all translates and words
2026-12-09 Added localization