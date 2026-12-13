using System.Collections.Generic;
using BlendIn.Missions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace BlendIn.Tests.EditMode
{
    /// <summary>Mission generation and validation (spec section 13).</summary>
    public sealed class MissionGeneratorTests
    {
        private const string Metro = "Metro";
        private const string Airport = "Airport";

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object asset in _created)
                Object.DestroyImmediate(asset);
            _created.Clear();
        }

        private MissionDefinition CreateMission(string id, MissionDifficulty difficulty, params string[] maps)
        {
            MissionDefinition mission = ScriptableObject.CreateInstance<MissionDefinition>();
            _created.Add(mission);
            var so = new SerializedObject(mission);
            so.FindProperty("_missionId").stringValue = id;
            so.FindProperty("_title").stringValue = id;
            so.FindProperty("_difficulty").enumValueIndex = (int)difficulty;
            so.FindProperty("_supportedMaps").arraySize = maps.Length;
            for (int i = 0; i < maps.Length; i++)
                so.FindProperty("_supportedMaps").GetArrayElementAtIndex(i).stringValue = maps[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return mission;
        }

        private MissionCatalog CreateCatalog(params MissionDefinition[] missions)
        {
            MissionCatalog catalog = ScriptableObject.CreateInstance<MissionCatalog>();
            _created.Add(catalog);
            var so = new SerializedObject(catalog);
            so.FindProperty("_missions").arraySize = missions.Length;
            for (int i = 0; i < missions.Length; i++)
                so.FindProperty("_missions").GetArrayElementAtIndex(i).objectReferenceValue = missions[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        [Test]
        public void Generate_ReturnsOnlyMapSupportedMissions()
        {
            MissionCatalog catalog = CreateCatalog(
                CreateMission("metro_only", MissionDifficulty.Easy, Metro),
                CreateMission("airport_only", MissionDifficulty.Easy, Airport),
                CreateMission("everywhere", MissionDifficulty.Easy));

            List<MissionDefinition> result = MissionGenerator.Generate(catalog, Airport, 2, seed: 7);

            Assert.AreEqual(2, result.Count);
            CollectionAssert.AreEquivalent(
                new[] { "airport_only", "everywhere" },
                new[] { result[0].MissionId, result[1].MissionId });
        }

        [Test]
        public void Generate_IsDeterministicUnderSeed()
        {
            MissionCatalog catalog = CreateCatalog(
                CreateMission("a", MissionDifficulty.Easy),
                CreateMission("b", MissionDifficulty.Medium),
                CreateMission("c", MissionDifficulty.Hard),
                CreateMission("d", MissionDifficulty.Special));

            List<MissionDefinition> first = MissionGenerator.Generate(catalog, Metro, 3, seed: 42);
            List<MissionDefinition> second = MissionGenerator.Generate(catalog, Metro, 3, seed: 42);

            Assert.AreEqual(first[0].MissionId, second[0].MissionId);
            Assert.AreEqual(first[1].MissionId, second[1].MissionId);
            Assert.AreEqual(first[2].MissionId, second[2].MissionId);
        }

        [Test]
        public void Generate_NeverDuplicates()
        {
            MissionCatalog catalog = CreateCatalog(
                CreateMission("a", MissionDifficulty.Easy),
                CreateMission("b", MissionDifficulty.Easy),
                CreateMission("c", MissionDifficulty.Easy));

            List<MissionDefinition> result = MissionGenerator.Generate(catalog, Metro, 3, seed: 1);

            HashSet<string> ids = new HashSet<string>();
            foreach (MissionDefinition mission in result)
                Assert.IsTrue(ids.Add(mission.MissionId), $"Duplicate mission id: {mission.MissionId}");
        }

        [Test]
        public void Generate_Throws_WhenMapSupportsTooFew()
        {
            MissionCatalog catalog = CreateCatalog(
                CreateMission("airport_only", MissionDifficulty.Easy, Airport));

            Assert.Throws<System.InvalidOperationException>(
                () => MissionGenerator.Generate(catalog, Metro, 1, seed: 0));
        }

        [Test]
        public void Validate_RejectsUnsupportedAndDuplicates()
        {
            MissionCatalog catalog = CreateCatalog(
                CreateMission("metro_only", MissionDifficulty.Easy, Metro),
                CreateMission("metro_only", MissionDifficulty.Easy, Metro));

            List<MissionDefinition> duplicated = new List<MissionDefinition>
            {
                catalog.Missions[0], catalog.Missions[1]
            };
            Assert.IsFalse(MissionGenerator.Validate(duplicated, Metro));

            List<MissionDefinition> unsupported = new List<MissionDefinition> { catalog.Missions[0] };
            Assert.IsFalse(MissionGenerator.Validate(unsupported, Airport));

            List<MissionDefinition> valid = new List<MissionDefinition> { catalog.Missions[0] };
            Assert.IsTrue(MissionGenerator.Validate(valid, Metro));
        }

        [Test]
        public void Generate_SpreadsDifficulties_WhenAvailable()
        {
            MissionCatalog catalog = CreateCatalog(
                CreateMission("e1", MissionDifficulty.Easy),
                CreateMission("e2", MissionDifficulty.Easy),
                CreateMission("m1", MissionDifficulty.Medium),
                CreateMission("h1", MissionDifficulty.Hard));

            List<MissionDefinition> result = MissionGenerator.Generate(catalog, Metro, 3, seed: 5);
            CollectionAssert.AreEquivalent(
                new[] { MissionDifficulty.Easy, MissionDifficulty.Medium, MissionDifficulty.Hard },
                new[]
                {
                    result[0].Difficulty, result[1].Difficulty, result[2].Difficulty
                });
        }
    }
}
