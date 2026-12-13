using System.IO;
using BlendIn.Abilities;
using BlendIn.Core;
using BlendIn.Economy;
using BlendIn.Events;
using BlendIn.Gameplay;
using BlendIn.Missions;
using UnityEditor;
using UnityEngine;

namespace BlendIn.Editor
{
    /// <summary>
    /// Creates the Config assets: MatchConfig, EconomyConfig, IdentificationConfig,
    /// six MapDefinitions, the 12 launch AbilityDefinitions, the 15 launch event
    /// definitions and catalog assets referencing them. Idempotent — existing assets
    /// are never overwritten.
    /// </summary>
    public static class BlendInConfigGenerator
    {
        private const string ConfigRoot = "Assets/_BlendIn/Config";

        /// <summary>Menu: BLEND IN/Generate/Config Assets.</summary>
        [MenuItem("BLEND IN/Generate/Config Assets", priority = 1)]
        public static void GenerateAll()
        {
            CreateIfMissing<MatchConfig>($"{ConfigRoot}/MatchConfig.asset");

            CreateIfMissing<EconomyConfig>($"{ConfigRoot}/EconomyConfig.asset");
            CreateIfMissing<IdentificationConfig>($"{ConfigRoot}/IdentificationConfig.asset");

            GenerateMaps();
            GenerateAbilities();
            GenerateEvents();
            GenerateMissions();

            AssetDatabase.SaveAssets();
            Debug.Log("[BLEND IN] Config assets generated under " + ConfigRoot);
        }

        private static void GenerateMaps()
        {
            (string id, string display, string feature, int npc)[] maps =
            {
                ("metro", "Metro", "Moving trains and platforms reshape crowd flow", 120),
                ("shopping_mall", "Shopping Mall", "Shop windows, escalators and queues", 130),
                ("museum", "Museum", "Exhibit halls with guards and quiet zones", 90),
                ("airport", "Airport", "Terminals, departures boards and security lines", 140),
                ("city_square", "City Square", "Open plaza with performers and benches", 150),
                ("grand_hotel", "Grand Hotel", "Lobby, mezzanine and service corridors", 110)
            };

            foreach ((string id, string display, string feature, int npc) in maps)
                CreateMap($"{ConfigRoot}/Maps/Map_{id}.asset", id, display, feature, npc);
        }

