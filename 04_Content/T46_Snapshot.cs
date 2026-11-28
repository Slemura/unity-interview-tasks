using System;
using System.Collections.Generic;
using UnityEngine;

namespace InterviewTasks.Content.Snapshot
{
    [Serializable]
    public sealed class LevelDefinition
    {
        public string Id;
        public string Title;
        public int Width;
        public int Height;
        public int MovesLimit;
        public List<string> Cards = new List<string>();
    }

    [Serializable]
    public sealed class BoardSnapshot
    {
        public string LevelId;
        public int Fingerprint;
        public int MovesLeft;
        public List<string> Cards = new List<string>();
    }

    public static class SnapshotRules
    {
        public static int ComputeFingerprint(LevelDefinition level)
        {
            string json = JsonUtility.ToJson(level);

            return json.GetHashCode();
        }

        public static BoardSnapshot Capture(LevelDefinition level, List<string> cards, int movesLeft)
        {
            var snapshot = new BoardSnapshot();
            snapshot.LevelId = level.Id;
            snapshot.Fingerprint = ComputeFingerprint(level);
            snapshot.MovesLeft = movesLeft;
            snapshot.Cards = cards;

            return snapshot;
        }

        public static bool CanRestore(BoardSnapshot snapshot, LevelDefinition level)
        {
            int fingerprint = ComputeFingerprint(level);

            return snapshot.LevelId == level.Id && snapshot.Fingerprint == fingerprint;
        }
    }
}
