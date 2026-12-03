
using UnityEngine;

namespace CoinGame
{
    public class ObstacleHazard : MonoBehaviour
    {
        public float hitCooldown = 1.5f;
        private float lastHitTime = -10f;

        public void TryDamagePlayer()
        {
            if (Time.time - lastHitTime > hitCooldown)
            {
                lastHitTime = Time.time;
                if (GameManager.Instance != null) GameManager.Instance.PlayerHitObstacle();
            }
        }
    }
}
