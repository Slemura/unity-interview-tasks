using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace InterviewTasks.Basics.Profile
{
    public sealed class ProfileData
    {
        public string Name;
        public int Level;
    }

    public sealed class ProfileScreen : MonoBehaviour
    {
        [SerializeField] private Text _title;
        [SerializeField] private Image _avatarFrame;

        private CancellationTokenSource _cancellation;

        private async void OnEnable()
        {
            _cancellation = new CancellationTokenSource();
            _cancellation.CancelAfterSlim(TimeSpan.FromSeconds(3));

            ProfileData profile = await LoadProfileAsync(_cancellation.Token);

            _title.text = profile.Name;
            HighlightFrameAsync(profile).Forget();
        }

        private void OnDisable()
        {
            _cancellation.Cancel();
        }

        private async UniTask<ProfileData> LoadProfileAsync(CancellationToken token)
        {
            await UniTask.Delay(500, cancellationToken: token);

            return new ProfileData { Name = "Player", Level = 12 };
        }

        private async UniTaskVoid HighlightFrameAsync(ProfileData profile)
        {
            await UniTask.Delay(1000);

            _avatarFrame.color = profile.Level > 10 ? Color.yellow : Color.white;
        }
    }
}
