using UnityEngine;

namespace GameHub.EscapeRoom
{
    public class VoiceWindowController : MonoBehaviour
    {
        private const float ClosedTolerance = 0.01f;

        [SerializeField] private Transform leftShutter;
        [SerializeField] private Transform rightShutter;
        [SerializeField] private Transform leftShutterText;
        [SerializeField] private Transform rightShutterText;

        [SerializeField] private float openLeftX = -7.5f;
        [SerializeField] private float openRightX = 7f;
        [SerializeField] private float closedLeftX = -2.85f;
        [SerializeField] private float closedRightX = 2.15f;
        [SerializeField] private float speed = 2f;

        private bool isOpen = true;

        public bool IsClosed =>
            !isOpen &&
            Mathf.Abs(leftShutter.localPosition.x - closedLeftX) < ClosedTolerance &&
            Mathf.Abs(rightShutter.localPosition.x - closedRightX) < ClosedTolerance;

        private void Update()
        {
            MoveShutter(leftShutter, leftShutterText, isOpen ? openLeftX : closedLeftX);
            MoveShutter(rightShutter, rightShutterText, isOpen ? openRightX : closedRightX);
        }

        public void Close()
        {
            isOpen = false;
        }

        private void MoveShutter(Transform shutter, Transform text, float targetX)
        {
            Vector3 position = shutter.localPosition;
            float x = Mathf.Lerp(position.x, targetX, Time.deltaTime * speed);
            if (text != null)
                text.position += transform.TransformVector(x - position.x, 0f, 0f);

            position.x = x;
            shutter.localPosition = position;
        }
    }
}
