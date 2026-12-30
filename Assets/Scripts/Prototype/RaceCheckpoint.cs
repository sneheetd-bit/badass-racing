using UnityEngine;
using BadassRacing.Race;
using BadassRacing.Vehicle;

namespace BadassRacing.Prototype
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RaceCheckpoint : MonoBehaviour
    {
        [SerializeField, Min(0)] private int checkpointIndex;
        private RaceManager raceManager;

        public void Configure(RaceManager manager, int index)
        {
            raceManager = manager;
            checkpointIndex = index;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (raceManager == null || other.GetComponentInParent<ArcadeCarController>() == null)
                return;
            raceManager.RegisterCheckpoint(checkpointIndex);
        }
    }
}