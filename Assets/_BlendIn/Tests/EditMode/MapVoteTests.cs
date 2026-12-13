using BlendIn.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace BlendIn.Tests.EditMode
{
    /// <summary>Map voting rules (spec section 29): changeable votes, seeded tie break.</summary>
    public sealed class MapVoteTests
    {
        private readonly System.Collections.Generic.List<Object> _created =
            new System.Collections.Generic.List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object asset in _created)
                Object.DestroyImmediate(asset);
            _created.Clear();
        }

        private MapDefinition CreateMap(string id, string sceneName)
        {
            MapDefinition map = ScriptableObject.CreateInstance<MapDefinition>();
            _created.Add(map);
            var so = new SerializedObject(map);
            so.FindProperty("_mapId").stringValue = id;
            so.FindProperty("_sceneName").stringValue = sceneName;
            so.ApplyModifiedPropertiesWithoutUndo();
            return map;
        }

        [Test]
        public void Vote_CountsPerCandidate()
        {
            MapDefinition a = CreateMap("a", "Airport");
            MapDefinition b = CreateMap("b", "Museum");
            MapDefinition c = CreateMap("c", "Metro");
            var tally = new MapVoteTally(new[] { a, b, c }, seed: 1);

            Assert.IsTrue(tally.Vote(1, "a"));
            Assert.IsTrue(tally.Vote(2, "a"));
            Assert.IsTrue(tally.Vote(3, "c"));

            Assert.AreEqual(2, tally.Counts()["a"]);
            Assert.AreEqual(0, tally.Counts()["b"]);
            Assert.AreEqual(1, tally.Counts()["c"]);
        }

        [Test]
        public void Player_CanChangeVote_BeforeTimerEnds()
        {
            MapDefinition a = CreateMap("a", "Airport");
            MapDefinition b = CreateMap("b", "Museum");
            var tally = new MapVoteTally(new[] { a, b, CreateMap("c", "Metro") }, seed: 1);

            tally.Vote(1, "a");
            tally.Vote(1, "b"); // Changed vote, not an extra one.

            Assert.AreEqual(0, tally.Counts()["a"]);
            Assert.AreEqual(1, tally.Counts()["b"]);
        }

        [Test]
        public void Vote_ForNonCandidate_IsRejected()
        {
            MapDefinition a = CreateMap("a", "Airport");
            var tally = new MapVoteTally(new[] { a, CreateMap("b", "Museum"), CreateMap("c", "Metro") }, seed: 1);

            Assert.IsFalse(tally.Vote(1, "grand_hotel"));
            Assert.AreEqual(0, tally.Counts()["a"]);
        }

        [Test]
        public void Majority_Wins()
        {
            MapDefinition a = CreateMap("a", "Airport");
            MapDefinition b = CreateMap("b", "Museum");
            var tally = new MapVoteTally(new[] { a, b, CreateMap("c", "Metro") }, seed: 1);

            tally.Vote(1, "b");
            tally.Vote(2, "b");

            Assert.AreEqual("Museum", tally.ResolveWinner().SceneName);
        }

        [Test]
        public void Tie_IsBroken_DeterministicallyAmongLeaders()
        {
            MapDefinition a = CreateMap("a", "Airport");
            MapDefinition b = CreateMap("b", "Museum");
            MapDefinition c = CreateMap("c", "Metro");
            var tally = new MapVoteTally(new[] { a, b, c }, seed: 99);

            tally.Vote(1, "a");
            tally.Vote(2, "b");

            MapDefinition winner = tally.ResolveWinner();
            CollectionAssert.Contains(new[] { "Airport", "Museum" }, winner.SceneName);

            // Same seed → same winner; the tie break is reproducible.
            MapDefinition winnerAgain = tally.ResolveWinner();
            Assert.AreEqual(winner.MapId, winnerAgain.MapId);
        }

        [Test]
        public void WithdrawVote_ReducesCount()
        {
            MapDefinition a = CreateMap("a", "Airport");
            var tally = new MapVoteTally(new[] { a, CreateMap("b", "Museum"), CreateMap("c", "Metro") }, seed: 1);

            tally.Vote(1, "a");
            tally.WithdrawVote(1);
            Assert.AreEqual(0, tally.Counts()["a"]);
        }

        [Test]
        public void DuplicateCandidates_AreRejected()
        {
            MapDefinition a = CreateMap("a", "Airport");
            Assert.Throws<System.ArgumentException>(
                () => new MapVoteTally(new[] { a, a, CreateMap("b", "Museum") }, seed: 1));
        }
    }
}
