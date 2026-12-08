// .NET-only test doubles; the Unity project never imports this directory.
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine
{
    public class MonoBehaviour
    {
        public readonly List<IEnumerator> StartedRoutines = new List<IEnumerator>();
        protected void StartCoroutine(IEnumerator routine) => StartedRoutines.Add(routine);
    }

    public static class Time
    {
        public static float time;
    }

    public enum KeyCode
    {
        LeftArrow, RightArrow, UpArrow
    }

    public static class Input
    {
        public static KeyCode? Held;
        public static bool GetKey(KeyCode code) => Held == code;
        public static bool GetKeyUp(KeyCode code) => false;
        public static bool GetKeyDown(KeyCode code) => false;
    }

    public sealed class WaitForSeconds
    {
        public WaitForSeconds(float seconds) {}
    }
}

public sealed class PlayerController
{
    public float LastMove;
    public void SetControl(bool enabled) {}
    public void Move(float direction) => LastMove = direction;
    public void ResetHorizontalVelocity() => LastMove = 0;
    public void JumpAndMove(float direction) => LastMove = direction;
}

public sealed class ButtonManager
{
    public int RecordPresses;
    public int StopPresses;
    public int PlaybackPresses;
    public void OnRecordingPress() => RecordPresses++;
    public void OnStopPress() => StopPresses++;
    public void OnPlaybackPress() => PlaybackPresses++;
}
