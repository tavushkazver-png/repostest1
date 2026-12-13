# BLEND IN — readmeai.md (MASTER HANDOFF)

Технический контекст для AI-агентов и разработчиков. Не рекламный README.
Обновляется после каждого значимого этапа (spec section 49).

---

## PROJECT OVERVIEW

- **Название:** BLEND IN
- **Жанр:** Social stealth multiplayer (скрытность в толпе)
- **Концепция:** Игроки прячутся среди NPC-толпы, выполняют секретные задания и пытаются IDENTIFY (вычислить и «снять») соперников, сохраняя собственную маскировку.
- **Основной игровой цикл:** MainMenu → Lobby → Map Voting (3 карты) → MatchLoading (реальный прогресс) → Match (6–8 минут: задания + IDENTIFY + BLEND MODE + случайные события) → Results (очки, Coins/XP, номинации) → MainMenu.
- **Цели проекта:** полноценная инди-игра уровня Steam: 2–16 игроков, 6 карт, 60–150 NPC, серверный авторитет, Linux + Windows + выделенный сервер.
- **Художественное направление:** стилизованные низкополигональные уличные сцены, единая система внешности персонажей; запрещены никнеймы/маркеры над головой, кровавые эффекты; устранение — растворение в геометрических частицах.

---

## CURRENT VERSION

- **Версия:** 0.1.0-foundation
- **Дата изменения:** 2026-12-13
- **Этап разработки:** Phase 0–1 завершены в объёме «исходный код и инструменты»; Phase 2 (vertical slice) не начата.
- **Текущее состояние:** Репозиторий содержит полный исходный каркас Unity-проекта (код, asmdef, манифест пакетов, Editor-генераторы, EditMode-тесты, build-скрипты). Unity Editor в среде разработки НЕ установлен — проект ни разу не открывался в Unity, компиляция и генерация ассетов произойдут при первом открытии.
- **Последний завершённый этап:** Phase 0 (окружение документировано) + Phase 1 (архитектура, bootstrap, state machine, сохранения, конфигурации, Input System контракты) — как код.
- **Текущая точка остановки:** Первый коммит запушен в `origin/main`. Следующий шаг — открыть проект в Unity 6 LTS и прогнать `BLEND IN/Setup/Apply Project Settings`, затем верифицировать компиляцию и EditMode-тесты (см. AI HANDOFF).

---

## DEVELOPMENT ENVIRONMENT

- **ОС разработки:** Linux (облачная песочница; конкретный дистрибутив не проверен — Unity не устанавливался).
- **Версия Unity:** целевая — Unity 6 LTS (формат проекта `m_EditorVersion: 6000.0.32f1`; совместимы 6000.0.x).
- **Unity Editor в среде разработки:** НЕ УСТАНОВЛЕН. Никакой Unity-сборки и запуска тестов здесь не выполнялось.
- **Blender:** НЕ установлен. 3D-ассеты в Phase 4 предполагают установку Blender + импорт в Unity.
- **Инструменты сборки:** bash-скрипты в корне репозитория; Unity BuildPipeline через Editor-методы.
- **Ограничения окружения:** нет Unity → нет компиляции, нет тест-прогонов, нет сгенерированных сцен/.meta-файлов. Всё это появится при первом открытии проекта в Unity.
- **Требуемые модули Unity (для сборок):** Linux Build Support, Windows Build Support (Windows-сборка), Linux Server (выделенный сервер).
- **MCP:** на этапе разработки Unity MCP/Blender MCP не использовались и не настроены.

### Unity packages (Packages/manifest.json)

| Пакет | Версия (manifest) | Назначение |
|---|---|---|
| com.unity.render-pipelines.universal | 17.0.3 | URP рендер |
| com.unity.inputsystem | 1.11.2 | Input System |
| com.unity.ai.navigation | 2.0.5 | NavMesh (Phase 2) |
| com.unity.netcode.gameobjects | 2.1.4 | NGO мультиплеер (Phase 3) |
| com.unity.transport | 1.5.1 | Unity Transport (Phase 3) |
| com.unity.cinemachine | 3.1.2 | Камеры (Phase 2) |
| com.unity.test-framework | 1.4.5 | EditMode/PlayMode тесты |
| com.unity.ugui | 2.0.0 | uGUI UI (Phase 6) |

