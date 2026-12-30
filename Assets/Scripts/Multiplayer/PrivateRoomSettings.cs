using UnityEngine;

namespace BadassRacing.Multiplayer
{
    /// <summary>
    /// Shared private-room capacity rules for the LAN lobby and host validation.
    /// This is configuration and validation only; it does not create network rooms.
    /// </summary>
    [CreateAssetMenu(fileName = "PrivateRoomSettings", menuName = "Badass Racing/Private Room Settings")]
    public sealed class PrivateRoomSettings : ScriptableObject
    {
        public const int MinimumPlayers = 2;
        public const int DefaultRoomCapacity = 24;
        public const int MaximumPlayers = 24;

        [SerializeField, Range(MinimumPlayers, MaximumPlayers)]
        private int roomCapacity = DefaultRoomCapacity;

        public int RoomCapacity => Mathf.Clamp(roomCapacity, MinimumPlayers, MaximumPlayers);

        /// <summary>Includes the host in currentPlayerCount.</summary>
        public bool CanAcceptPlayer(int currentPlayerCount)
        {
            return currentPlayerCount >= 1 && currentPlayerCount < RoomCapacity;
        }

        public bool IsFull(int currentPlayerCount)
        {
            return currentPlayerCount >= RoomCapacity;
        }

        public int AvailableSlots(int currentPlayerCount)
        {
            return Mathf.Max(0, RoomCapacity - Mathf.Max(0, currentPlayerCount));
        }

        /// <summary>Use from host lobby UI before the race starts.</summary>
        public bool TrySetRoomCapacity(int requestedCapacity)
        {
            if (requestedCapacity < MinimumPlayers || requestedCapacity > MaximumPlayers)
                return false;

            roomCapacity = requestedCapacity;
            return true;
        }

        private void OnValidate()
        {
            roomCapacity = Mathf.Clamp(roomCapacity, MinimumPlayers, MaximumPlayers);
        }
    }
}