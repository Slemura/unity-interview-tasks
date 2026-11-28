using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace InterviewTasks.Content.Queue
{
    public interface IDownloader
    {
        UniTask DownloadAsync(string key, CancellationToken token);
    }

    public sealed class DownloadRequest
    {
        public readonly string Key;
        public readonly int Priority;

        public DownloadRequest(string key, int priority)
        {
            Key = key;
            Priority = priority;
        }
    }

    public sealed class DownloadQueue
    {
        private readonly List<DownloadRequest> _requests = new List<DownloadRequest>();
        private readonly IDownloader _downloader;

        private CancellationTokenSource _current;

        public DownloadQueue(IDownloader downloader)
        {
            _downloader = downloader;
        }

        public void Enqueue(string key, int priority)
        {
            _requests.Add(new DownloadRequest(key, priority));
            _requests.Sort(CompareByPriority);
        }

        public async UniTask RunAsync()
        {
            foreach (DownloadRequest request in _requests)
            {
                _current = new CancellationTokenSource();
                await _downloader.DownloadAsync(request.Key, _current.Token);
            }
        }

        public async UniTask DownloadNowAsync(string key)
        {
            _current?.Cancel();
            await _downloader.DownloadAsync(key, CancellationToken.None);
        }

        private static int CompareByPriority(DownloadRequest first, DownloadRequest second)
        {
            return first.Priority.CompareTo(second.Priority);
        }
    }
}
