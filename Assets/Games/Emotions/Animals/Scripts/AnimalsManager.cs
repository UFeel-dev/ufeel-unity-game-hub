using GameHub.Common;
using UnityEngine;

namespace GameHub.Animals
{
    public class AnimalsManager : MonoBehaviour, IAnimalsStage
    {
        [SerializeField] private Transform spawnPoint;
        [Tooltip("One prefab per AnimalType, in the enum order.")]
        [SerializeField] private GameObject[] animalPrefabs;

        private AnimalsHud hud;
        private ChargeSound charge;
        private AnimalsGame? game;
        private GameObject? animal;

        private void Awake()
        {
            hud = new AnimalsHud(UiKit.Shared, transform, AnimalDefinition.All.Count);
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            GameAudio.Route(source, AudioChannel.Effects);
            charge = new ChargeSound(source);
        }

        private void Start()
        {
            if (animalPrefabs.Length == AnimalDefinition.All.Count)
                game = new AnimalsGame(this, new System.Random());
            else
                Debug.LogError($"{nameof(AnimalsManager)} needs one animal prefab per {nameof(AnimalType)}.", this);
        }

        private void Update()
        {
            game?.Tick(Time.deltaTime);
            hud.Tick(Time.deltaTime);
            charge.Tick(Time.deltaTime);
        }

        public void SetLevel(int level) => hud.SetLevel(level);

        public void SetTime(float seconds) => hud.SetTime(seconds);

        public void SetScore(int matched) => hud.SetScore(matched);

        public void ShowCard(string title, string subtitle, Rgba accent) => hud.ShowCard(title, subtitle, accent.ToColor());

        public void HideCard() => hud.HideCard();

        public void AddAnimal(AnimalType type) => animal = Instantiate(animalPrefabs[(int)type], spawnPoint.position, Quaternion.Euler(0f, 180f, 0f));

        public void RemoveAnimal() => Destroy(animal);

        public void ShowMeter(AnimalType type) => hud.ShowAnimal(type.ToString());

        public void SetMeter(float progress, bool rising)
        {
            hud.SetProgress(progress, rising);
            if (rising)
                charge.Set(progress);
            else
                charge.Stop();
        }

        public void HideMeter()
        {
            hud.HideAnimal();
            charge.Stop();
        }
    }
}
