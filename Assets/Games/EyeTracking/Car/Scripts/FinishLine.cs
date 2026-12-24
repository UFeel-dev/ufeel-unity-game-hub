using GameHub.Common;
using UnityEngine;

namespace GameHub.Car
{
    public class FinishLine : MonoBehaviour
    {
        private bool finished;

        private void OnTriggerEnter(Collider other)
        {
            if (finished || !other.CompareTag(Tags.Vehicle))
                return;

            finished = true;
            GameSounds.Play(SoundCue.Win);
            GameFlow.ReturnToHub();
        }
    }
}
