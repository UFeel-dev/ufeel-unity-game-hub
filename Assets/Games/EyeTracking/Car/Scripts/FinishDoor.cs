using GameHub.Common;
using UnityEngine;

namespace GameHub.Car
{
    public class FinishDoor : MonoBehaviour
    {
        private const float OpenAngle = -110f;
        private const float OpenDistance = 45f;
        private const float Speed = 1.6f;

        [SerializeField] private Transform leaf;
        [SerializeField] private MeshRenderer screen;
        [SerializeField] private Transform vehicle;
        [SerializeField] private Light glow;
        [SerializeField] private AudioSource sound;

        private float glowIntensity;
        private float angle;
        private bool isOpen;

        private void Start()
        {
            glowIntensity = glow.intensity;
            glow.intensity = 0f;
        }

        private void Update()
        {
            if (!isOpen)
            {
                if (Vector3.Distance(transform.position, vehicle.position) > OpenDistance)
                    return;

                isOpen = true;
                HubView.Screen = screen;
                sound.Play();
            }

            angle = Mathf.Lerp(angle, OpenAngle, Time.deltaTime * Speed);
            leaf.localRotation = Quaternion.Euler(0f, angle, 0f);
            glow.intensity = glowIntensity * angle / OpenAngle;
        }

        private void OnDestroy()
        {
            if (HubView.Screen == screen)
                HubView.Screen = null;
        }
    }
}
