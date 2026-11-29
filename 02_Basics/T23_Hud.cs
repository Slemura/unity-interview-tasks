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
        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _aliveText;
        [SerializeField] private Image _healthIcon;
        [SerializeField] private Transform _player;
        [SerializeField] private List<Enemy> _enemies;

        private readonly Dictionary<GridPosition, int> _threatByCell = new Dictionary<GridPosition, int>();

        private int _score;

        public void AddScore(int value)
        {
            _score += value;
        }

        public int GetThreat(GridPosition cell)
        {
            _threatByCell.TryGetValue(cell, out int threat);

            return threat;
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
                    var bossRenderer = enemy.GetComponent<Renderer>();
                    bossRenderer.material.color = Color.red;
                }
            }

            Vector3 screenPoint = Camera.main.WorldToScreenPoint(_player.position);
            _healthIcon.transform.position = screenPoint;
        }
    }
}
