using UnityEngine;

namespace GameHub.Hub
{
    public class DoorIdentifier : MonoBehaviour
    {
        [SerializeField] private int doorId;
        [SerializeField] private string doorName;

        public int DoorId => doorId;

        public int Number => doorId + 1;

        public string DoorName => doorName;
    }
}