Версии подобраны под Unity 6000.0.x (LTS). Package Manager проверит совместимость при первом открытии; при конфликте он предложит разрешение — см. KNOWN ISSUES.

---

## COMPLETE ARCHITECTURE

### Дерево проекта (актуальное)

```
repostest1/                        ← корень Unity-проекта (spec §39)
├── Assets/_BlendIn/
│   ├── Art/{Characters,Environment,Props,Materials,Textures,Animations,Effects}/
│   ├── Audio/{Music,Ambience,SFX,UI}/
│   ├── Code/
│   │   ├── Core/                 ← Bootstrap, FSM, сервисы ядра, правила матча, голосование
│   │   ├── Gameplay/             ← IDENTIFY, BLEND MODE
│   │   ├── AI/                   ← NPC контракты
│   │   ├── Networking/           ← Network/Lobby/Matchmaking контракты
│   │   ├── Missions/             ← Секретные задания
│   │   ├── Events/               ← Случайные события
│   │   ├── Abilities/            ← Способности и кулдауны
│   │   ├── Progression/          ← Апгрейды, достижения
│   │   ├── Economy/              ← Coins/XP/уровни, награды
│   │   ├── Data/                 ← SaveService, модель профиля
│   │   ├── UI/                   ← ScreenId, UiService
│   │   ├── Input/                ← GameAction, InputService (контракт)
│   │   ├── Localization/         ← LocalizationService
│   │   ├── Utilities/            ← SeededRandom
│   │   └── Editor/               ← генераторы сцен/конфигов, build/test методы, setup
│   ├── Config/{Maps,Characters,Missions,Events,Abilities,Upgrades,Audio,Graphics}/
│   ├── Prefabs/{Characters,NPC,Environment,Interactables,UI,Effects,Network}/
│   ├── Scenes/                   ← .unity генерируются Editor-скриптом (не коммитятся)
│   ├── Tests/{EditMode,PlayMode}/
│   └── UI/{Fonts,Icons,Illustrations,Layouts,Styles,Themes}/
├── Builds/{Linux,Windows,DedicatedServer}/   ← gitignored, пусто до сборок
├── Tools/BLEND_IN-spec.txt       ← копия исходной спецификации (2673 строки)
├── Packages/manifest.json
├── ProjectSettings/ProjectVersion.txt
├── build-linux.sh, build-windows.sh, build-server-linux.sh, run-tests.sh, package-release.sh
├── .gitignore
└── readmeai.md
```

**Архитектурные отступления от spec §39 (задокументировано, как требует §39):**

1. **Сцены не коммитятся как YAML** — генерируются `BlendInSceneGenerator` (меню `BLEND IN/Generate/Scenes and Build Settings`). Причина: рукописный Unity YAML с GUID-скриптов хрупок; генерация детерминирована и идемпотентна.
2. **ProjectSettings хранятся минимально** (`ProjectVersion.txt` только). Остальные настройки (Input System, Linear color space, URP) применяет `BlendInProjectSetup` через Unity API при первом открытии. Причина: полный рукописный `ProjectSettings.asset` для 6000.0.x из кода без Unity не проверить — риск сломать открытие проекта.
3. **Assembly Definitions вместо монолитной сборки** — 16 asmdef (см. ниже); GameBootstrap вынесен в `BlendIn.Bootstrap` (композиционный корень), чтобы Core оставался без зависимостей.
4. **.meta-файлы пока не в репозитории** — их сгенерирует Unity при первом открытии; их нужно закоммитить после этого (spec §46 требует хранить .meta).

### Assembly Definitions и направления зависимостей

```
BlendIn.Core          ← без зависимостей (правила, FSM, сервисы ядра)
BlendIn.Utilities     ← Core
BlendIn.Data          ← Core
BlendIn.Gameplay      ← Core, Utilities, Data
BlendIn.AI            ← Core, Utilities, Data, Gameplay
BlendIn.Missions      ← Core, Utilities, Data
BlendIn.Events        ← Core, Utilities, Data
BlendIn.Abilities     ← Core, Utilities, Data, Gameplay
BlendIn.Progression   ← Core, Utilities, Data
BlendIn.Economy       ← Core, Data
BlendIn.Networking    ← Core, Utilities, Data, Gameplay
BlendIn.UI            ← Core, Utilities, Data, Gameplay
BlendIn.Input         ← Core, Utilities
BlendIn.Localization  ← Core, Utilities
BlendIn.Editor        ← все выше (Editor-only)
BlendIn.Tests.EditMode← Core, Utilities, Gameplay, Economy, Missions, Abilities (Editor-only)
```

