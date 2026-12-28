using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    [RequireComponent(typeof(DoorController))]
    public class DoorTrigger : MonoBehaviour
    {
        public const string InProgressLabel = "In progress";

        private static readonly Color GizmoColor = new(0f, 1f, 0f, 0.25f);

        [SerializeField] private string targetSceneName;
        [Tooltip("Shows 'In progress' on the door and keeps it closed. Also applied when the target scene is not in the build.")]
        [SerializeField] private bool inProgress;
        [SerializeField] private GameObject wallToDisable;

        private DoorController doorController;
        private bool playerInRange;

        public static DoorTrigger? InRange { get; private set; }

        public string TargetSceneName => targetSceneName;

        public bool InProgress => inProgress;

        public bool IsInProgress =>
            inProgress ||
            (!string.IsNullOrEmpty(targetSceneName) && !Application.CanStreamedLevelBeLoaded(targetSceneName));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticsWithoutDomainReload()
        {
            InRange = null;
        }

        private void Awake()
        {
            doorController = GetComponent<DoorController>();
        }

        private void OnDisable()
        {
            playerInRange = false;
            if (InRange == this)
                InRange = null;
        }

        private void Start()
        {
            if (IsInProgress)
                doorController.ShowStatusLabel(InProgressLabel);
        }

        private void Update()
        {
            if (KeyBinds.Down(KeyAction.Interact))
                TryOpen();
        }

        public void TryOpen()
        {
            if (playerInRange && UiFocus.IsFree)
                Open();
        }

        public void Open()
        {
            SceneLoader? loader = SceneLoader.Instance;
            if (loader == null || loader.IsLoading || loader.HasPendingRoom || IsInProgress)
                return;

            if (string.IsNullOrEmpty(targetSceneName))
            {
                Debug.LogWarning($"{name} has no target scene.", this);
                return;
            }

            loader.LoadAdditiveSceneAtPosition(targetSceneName, HubLayout.RoomEntry, OpenRoom, CloseRoom);
        }

        private void OpenRoom()
        {
            if (wallToDisable != null)
                wallToDisable.SetActive(false);

            doorController.ToggleDoor();
        }

        private void CloseRoom()
        {
            doorController.ToggleDoor();
            if (wallToDisable != null)
                wallToDisable.SetActive(true);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(Tags.Player))
                return;

            playerInRange = true;
            InRange = this;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag(Tags.Player))
                return;

            playerInRange = false;
            if (InRange == this)
                InRange = null;
        }

        private void OnDrawGizmos()
        {
            if (!TryGetComponent(out BoxCollider box) || !box.isTrigger)
                return;

            Gizmos.color = GizmoColor;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
}
