using UnityEngine;

namespace InterviewTasks.Advanced.Highlight
{
    public sealed class CardHighlighter : MonoBehaviour
    {
        [SerializeField] private Renderer[] _cards;

        public void Highlight(int index, Color color)
        {
            _cards[index].material.SetColor("_Color", color);
        }

        public void SetAlpha(float alpha)
        {
            foreach (Renderer card in _cards)
            {
                Color color = card.material.color;
                color.a = alpha;
                card.material.color = color;
            }
        }

        public void ResetAll()
        {
            foreach (Renderer card in _cards)
            {
                card.material = card.sharedMaterial;
            }
        }
    }
}