Циклических зависимостей нет; Core ничего не знает о фичевых модулях (состояния FSM не обращаются к сервисам напрямую — тики идут через `GameBootstrap` → `ITickableService`).

### Namespaces

`BlendIn.Core`, `BlendIn.Bootstrap`, `BlendIn.Utilities`, `BlendIn.Data`, `BlendIn.Gameplay`, `BlendIn.AI`, `BlendIn.Networking`, `BlendIn.Missions`, `BlendIn.Events`, `BlendIn.Abilities`, `BlendIn.Progression`, `BlendIn.Economy`, `BlendIn.UI`, `BlendIn.Input`, `BlendIn.Localization`, `BlendIn.Editor`, `BlendIn.Tests.EditMode`.

### Сервисы (spec §40) — статус Phase 1

| Сервис | Модуль | Файл | Статус |
|---|---|---|---|
| GameBootstrap | Core | GameBootstrap.cs | Реализован (MonoBehaviour, владелец реестра) |
| GameStateMachine | Core | GameStateMachine.cs | Реализован (6 состояний, проверка переходов) |
| SceneLoadingService | Core | SceneLoadingService.cs | Реализован (async, реальный прогресс) |
| MatchService | Core | MatchService.cs | Реализован (таймер, счёт, элиминации) |
| MapService + MapVoteTally | Core | MapService.cs, MapVoteTally.cs | Реализован (голосование чистой логикой) |
| EconomyService | Economy | EconomyService.cs | Реализован (Coins/XP/уровни, события) |
| RewardService | Economy | RewardService.cs | Реализован (RewardTable чистой логикой) |
| IdentificationService | Gameplay | IdentificationService.cs | Реализован (локально; сервер — Phase 3) |
| BlendModeService | Gameplay | BlendModeService.cs | Реализован (состояние; анимации — Phase 2) |
| MissionService | Missions | MissionService.cs | Реализован (выдача, прогресс, завершение) |
| AbilityService | Abilities | AbilityService.cs | Реализован (лодаут 2+1, кулдауны) |
| EventService | Events | EventService.cs | Реализован (планирование; эффекты — Phase 5) |
| SaveService | Data | SaveService.cs | Реализован (JSON, версия схемы, миграция) |
| UpgradeService | Progression | UpgradeService.cs | Реализован (правила покупки) |
| AchievementService | Progression | AchievementService.cs | Скелет (пороги — Phase 7) |
| NpcService | AI | NpcService.cs | Скелет (спавн/пул — Phase 2) |
| NetworkService / LobbyService / MatchmakingService | Networking | NetworkService.cs | Честные заглушки (онлайн — Phase 3) |
| UiService | UI | UiService.cs | Скелет (визуал — Phase 6) |
| InputService | Input | InputService.cs | Заглушка (ввод — Phase 2) |
| LocalizationService | Localization | LocalizationService.cs | Реализован (in-memory; таблицы — Phase 8) |
| NavigationService / BehaviorPointService / InteractionService / CharacterService / PlayerService / RoundService / DailyMissionService / SettingsService / AudioService | — | — | НЕ СОЗДАНЫ: контракты появятся вместе с их фичами (Phase 2+), чтобы не оставить пустых фиктивных интерфейсов (spec §51) |

### Порядок инициализации

1. `GameBootstrap.Awake` (Bootstrap-сцена): создаёт `EventBus` → `ServiceRegistry`.
2. `RegisterServices` — порядок = порядок зависимостей: SceneLoading → Save → Economy → Reward → Missions → Abilities → Identification → BlendMode → Match.
3. `InitializeServices` — все `IInitializableService.Initialize()` в порядке регистрации.
4. `GameStateMachine.Start()` — входит в BootState.
5. `Update`: FSM tick → все `ITickableService.Tick(deltaTime)`.

