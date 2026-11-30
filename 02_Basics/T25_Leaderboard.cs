using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace InterviewTasks.Basics.Leaderboard
{
    public sealed class LeaderboardScreen : MonoBehaviour
    {
        [SerializeField] private Text _title;
        [SerializeField] private Text _rows;
        [SerializeField] private GameObject _spinner;

        private CancellationTokenSource _cancellation;

        public void SelectTab(int tab)
        {
            _title.text = "Tab " + tab;
            LoadTabAsync(tab).Forget();
        }

        public void Close()
        {
            Destroy(gameObject);
        }

        private async UniTaskVoid LoadTabAsync(int tab)
        {
            _cancellation?.Cancel();
            _cancellation = new CancellationTokenSource();
            _spinner.SetActive(true);

            try
            {
                string rows = await RequestAsync(tab, _cancellation.Token);

                _rows.text = rows;
            }
            finally
            {
                _spinner.SetActive(false);
                _cancellation.Dispose();
                _cancellation = null;
            }
        }

        private async UniTask<string> RequestAsync(int tab, CancellationToken token)
        {
            int milliseconds = tab == 0 ? 800 : 200;

            await UniTask.Delay(milliseconds, ignoreTimeScale: true, cancellationToken: token);

            return "Rows of tab " + tab;
        }
    }
}
