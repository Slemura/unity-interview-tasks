using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace InterviewTasks.Content.LevelLine
{
    public interface IRemoteConfig
    {
        UniTask<bool> FetchAsync(TimeSpan timeout);
        string GetString(string key, string defaultValue);
    }

    public interface IAnalytics
    {
        void SetUserProperty(string name, string value);
    }

    public sealed class PlayerSave
    {
        public string Line;
        public int LevelIndex;
    }

    public sealed class LevelLineSelector
    {
        private const string LineKey = "level_line";
        private const string DefaultLine = "line_a";

        private readonly IRemoteConfig _remote;
        private readonly IAnalytics _analytics;
        private readonly PlayerSave _save;

        public LevelLineSelector(IRemoteConfig remote, IAnalytics analytics, PlayerSave save)
        {
            _remote = remote;
            _analytics = analytics;
            _save = save;
        }

        public async UniTask<string> ResolveAsync()
        {
            await _remote.FetchAsync(TimeSpan.FromSeconds(2));

            string line = _remote.GetString(LineKey, DefaultLine);

            _save.Line = line;
            _analytics.SetUserProperty(LineKey, line);

            return line;
        }
    }

    public sealed class LevelProvider
    {
        private readonly Dictionary<string, string[]> _levelsByLine;
        private readonly PlayerSave _save;

        public LevelProvider(Dictionary<string, string[]> levelsByLine, PlayerSave save)
        {
            _levelsByLine = levelsByLine;
            _save = save;
        }

        public string GetCurrentLevelId()
        {
            string[] levels = _levelsByLine[_save.Line];

            return levels[_save.LevelIndex];
        }
    }
}
