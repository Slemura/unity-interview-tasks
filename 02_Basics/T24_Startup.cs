using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace InterviewTasks.Basics.Startup
{
    public sealed class StartupLoader
    {
        private const int MaxAttempts = 3;

        private readonly List<string> _loaded = new List<string>();

        public IReadOnlyList<string> Loaded => _loaded;

        public async UniTask<string> RunWithRetryAsync(CancellationToken token)
        {
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                try
                {
                    string result = await RunAsync(token);

                    return result;
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("Startup attempt failed: " + exception.Message);
                }
            }

            return null;
        }

        private async UniTask<string> RunAsync(CancellationToken token)
        {
            UniTask<string> configTask = LoadAsync("config", 100, token);
            UniTask<string> profileTask = LoadAsync("profile", 300, token);

            _ = WarmUpShopAsync(token);

            await UniTask.WhenAll(configTask, profileTask);

            string config = await configTask;
            string profile = await profileTask;

            return config + "+" + profile;
        }

        private async UniTask<string> LoadAsync(string name, int milliseconds, CancellationToken token)
        {
            await UniTask.Delay(milliseconds, cancellationToken: token);

            _loaded.Add(name);

            return name;
        }

        private async UniTask WarmUpShopAsync(CancellationToken token)
        {
            await UniTask.Delay(200, cancellationToken: token);

            throw new InvalidOperationException("Shop is not available");
        }
    }
}
