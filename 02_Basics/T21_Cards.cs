using UnityEngine;

namespace InterviewTasks.Basics.Cards
{
    public sealed class CardView : MonoBehaviour
    {
        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }

    public sealed class CardPresenter
    {
        private CardView _view;
        private CardView _cachedView;

        public bool IsAlive => _view is not null;

        public void Replace(CardView prefab, Transform parent)
        {
            if (_view != null)
            {
                Object.Destroy(_view.gameObject);
            }

            if (_view == null)
            {
                _view = Object.Instantiate(prefab, parent);
            }
        }

        public void Hide()
        {
            _view?.Hide();
        }

        public CardView FindView(GameObject root)
        {
            _cachedView ??= root.GetComponentInChildren<CardView>();

            return _cachedView;
        }
    }
}
