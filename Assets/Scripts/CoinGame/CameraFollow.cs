
using UnityEngine;

namespace CoinGame
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 4f, -6f);
        public float followSpeed = 8f;
        public float lookAtHeight = 1f;

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 desiredPos = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);
            transform.LookAt(target.position + Vector3.up * lookAtHeight);
        }
    }
}
