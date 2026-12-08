# Portal Runner

2D mobile platformer (Unity 6, URP). Collect coins, dodge enemies, beat the boss, unlock levels.

- 4 levels built from `LevelData` assets (`Assets/Stats`, `Assets/Data/Levels`)
- 3 enemy types: Beetle (patroller), Boar (charger), Wisp (shooter). Tuning lives in `*Stats.asset`
- Progress, stars and volume are saved to `save.json` in `Application.persistentDataPath`
- Audio mixer: Master / Music / SFX, paused snapshot, menu <-> level crossfade
- Juice: particles, hit-flash Shader Graph, screen shake, hit stop, URP volume (bloom, color, vignette)

## Sound sources and licenses

Fill in the **Source / License** column for every file before you upload (A12: sounds with no source or license are not accepted).

| File | Used for | Source (URL) | License |
|---|---|---|---|
| `Assets/audio/2021-08-16_-_8_Bit_Adventure_-_www.FesliyanStudios.com.mp3` | Menu music | fesliyanstudios.com (David Fesliyan) | TODO: copy from the site |
| `Assets/audio/2019-12-09_-_Retro_Forest_-_David_Fesliyan.mp3` | Level music | fesliyanstudios.com (David Fesliyan) | TODO: copy from the site |
| `Assets/audio/SFX/Jump.mp3` | Jump | TODO | TODO |
| `Assets/audio/SFX/land.mp3` | Landing | TODO | TODO |
| `Assets/audio/SFX/damage.wav` | Player hit, enemy shot | TODO | TODO |
| `Assets/audio/SFX/heal.wav` | Heal pickup | TODO | TODO |
| `Assets/audio/SFX/coin.mp3` | Coin pickup | TODO | TODO |
| `Assets/audio/SFX/windup.mp3` | Enemy wind-up | TODO | TODO |
| `Assets/audio/SFX/Click.mp3` | UI click | TODO | TODO |
| `Assets/audio/SFX/Death.mp3` | Death / lose | TODO | TODO |
| `Assets/audio/SFX/Win.mp3` | Level win | TODO | TODO |
| `Assets/audio/SFX/gun.wav`, `shot.wav` | Player shot | TODO | TODO |

Unused audio files (`Assets/audio/Music/*`, the Moonlight Sonata preview, `collectCoin.wav`, duplicate `damage.wav`/`heal.wav`):
delete them, or list their source too.

## Other assets
- Emoji sprites: EmojiOne (see `Assets/TextMesh Pro/Sprites/EmojiOne Attribution.txt`)
- Samurai sprites: see `Assets/TextMesh Pro/Sprites/Samurai/README.txt`
- TODO: list the source and license of the tileset, backgrounds and character sprites
