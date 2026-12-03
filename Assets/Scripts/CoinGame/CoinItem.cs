
using UnityEngine;

namespace CoinGame
{
    public class CoinItem : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (GameManager.Instance != null) GameManager.Instance.CollectCoin();
                gameObject.SetActive(false);
            }
        }

        void Update()
        {
            transform.Rotate(Vector3.up, 90f * Time.deltaTime);
        }
    }
}
