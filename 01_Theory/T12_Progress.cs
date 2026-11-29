using System;

namespace InterviewTasks.Theory.Progress
{
    public interface ISaveStorage
    {
        void Save(int lastCompletedLevel);
    }

    public interface IAnalytics
    {
        void Send(string eventName, int value);
    }

    public interface IWallet
    {
        void Add(int coins);
    }

    public sealed class ProgressService
    {
        private readonly ISaveStorage _storage;

        private int _lastCompletedLevel;

        public int LastCompletedLevel => _lastCompletedLevel;

        public static event Action<int> LevelCompleted = delegate { };

        public ProgressService(ISaveStorage storage)
        {
            _storage = storage;
        }

        public void Complete(int level)
        {
            _lastCompletedLevel = level;
            LevelCompleted(level);
            _storage.Save(_lastCompletedLevel);
        }
    }

    public sealed class QuestTracker : IDisposable
    {
        private int _completedCount;

        public int CompletedCount => _completedCount;

        public QuestTracker()
        {
            ProgressService.LevelCompleted += level => OnLevelCompleted(level);
        }

        public void Dispose()
        {
            ProgressService.LevelCompleted -= level => OnLevelCompleted(level);
        }

        private void OnLevelCompleted(int level)
        {
            _completedCount++;
        }
    }

    public sealed class AnalyticsTracker
    {
        private readonly IAnalytics _analytics;

        public AnalyticsTracker(IAnalytics analytics)
        {
            _analytics = analytics;
            ProgressService.LevelCompleted += OnLevelCompleted;
        }

        private void OnLevelCompleted(int level)
        {
            if (level <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(level));
            }

            _analytics.Send("level_complete", level);
        }
    }

    public sealed class RewardGranter
    {
        private const int CoinsPerLevel = 50;

        private readonly IWallet _wallet;

        public RewardGranter(IWallet wallet)
        {
            _wallet = wallet;
            ProgressService.LevelCompleted += OnLevelCompleted;
        }

        private void OnLevelCompleted(int level)
        {
            _wallet.Add(CoinsPerLevel);
        }
    }

    public sealed class GameSession
    {
        private readonly ProgressService _progress;
        private readonly IAnalytics _analytics;
        private readonly IWallet _wallet;

        public GameSession(ProgressService progress, IAnalytics analytics, IWallet wallet)
        {
            _progress = progress;
            _analytics = analytics;
            _wallet = wallet;
        }

        public int Play()
        {
            var quests = new QuestTracker();
            var analytics = new AnalyticsTracker(_analytics);
            var rewards = new RewardGranter(_wallet);

            _progress.Complete(0);
            quests.Dispose();
            _progress.Complete(1);

            return quests.CompletedCount;
        }
    }
}
