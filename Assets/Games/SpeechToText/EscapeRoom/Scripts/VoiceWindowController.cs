using UnityEngine;

namespace GameHub.EscapeRoom
{
    public class VoiceWindowController : MonoBehaviour
    {
        [SerializeField] private Transform leftShutter;
        [SerializeField] private Transform rightShutter;
        [SerializeField] private Transform leftCasement;
        [SerializeField] private Transform rightCasement;

        [SerializeField] private float openLeftX = -7.5f;
        [SerializeField] private float openRightX = 7f;
        [SerializeField] private float closedLeftX = -2.85f;
        [SerializeField] private float closedRightX = 2.15f;

        private readonly WindowMotion motion = new();

        public bool AreCasementsShut => motion.AreCasementsShut;

        private void Update()
        {
            motion.Tick(Time.deltaTime);
            leftCasement.localRotation = Quaternion.Euler(0f, -motion.CasementAngle(1f), 0f);
            rightCasement.localRotation = Quaternion.Euler(0f, motion.CasementAngle(-1f), 0f);
            MoveShutter(leftShutter, Mathf.Lerp(openLeftX, closedLeftX, motion.ShutterTravel));
            MoveShutter(rightShutter, Mathf.Lerp(openRightX, closedRightX, motion.ShutterTravel));
        }

        public void Close() => motion.Close();

        private static void MoveShutter(Transform shutter, float x)
        {
            Vector3 position = shutter.localPosition;
            position.x = x;
            shutter.localPosition = position;
        }
    }
}
