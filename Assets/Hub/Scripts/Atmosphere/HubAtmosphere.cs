using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public class HubAtmosphere : MonoBehaviour
    {
        [SerializeField] private HubSoundSet sounds;
        [SerializeField] private CarouselRotator carousel;

        private HubWelcome? welcome;
        private bool welcomeChecked;

        public HubAudio Audio { get; private set; }

        private void Awake()
        {
            Audio = new HubAudio(transform, sounds);
        }

        private void OnDestroy()
        {
            welcome?.Close();
        }

        private void Update()
        {
            bool hubActive = SceneLoader.IsHubActive;
            Audio.Tick(Time.deltaTime, hubActive, carousel.IsRotatingToTarget);

            if (!welcomeChecked && !UFeelOverlay.IsShowingStartup)
            {
                welcomeChecked = true;
                welcome = HubWelcome.ShowOnFirstVisit(new UnityUiLayers(UiKit.Shared, transform));
            }

            if (welcome != null && welcome.Tick(Time.unscaledDeltaTime))
                welcome = null;
        }
    }
}