---

## GAME SYSTEMS

### Match rules (Core/MatchRules.cs) — реализовано
- Игроки 2–16, длительность 360–480 с, NPC 60–150; `Validate*` возвращают `ValidationReport`.
- Зависимости: нет (чистая логика). Используется MatchService, MatchConfig, тестами.

### Match lifecycle (Core/MatchService.cs) — реализовано
- `StartMatch(MatchConfig, IReadOnlyList<int>)` — валидирует конфиг, сбрасывает состояние.
- `ApplyScore(ScoreEntry)`, `EliminatePlayer(int)`, `GrantSurvivalBonus(int)`, `GetScores()`.
- Конец раунда: TimeExpired (таймер), LastPlayerStanding (1 активный игрок), EndedByServer.
- Публикует `MatchEndedMessage` в EventBus; событие `MatchEnded` для UI.

### IDENTIFY (Gameplay/IdentificationResolver.cs + IdentificationService.cs) — реализовано (локально)
- Правильная попытка: `+CorrectIdentifyPoints`, кулдаун CorrectCooldown, счётчик ошибок сбрасывается.
- Ошибочная: `−WrongIdentifyPenalty`, кулдаун WrongCooldown (длиннее), 3 подряд → lockout LockoutSeconds.
- Кулдауняют попытки без изменения счёта (Rejected).
- Ограничения: таргет определяется вызывающим кодом (`targetIsRealPlayer`); реальный вид/близость — Phase 2; серверная авторитетность — Phase 3.

### BLEND MODE (Gameplay/BlendModeService.cs) — реализовано (состояние)
- `Activate(playerId, BlendAction)` / `Cancel(playerId)`; 9 действий из spec §11.
- Не даёт невидимость/неуязвимость (по спецификации). Анимации и контекстное меню — Phase 2.

### Secret missions (Missions/*) — реализовано (данные + генерация)
- `MissionDefinition` (SO): id, название, описание, сложность, награды, поддерживаемые карты, требуемые интерактивные объекты.
- `MissionGenerator.Generate(catalog, scene, count, seed)`: только поддерживаемые картой, без дублей, распределение по сложности; детерминирован по seed.
- `MissionService`: выдача, прогресс 0..1, завершение (без двойной награды), `MissionCompletedMessage`.
- Настроено 6 стартовых шаблонов из 25 требуемых — остальные приходят в Phase 2 вместе с их поведением.

### Abilities (Abilities/*) — реализовано (данные + кулдауны)
- `AbilityDefinition` (SO): kind Active/Passive, кулдаун, длительность, уровень разблокировки.
- Лодаут строго 2 активные + 1 пассивная (`SetLoadout` валидирует).
- `CooldownTracker` — чистый, tick-driven; `TryActivate` проверяет лодаут/разблокировку/кулдаун.
- 12 способностей spec §23 (Mimic…Misdirection) созданы как ассеты генератором; их эффекты — Phase 5.

### Random events (Events/*) — реализовано (планирование)
- `RandomEventDefinition` (SO): длительность, кулдаун, карты, тег несовместимости, ключ уведомления.
- `EventScheduler.PickNext`: кулдауны + карта + эксклюзивный тег; детерминирован по seed.
- `EventService`: проверка каждые 10 с, публикация `RandomEventStartedMessage/EndedMessage`, полная очистка в `EndRound`.
- 15 событий spec §22 созданы как ассеты; мировые эффекты — Phase 5.

### Economy (Economy/*) — реализовано
- `LevelCurve`: total XP → уровень, квадратичная кривая (1000·(L−1)²), max 100.
- `RewardTable`: Coins/XP за победу, задания, корректные IDENTIFY, завершение матча, выживание.
- `EconomyService`: кошелёк поверх профиля сохранения; события `CoinsChangedMessage/XpChangedMessage/LevelUpMessage`; `TrySpendCoins` не уходит в минус.

### Progression (Progression/*) — реализованы правила покупки
- `UpgradeDefinition` (SO): 3 трека (STEALTH/OBSERVATION/UTILITY), цена с ростом ×1.5, max level, prerequisites. Ассеты узлов — Phase 7 (минимум 24).
- `UpgradeService.CanPurchase`: монеты + prerequisites + max level.