        private static void CreateMap(string path, string id, string display, string feature, int npc)
        {
            MapDefinition map = CreateIfMissing<MapDefinition>(path);
            if (map == null)
                return;
            // SceneName follows SceneNames constants (PascalCase file names).
            string sceneName = char.ToUpperInvariant(id[0]) + id.Substring(1);
            var so = new SerializedObject(map);
            so.FindProperty("_mapId").stringValue = id;
            so.FindProperty("_sceneName").stringValue = sceneName;
            so.FindProperty("_displayName").stringValue = display;
            so.FindProperty("_description").stringValue = $"{display} — one of six launch maps.";
            so.FindProperty("_uniqueFeature").stringValue = feature;
            so.FindProperty("_npcCount").intValue = npc;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void GenerateAbilities()
        {
            (string id, string name, AbilityKind kind, float cd, float dur, int lvl)[] abilities =
            {
                ("mimic", "Mimic", AbilityKind.Active, 45f, 20f, 1),
                ("distraction", "Distraction", AbilityKind.Active, 40f, 8f, 1),
                ("decoy", "Decoy", AbilityKind.Active, 60f, 12f, 3),
                ("quick_change", "Quick Change", AbilityKind.Active, 35f, 0f, 2),
                ("ghost_walk", "Ghost Walk", AbilityKind.Active, 50f, 6f, 4),
                ("observer", "Observer", AbilityKind.Active, 55f, 10f, 5),
                ("crowd_magnet", "Crowd Magnet", AbilityKind.Active, 70f, 15f, 6),
                ("misdirection", "Misdirection", AbilityKind.Active, 65f, 10f, 8),
                ("routine", "Routine", AbilityKind.Passive, 0f, 0f, 1),
                ("calm", "Calm", AbilityKind.Passive, 0f, 0f, 3),
                ("second_chance", "Second Chance", AbilityKind.Passive, 0f, 0f, 6),
                ("fast_learner", "Fast Learner", AbilityKind.Passive, 0f, 0f, 9)
            };

            foreach ((string id, string name, AbilityKind kind, float cd, float dur, int lvl) in abilities)
            {
                AbilityDefinition ability = CreateIfMissing<AbilityDefinition>(
                    $"{ConfigRoot}/Abilities/Ability_{id}.asset");
                if (ability == null)
                    continue;
                var so = new SerializedObject(ability);
                so.FindProperty("_abilityId").stringValue = id;
                so.FindProperty("_displayName").stringValue = name;
                so.FindProperty("_description").stringValue =
                    $"{name} — launch ability (spec section 23). Effect wiring lands in Phase 5.";
                so.FindProperty("_kind").enumValueIndex = (int)kind;
                so.FindProperty("_cooldownSeconds").floatValue = cd;
                so.FindProperty("_durationSeconds").floatValue = dur;
                so.FindProperty("_unlockLevel").intValue = lvl;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            BuildCatalog<AbilityCatalog, AbilityDefinition>(
                $"{ConfigRoot}/Abilities", "AbilityCatalog.asset",
                "_abilities", "abilities",
                a => a.AbilityId);
        }

        private static void GenerateEvents()
        {
            string[] events =
            {
                "crowd_rush", "phone_notification", "attention_shift", "power_interruption",
                "quiet_moment", "group_movement", "lost_item", "temporary_closure",
                "vip_visitor", "schedule_change", "security_announcement", "unexpected_queue",
                "public_performance", "coffee_break", "distraction"
            };

            foreach (string id in events)
            {
                RandomEventDefinition definition = CreateIfMissing<RandomEventDefinition>(
                    $"{ConfigRoot}/Events/Event_{id}.asset");
                if (definition == null)
                    continue;
                var so = new SerializedObject(definition);
                so.FindProperty("_eventId").stringValue = id;
                so.FindProperty("_displayName").stringValue =
                    char.ToUpperInvariant(id[0]) + id.Substring(1).Replace('_', ' ');
                so.FindProperty("_durationSeconds").floatValue = 30f;
                so.FindProperty("_cooldownSeconds").floatValue = 90f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            BuildCatalog<EventCatalog, RandomEventDefinition>(
                $"{ConfigRoot}/Events", "EventCatalog.asset",
                "_events", "events",
                e => e.EventId);
        }

        private static void GenerateMissions()
        {
            // Starter set (6 of the 25 required templates); the rest arrive in Phase 2
            // together with their objective behaviours.
            (string id, string title, MissionDifficulty diff)[] missions =
            {
                ("visit_three_zones", "Visit three zones", MissionDifficulty.Easy),
                ("buy_coffee", "Buy a coffee", MissionDifficulty.Easy),
                ("bench_15s", "Sit on a bench for 15 seconds", MissionDifficulty.Easy),
                ("deliver_envelope", "Deliver the envelope", MissionDifficulty.Medium),
                ("follow_npc", "Follow an NPC for 30 seconds", MissionDifficulty.Medium),
                ("find_accessory", "Find the person with the accessory", MissionDifficulty.Hard)
            };

            foreach ((string id, string title, MissionDifficulty diff) in missions)
            {
                MissionDefinition mission = CreateIfMissing<MissionDefinition>(
                    $"{ConfigRoot}/Missions/Mission_{id}.asset");
                if (mission == null)
                    continue;
                var so = new SerializedObject(mission);
                so.FindProperty("_missionId").stringValue = id;
                so.FindProperty("_title").stringValue = title;
                so.FindProperty("_difficulty").enumValueIndex = (int)diff;
                so.FindProperty("_scoreReward").intValue =
                    diff == MissionDifficulty.Easy ? 100 : diff == MissionDifficulty.Medium ? 200 : 300;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            BuildCatalog<MissionCatalog, MissionDefinition>(
                $"{ConfigRoot}/Missions", "MissionCatalog.asset",
                "_missions", "missions",
                m => m.MissionId);
        }

        private static void BuildCatalog<TCatalog, TDefinition>(
            string folder, string catalogName, string arrayField, string subFolder,
            System.Func<TDefinition, string> idOf)
            where TCatalog : ScriptableObject
            where TDefinition : ScriptableObject
        {
            string catalogPath = $"{ConfigRoot}/{subFolder}/{catalogName}";
            TCatalog catalog = LoadOrCreate<TCatalog>(catalogPath);
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(TDefinition).Name, new[] { folder });
            var entries = new TDefinition[guids.Length];
            for (int i = 0; i < guids.Length; i++)
                entries[i] = AssetDatabase.LoadAssetAtPath<TDefinition>(
                    AssetDatabase.GUIDToAssetPath(guids[i]));

            var so = new SerializedObject(catalog);
            so.FindProperty(arrayField).arraySize = entries.Length;
            for (int i = 0; i < entries.Length; i++)
                so.FindProperty(arrayField).GetArrayElementAtIndex(i).objectReferenceValue = entries[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T CreateIfMissing<T>(string path) where T : ScriptableObject
        {
            if (File.Exists(path))
                return AssetDatabase.LoadAssetAtPath<T>(path);
            T asset = ScriptableObject.CreateInstance<T>();
            string folder = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(folder) && !AssetDatabase.IsValidFolder(folder))
                EnsureFolder(folder);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
                return existing;
            T asset = ScriptableObject.CreateInstance<T>();
            string folder = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(folder) && !AssetDatabase.IsValidFolder(folder))
                EnsureFolder(folder);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
