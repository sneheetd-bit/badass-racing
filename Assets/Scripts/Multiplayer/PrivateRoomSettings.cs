using UnityEngine;

namespace BadassRacing.Multiplayer
{
    /// <summary>
    /// Shared room rules for LAN lobby UI and host validation.
    /// 24 is the hard design cap; hosts may choose a smaller room size.
    /// This class does not itself discover peers or synchronize network traffic.
    /// </summary>
    [CreateAssetMenu(fileName = "PrivateRoomSettings", menuName = "Badass Racing/Private Room Settings")]
    public sealed class PrivateRoomSettings : ScriptableObject
    {
        public const int MinimumPlayers = 2;
        public const int MaximumPlayers = 24;

        [SerializeField, Range(MinimumPlayers, MaximumPlayers)]
        private int roomCapacity = MaximumPlayers;

        public int RoomCapacity => Mathf.Clamp(roomCapacity, MinimumPlayers, MaximumPlayers);

        public bool CanAcceptPlayer(int currentPlayerCount)
        {
            return currentPlayerCount >= 1 && currentPlayerCount < RoomCapacity;
        }

        public int AvailableSlots(int currentPlayerCount)
        {
            return Mathf.Max(0, RoomCapacity - Mathf.Max(0, currentPlayerCount));
        }

        private void OnValidate()
        {
            roomCapacity = Mathf.Clamp(roomCapacity, MinimumPlayers, MaximumPlayers);
        }
    }
}