### Save system (Data/*) — реализовано
- `PlayerProfileData` (JSON, schemaVersion=1): coins, totalXp, способности, апгрейды, статистика.
- `SaveService`: `Application.persistentDataPath/blend_in_profile.json`; отсутствующий файл → дефолты; испорченный JSON → явная ошибка; версия новее поддерживаемой → явная ошибка; миграция v1+ — точки расширения.

### Взаимодействия между системами (пример)
`MissionService.CompleteMission` → `MissionCompletedMessage` → (пока вручную из Match-кода) `MatchService.ApplyScore(ScoreCategory.MissionCompleted)` → в ResultsState `RewardService.Grant` → `EconomyService` → `SaveService.Persist`.

---

## NETWORK ARCHITECTURE — ПЛАНИРУЕМАЯ (Phase 3), не реализована

Честный статус: сетевого кода нет. В Phase 1 есть контракты (`INetworkService`, `ILobbyService`, `IMatchmakingService`, `NetworkSessionOptions`) и локальная реализация, которая явно бросает `NotSupportedException` для Host/Client/Server.

План (spec §31–32, §44):
- Стек: Netcode for GameObjects + Unity Transport; host-client; dedicated server headless (Linux Server subtarget).
- Server authority: все начисления (IDENTIFY-исходы, завершение миссий, экономика) валидирует сервер; клиент отправляет только запросы. `IdentificationService`/`EconomyService` интерфейсы уже рассчитаны на это.
- NPC: симуляция на сервере, клиентам — позиционно-интерполированные трансформы (NPCC-паттерн), приоритизация ближних.
- Скрытые серверные данные: маскировка игроков, секретные задания других участников — не рассылаются клиентам.
- Отключения: хост-миграция не планируется (Phase 3: реконнект клиента к новому хосту не входит; зависший клиент → timeout и элиминация).
- Известные ограничения: без выделенного сервера хост играет с преимуществом локальной симуляции — принимается в Phase 3, пересматривается после playtests.

---

## NPC ARCHITECTURE — КОНТРАКТЫ (Phase 2 реализует)

- Состояния (`NpcStateId`): Travel, OccupyPoint, Queue, React, FollowGroup.
- Архетипы (`NpcArchetype`): Commuter, Lounger, Browser, Socialite — взвешивают utility-оценки.
- Utility AI: в Phase 2 — `NpcBrain` (utility-скоры точек интереса с reservation).
- NavMesh: AI Navigation package подключён; NavMesh поверхности создаются в Phase 2 вместе с первой картой.
- Behavior Points: точки взаимодействия общие для NPC и BLEND MODE игрока (spec §11).
- Оптимизация: пул объектов, интервал обновления AI (не каждый кадр), LOD/instancing (spec §41).
- AI-соперники (spec §33) — Phase 5.

---

## DATA MODEL

- **Файл сохранения:** `Application.persistentDataPath/blend_in_profile.json`, pretty-printed JSON (JsonUtility).
- **Схема:** v1 (`SaveSchema.CurrentVersion`). Дефолты: 500 coins, 0 XP, имя "Agent", пустые разблокировки/апгрейды.
- **Миграция:** `SaveService.Migrate` — цепочка явных шагов; файл новее поддерживаемой версии → исключение (не тихая перезапись).
- **Резервное копирование:** не реализовано (Phase 7: одноразовая ротация `blend_in_profile.json.bak` перед миграцией).
- **Серверное хранилище:** отсутствует (Phase 3+ решает; профиль клиента — единственный источник в Phase 1).

---

## MAP DOCUMENTATION

| Карта | Scene | Статус | NPC |
|---|---|---|---|
| Metro | Scenes/Metro.unity | сцена-заглушка (генератор) | 120 |
| Shopping Mall | Scenes/ShoppingMall.unity | сцена-заглушка | 130 |
| Museum | Scenes/Museum.unity | сцена-заглушка | 90 |
| Airport | Scenes/Airport.unity | сцена-заглушка | 140 |
| City Square | Scenes/CitySquare.unity | сцена-заглушка | 150 |
| Grand Hotel | Scenes/GrandHotel.unity | сцена-заглушка | 110 |

