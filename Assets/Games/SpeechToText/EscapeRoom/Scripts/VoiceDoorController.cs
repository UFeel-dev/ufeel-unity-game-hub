using UnityEngine;

namespace GameHub.EscapeRoom
{
    public class VoiceDoorController : MonoBehaviour
    {
        [SerializeField] private Transform leaf;
        [SerializeField] private float openAngle = 100f;
        [SerializeField] private float speed = 3f;

        private Transform hinge;
        private bool isOpen = true;
        private float angle;

        private void Awake()
        {
            hinge = new GameObject("Hinge").transform;
            hinge.SetParent(transform, false);
            hinge.position = leaf.position;
            leaf.SetParent(hinge, true);
            angle = openAngle;
            hinge.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        private void Update()
        {
            angle = Mathf.Lerp(angle, isOpen ? openAngle : 0f, Mathf.Min(1f, Time.deltaTime * speed));
            hinge.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        public float DistanceInside(Vector3 point) => Vector3.Dot(point - hinge.position, transform.forward);

        public void Open() => isOpen = true;

        public void Close() => isOpen = false;
    }
}
