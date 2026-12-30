using System;
using UnityEngine;

namespace BadassRacing.Race
{
    public sealed class RaceManager : MonoBehaviour
    {
        public enum RaceState { Waiting, Countdown, Racing, Finished }

        [Serializable]
        public sealed class RaceEvent : UnityEngine.Events.UnityEvent { }

        [Header("Race Setup")]
        [SerializeField, Min(1)] private int totalLaps = 3;
        [SerializeField, Min(1)] private int checkpointCount = 4;
        [SerializeField, Min(0f)] private float countdownSeconds = 3f;

        [Header("Events")]
        [SerializeField] private RaceEvent onRaceStarted = new RaceEvent();
        [SerializeField] private RaceEvent onLapCompleted = new RaceEvent();
        [SerializeField] private RaceEvent onRaceFinished = new RaceEvent();

        private float countdownRemaining;
        private int nextCheckpointIndex;
        private int completedLaps;
        private float raceStartTime;

        public RaceState State { get; private set; } = RaceState.Waiting;
        public int CompletedLaps => completedLaps;
        public int CurrentLap => Mathf.Min(completedLaps + 1, totalLaps);
        public int NextCheckpointIndex => nextCheckpointIndex;
        public float ElapsedRaceTime => State == RaceState.Racing ? Time.time - raceStartTime : 0f;
        public event Action<RaceState> StateChanged;

        public void BeginRace()
        {
            if (State != RaceState.Waiting)
                return;

            completedLaps = 0;
            nextCheckpointIndex = 0;
            countdownRemaining = countdownSeconds;
            SetState(RaceState.Countdown);

            if (countdownRemaining <= 0f)
                StartRacing();
        }

        private void Update()
        {
            if (State != RaceState.Countdown)
                return;

            countdownRemaining -= Time.deltaTime;
            if (countdownRemaining <= 0f)
                StartRacing();
        }

        private void StartRacing()
        {
            raceStartTime = Time.time;
            SetState(RaceState.Racing);
            onRaceStarted.Invoke();
        }

        /// <summary>
        /// Call when this racer crosses a checkpoint. Checkpoints must be passed
        /// in order. The final checkpoint completes the lap.
        /// </summary>
        public bool RegisterCheckpoint(int checkpointIndex)
        {
            if (State != RaceState.Racing || checkpointIndex != nextCheckpointIndex)
                return false;

            nextCheckpointIndex++;

            if (nextCheckpointIndex >= checkpointCount)
            {
                nextCheckpointIndex = 0;
                completedLaps++;
                onLapCompleted.Invoke();

                if (completedLaps >= totalLaps)
                {
                    SetState(RaceState.Finished);
                    onRaceFinished.Invoke();
                }
            }

            return true;
        }

        public void ResetRace()
        {
            completedLaps = 0;
            nextCheckpointIndex = 0;
            countdownRemaining = 0f;
            raceStartTime = 0f;
            SetState(RaceState.Waiting);
        }

        private void SetState(RaceState next)
        {
            State = next;
            StateChanged?.Invoke(State);
        }

        private void OnValidate()
        {
            totalLaps = Mathf.Max(1, totalLaps);
            checkpointCount = Mathf.Max(1, checkpointCount);
            countdownSeconds = Mathf.Max(0f, countdownSeconds);
        }
    }
}