- Все сцены сейчас: Ground_Placeholder + directional light + камера (Phase 2–4 заменит реальными уровнями).
- `MapDefinition` ассеты созданы генератором (Config/Maps/): id, отображаемое имя, уникальная особенность, NPC-счёт.
- Spawn points / Behavior Points / Mission Locations / NavMesh / Lighting: отсутствуют до Phase 2.

---

## UI DESIGN SYSTEM — ПЛАНИРУЕМАЯ (Phase 6)

- uGUI; экраны перечислены в `ScreenId` (Home, Play, Loadout, Upgrades, Customization, Maps, Profile, Daily Missions, Settings, How To Play, MapVoting, MatchLoading, Hud, Results).
- Палитра/типографика/отступы: не определены (Phase 6 создаёт UI themes в `Assets/_BlendIn/UI/Themes/`).
- Map Voting: 3 случайные карты, изменяемый голос, тай-брейк seeded random — логика готова (`MapVoteTally`), визуал — Phase 6.
- Локализация: `ILocalizationService` готов, таблицы пусты (Phase 8). Accessibility: не начато.

---

## ASSETS AND LICENSES

- **Модели/текстуры/материалы/анимации/звуки/музыка/шрифты/иконки:** отсутствуют. Всё, что появится, будет **оригинальным** (spec §51: не покупать ассеты). Плейсхолдеры (примитив Unity) используются только в сценах-заглушках и будут удалены до релиза.
- **Отсутствующие ресурсы:** персонажи, NPC, окружения 6 карт, анимации, VFX растворения, аудио, UI-иллюстрации, иконки способностей, превью карт.

---

## BUILD AND RUN

### Как открыть проект
1. Установить Unity 6 LTS (6000.0.x) через Unity Hub + модули Linux Build Support (+ Windows/Linux Server по необходимости).
2. Открыть клонированный репозиторий как Unity-проект. Unity создаст Library/, сгенерирует .meta, разрешит пакеты из manifest.json.
3. При первом открытии появится диалог `BLEND IN — first open`: **Run full setup** применит Input System/Linear/URP и сгенерирует сцены + конфиг-ассеты. (Или меню `BLEND IN/Setup/Apply Project Settings` вручную.)

### Play Mode
- Открыть `Assets/_BlendIn/Scenes/Bootstrap.unity` → Play. Bootstrap входит в MainMenuState; в логе `[BLEND IN] Bootstrap complete`.

### Сборки (UNITY_PATH обязателен, без sudo)
```bash
export UNITY_PATH=~/Unity/Hub/Editor/6000.0.32f1/Editor/Unity
./build-linux.sh          # Builds/Linux/BLEND_IN.x86_64
./build-windows.sh        # Builds/Windows/BLEND_IN.exe (нужен модуль Windows)
./build-server-linux.sh   # Builds/DedicatedServer/Linux/BLEND_IN_Server.x86_64 (нужен модуль Linux Server)
./run-tests.sh            # EditMode тесты → TestResults/editmode-results.xml
./package-release.sh      # архивы + SHA-256 в Builds/Release/
```
- Скрипты сперва выполняют `CiPipeline.Prepare` (настройки + генерация), затем сборку.
- Готовые сборки: `Builds/Linux`, `Builds/Windows`, `Builds/DedicatedServer/Linux`, архивы: `Builds/Release`.
- Запуск сервера / подключение клиента: **недоступно до Phase 3** — сетевого кода нет.

### Тесты
- `./run-tests.sh` (EditMode). PlayMode-сцены тестов: папка создана, тестов пока нет.

---

## CHANGELOG

