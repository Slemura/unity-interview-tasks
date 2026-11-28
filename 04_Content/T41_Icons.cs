using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace InterviewTasks.Content.Icons
{
    public sealed class IconLoader
    {
        private readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        public async UniTask<Sprite> LoadAsync(string key)
        {
            bool isCached = _cache.TryGetValue(key, out Sprite cached);

            if (isCached == true)
            {
                return cached;
            }

            AsyncOperationHandle<Sprite> handle = Addressables.LoadAssetAsync<Sprite>(key);
            await handle.ToUniTask();

            _cache[key] = handle.Result;

            return handle.Result;
        }

        public void Release(string key)
        {
            Sprite sprite = _cache[key];
            _cache.Remove(key);
            Addressables.Release(sprite);
        }

        public void Clear()
        {
            _cache.Clear();
        }
    }

    public sealed class ShopItemView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private string _iconKey;

        private IconLoader _loader;

        public void Construct(IconLoader loader)
        {
            _loader = loader;
        }

        private async void Start()
        {
            _icon.sprite = await _loader.LoadAsync(_iconKey);
        }

        private void OnDestroy()
        {
            _loader.Release(_iconKey);
        }
    }
}
