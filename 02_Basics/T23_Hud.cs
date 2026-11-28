using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace InterviewTasks.Basics.Hud
{
    public struct GridPosition
    {
        public int X;
        public int Y;

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public sealed class Enemy : MonoBehaviour
    {
        public bool IsAlive;
        public GridPosition Position;
    }

    public sealed class BattleHud : MonoBehaviour
    {
        private const float LowHealth = 20f;

        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _aliveText;
        [SerializeField] private Image _healthIcon;
        [SerializeField] private List<Enemy> _enemies;

        private readonly Dictionary<GridPosition, int> _threatByCell = new Dictionary<GridPosition, int>();

        private int _score;
        private float _health = 100f;

        public void AddScore(int value)
        {
            _score += value;
        }

        public void SetHealth(float value)
        {
            _health = value;
        }

        private void Update()
        {
            _scoreText.text = "Score: " + _score;

            List<Enemy> alive = _enemies.Where(enemy => enemy.IsAlive).ToList();
            _aliveText.text = alive.Count.ToString();

            _threatByCell.Clear();

            foreach (Enemy enemy in alive)
            {
                _threatByCell.TryGetValue(enemy.Position, out int threat);
                _threatByCell[enemy.Position] = threat + 1;

                if (enemy.gameObject.tag == "Boss")
                {
                    Renderer bossRenderer = enemy.GetComponent<Renderer>();
                    bossRenderer.material.color = Color.red;
                }
            }

            Vector3 screenPoint = Camera.main.WorldToScreenPoint(transform.position);
            _healthIcon.transform.position = screenPoint;

            if (_health < LowHealth)
            {
                StartCoroutine(BlinkRoutine());
            }
        }

        private IEnumerator BlinkRoutine()
        {
            _healthIcon.enabled = false;
            yield return new WaitForSeconds(0.2f);
            _healthIcon.enabled = true;
        }
    }
}