### 0.1.0-foundation — 2026-12-13
- **Добавлено:**
  - Полное дерево каталогов по spec §39; `Tools/BLEND_IN-spec.txt` (копия спецификации).
  - Core: GameBootstrap, ServiceRegistry, EventBus, GameStateMachine + 6 состояний, SceneLoadingService, MatchService (+MatchRules, MatchConfig, MatchScore), MapService, MapVoteTally, MapDefinition, SceneNames.
  - Gameplay: IdentificationResolver (чистая логика), IdentificationService, IdentificationConfig, BlendAction, BlendModeService.
  - Missions: MissionDefinition, MissionCatalog, MissionGenerator, MissionService.
  - Events: RandomEventDefinition, EventCatalog, EventScheduler, EventService.
  - Abilities: AbilityDefinition, AbilityCatalog, CooldownTracker, AbilityService.
  - Economy: LevelCurve, EconomyConfig, RewardTable, EconomyService, RewardService.
  - Progression: UpgradeDefinition, UpgradeService, AchievementService (скелет).
  - Data: SaveSchema, PlayerProfileData, SaveService.
  - Networking: NetworkSessionOptions, INetworkService/ILobbyService/IMatchmakingService + локальные реализации.
  - AI: NpcStateId, NpcArchetype, NpcService (скелет). UI: ScreenId, UiService. Input: GameAction, InputService (заглушка). Localization: LocalizationService.
  - 16 asmdef; Packages/manifest.json (URP 17.0.3, Input System 1.11.2, AI Navigation 2.0.5, NGO 2.1.4, Transport 1.5.1, Cinemachine 3.1.2, Test Framework 1.4.5, uGUI 2.0.0); ProjectVersion.txt 6000.0.32f1.
  - Editor: BlendInProjectSetup (Input System + Linear + URP + первый запуск), BlendInSceneGenerator (11 сцен + Build Settings), BlendInConfigGenerator (MatchConfig, EconomyConfig, IdentificationConfig, 6 MapDefinition, 12 способностей, 15 событий, 6 миссий, каталоги), BuildPlayerEditor (3 executeMethod), TestRunnerEditor, CiPipeline.
  - EditMode-тесты: LevelCurve (6), EconomyReward (4), IdentificationResolver (6), MissionGenerator (6), CooldownTracker (6), MapVote (7), MatchRules (8) — 43 теста.
  - build-linux.sh, build-windows.sh, build-server-linux.sh, run-tests.sh, package-release.sh (UNITY_PATH env, без sudo). .gitignore.
- **Изменено/удалено:** — (первый коммит).
- **Сцены:** ни одна не коммитилась (генерируются в Unity).
- **Зависимости:** см. manifest.json выше.
- **Почему так:** код-без-Unity среда ⇒ сцены/настройки через Editor-скрипты; честные заглушки вместо фиктивного мультиплеера (spec §51).

---

## TESTING REPORT

**Важно и честно: тесты НАПИСАНЫ, но НЕ ЗАПУСКАЛИСЬ.** Unity Editor в среде разработки отсутствует; компиляция проекта и прогон EditMode-тестов не выполнялись. Ни один результат ниже не является подтверждённым прогоном.

- **Написано (не исполнено):** 43 EditMode-теста в `Assets/_BlendIn/Tests/EditMode/` (LevelCurveTests, EconomyRewardTests, IdentificationResolverTests, MissionGeneratorTests, CooldownTrackerTests, MapVoteTests, MatchRulesTests).
- **Команда прогона:** `./run-tests.sh` (нужен Unity) — результаты упадут в `TestResults/editmode-results.xml`.
- **Проверенные платформы:** нет. **Проверенные разрешения:** нет. **Производительность:** не измерялась.
- **Найденные ошибки:** в процессе написания исправлены локальные проблемы кода (зависимость UniTask убрана из контракта сцены; цикл Core→Gameplay устранён через generic tick; invalid-config тест перестроен на SerializedObject).
- **Ограничения среды:** нет Unity ⇒ нет компиляции C#, нет валидации serialized-полей через SerializedObject под реальным импортером, нет проверки совместимости версий пакетов.
- **Что считать подтверждённым:** только структуру файлов и их содержимое в репозитории. Всё остальное — ожидания, которые должен проверить первый запуск в Unity.

---

## KNOWN ISSUES

