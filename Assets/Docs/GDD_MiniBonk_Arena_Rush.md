# Game Design Document (GDD): MiniBonk: Arena Rush

## 1. Загальний огляд (High Concept)
- **Назва:** MiniBonk: Arena Rush
- **Жанр:** 3D Stylized Top-Down Arena Survivor / Roguelite Action
- **Платформа:** PC (Windows x64)
- **Рушій:** Unity 6 (URP, New Input System, uGUI)
- **Візуальний стиль:** Low-Poly / Graybox у палітрі Moodboard (`#17324F`, `#23865B`, `#00BFD4`, `#FFC147`, `#FF6748`, `#CBD5E1`).
- **Короткий опис:** Гравець керує воїном на компактній 3D-арені (`40×40 м`), відбиває хвилі ворогів (**Moss Slime**, **Skeleton**, **Stone Golem**), збирає кристали досвіду та обирає покращення. Після появи боса **Arena Warden** (з телеграфованою AoE-атакою) гравець має перемогти його до завершення 5-хвилинного таймера.

## 2. Реалізовані системи
1. **Пересування та ривок (`PlayerController.cs`):** рух `WASD`/стрілки/геймпад, ривок (`Space`/`Left Shift`) з i-frames, обмеження межами арени.
2. **Авто-бій (`PlayerWeaponSystem.cs`):** дуговий удар мечем (`Crescent Sword Slash`) по найближчому ворогу + орбітальні сфери.
3. **Вороги (`WaveSpawner.cs`, `EnemyAI.cs`, `BossController.cs`):**
   - **Moss Slime:** базовий повільний ворог (HP `20`, Speed `3.4`).
   - **Skeleton:** швидкий рядовий ворог (HP `28`, Speed `4.35`).
   - **Stone Golem:** повільний витривалий ворог (HP `65`, Speed `2.3`, опір відштовхуванню).
   - **Elite Moss Golem:** елітний мінібос хвиль (HP `150`, Speed `2.6`).
   - **Arena Warden (Boss):** великий бос (HP `320`, Speed `2.4`) із **телеграфованою AoE-атакою по колу** (1.4 с індикатор) та окремою смужкою здоров'я в HUD.
4. **Прогресія та лут (`PickupItem.cs`, `PlayerStats.cs`, `UpgradeData.cs`):** кристали XP, золоті монети, зілля лікування (+20 HP), 7 покращень (включно з базовими `+шкода`, `+швидкість атаки`, `+швидкість руху`).
5. **Core Loop & State Machine (`GameManager.cs`):** `MainMenu`, `Playing`, `LevelUp`, `Paused`, `Victory` (перемога над босом), `GameOver` (0 HP або закінчення часу).
6. **Звук та VFX (YELLOW):**
   - `SimpleAudioManager.cs` — процедурно згенеровані SFX (удар, попадання, XP, монета, лікування, LevelUp, бос, перемога/поразка) та фоновий ритм.
   - `SimpleVfxManager.cs` — `ParticleSystem`-спалахи для ударів, смерті ворогів, луту, LevelUp та AoE-удару боса.
7. **Локальне збереження рекордів:** `PlayerPrefs` (`BestKills`, `BestLevel`, `BestClearTime`) із показом на головному меню та екранах підсумків.

## 3. Таймінги для захисту
- У `Assets/Settings/PrototypeMetricsConfig.asset`:
  - `bossSpawnTimeSeconds = 120` (для швидкого показу на захисті можна поставити `25` с).
  - `targetRunDurationSeconds = 300` (5 хвилин згідно з ЛР №1).
