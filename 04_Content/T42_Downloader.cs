using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace InterviewTasks.Content.Downloader
{
    public sealed class ContentDownloader
    {
        private const float StallTimeoutSeconds = 15f;
        private const int MaxAttempts = 3;

        public async UniTask<bool> DownloadAsync(string key, IProgress<float> progress, CancellationToken token)
        {
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                AsyncOperationHandle handle = Addressables.DownloadDependenciesAsync(key);

                float lastPercent = 0f;
                float lastChangeTime = Time.time;

                while (handle.IsDone == false)
                {
                    float percent = handle.PercentComplete;

                    if (percent > lastPercent)
                    {
                        lastPercent = percent;
                        lastChangeTime = Time.time;
                    }

                    float idleSeconds = Time.time - lastChangeTime;

                    if (idleSeconds > StallTimeoutSeconds)
                    {
                        Addressables.Release(handle);
                        break;
                    }

                    progress.Report(percent);
                    await UniTask.Yield(token);
                }

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