- **Не компилировалось никогда** — вероятны ошибки первой сборки (опечатки, сигнатуры Unity API). Первое открытие в Unity — обязательный шаг.
- **Serialized-поля:** генераторы и тесты обращаются к приватным полям по имени (`_mapId`, `_playerCount`…) — компилятор не поймает переименование; при рефакторинге обновлять имена синхронно.
- **URP-настройка кодом** (`UniversalRendererData` через `new` + SerializedObject) может отличаться в минорных версиях URP 17.x; если `ConfigureUrp` упадёт, fallback — вручную создать URP Asset в Editor.
- **.meta-файлы и Library** отсутствуют; первый импорт создаст их — закоммитить .meta (spec §46).
- **TestRunnerEditor.RunEditModeTests** — второстепенный путь (основной: `run-tests.sh` с нативным `-runTests`); TestRunnerApi.Execute асинхронен, поэтому batch-использование executeMethod может завершиться до колбэков. Не полагаться на него в CI до проверки в Unity.
- **Технический долг:** AchievementService без порогов; EventService не завершает события по длительности (нет мировых эффектов); LocalizationService без сериализованных таблиц; нет PlayMode-тестов.
- **Сетевые ограничения:** онлайн полностью отсутствует (Phase 3).
- **Linux/Windows runtime:** не тестировались — сборок нет.

---

## ROADMAP

**Завершено (Phase 0–1):** окружение задокументировано; архитектура, bootstrap, FSM, сохранения, конфиги, контракты ввода, Editor-генераторы, тесты, build-скрипты — как код.

**Текущая задача:** верификация в Unity 6 (открыть проект, setup, компиляция, прогон EditMode-тестов, закоммитить .meta).

**Далее — Phase 2 (Vertical Slice):** одна полная карта (Metro), персонаж (модель/контроллер/камера Cinemachine), NPC (NavMesh + utility AI + behavior points + пул), IDENTIFY в мире (видимость/близость), один раунд end-to-end, Practice Mode, оставшиеся 19 шаблонов миссий, PlayerService/CharacterService/InteractionService/RoundService, Input System wiring (blend_in_controls.inputactions), реальные анимации BLEND MODE.

**Приоритеты:** работающий игровой цикл > количество фич (spec §50). Phase 3 мультиплеер → Phase 4 арт/6 карт → Phase 5 события/способности/AI-соперники → Phase 6 premium UI → Phase 7 прогрессия → Phase 8 полировка/локализация → Phase 9 QA → Phase 10 релиз.

**Критерии завершения Phase 2:** один раунд в Practice Mode от загрузки карты до Results с начислением награды; ≥1 миссия, IDENTIFY, BLEND MODE работают; 60+ NPC при 60 FPS на среднем ПК (замер Profiler).

---

## AI HANDOFF

**Читать первым:** этот файл → `Tools/BLEND_IN-spec.txt` (разделы 39–51) → `Assets/_BlendIn/Code/Core/GameBootstrap.cs` → asmdef-граф выше.

**Как устроен:** корень репозитория = корень Unity-проекта. Вся игра — plain C# сервисы под одним `GameBootstrap` (нет статики, нет god-класса). Правила и генерация — чистые классы (EditMode-тестируемые), Unity API — только на краях (SceneLoadingService, SaveService, Editor).

**Уже реализовано:** см. таблицу сервисов и GAME SYSTEMS. **Реально протестировано:** ничего (Unity не запускался) — см. TESTING REPORT.

**Что запрещено ломать:**
- Граф зависимостей asmdef (Core не ссылается на фичевые модули).
- Порядок регистрации сервисов в GameBootstrap.
- Чистоту `MatchRules`/`LevelCurve`/`RewardTable`/`IdentificationResolver`/`MissionGenerator`/`EventScheduler`/`MapVoteTally`/`CooldownTracker` — на них завязаны тесты.
- Честность статусов: не выдавать заглушки за работающие системы, не фейкать тесты/сборки (spec §51).

**Соглашения:** приватные поля `_camelCase` + `[SerializeField]`; доступ через свойства; события игры — структуры-сообщения через EventBus; никакого `any`/`dynamic`; XML-doc на публичных членах; исключения не глотать.

**Запуск/тест:** см. BUILD AND RUN. **Следующий шаг:** Phase 2 вертикальный срез (см. ROADMAP) — начать с открытия проекта в Unity, исправления возможных ошибок компиляции, прогона EditMode-тестов и коммита .meta.

**Как обновлять readmeai.md:** после каждого значимого этапа — CURRENT VERSION, CHANGELOG (не удалять историю), TESTING REPORT (только реальные прогоны), KNOWN ISSUES, точку остановки в AI HANDOFF.
�ки в AI HANDOFF.
