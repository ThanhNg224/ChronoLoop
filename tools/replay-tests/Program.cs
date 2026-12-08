using System;
using System.Reflection;
using UnityEngine;

internal static class Program
{
    private static readonly MethodInfo Update = typeof(RecordPlaybackManager)
        .GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Hold(RecordPlaybackManager manager, KeyCode key, float time)
    {
        Time.time = time;
        Input.Held = key;
        Update.Invoke(manager, null);
    }

    private static void Main()
    {
        var manager = new RecordPlaybackManager
        {
            player = new PlayerController(),
            buttonManager = new ButtonManager()
        };

        manager.StartPlayback();
        Require(manager.StartedRoutines.Count == 0, "Empty recordings do not play");

        manager.StartRecording();
        Hold(manager, KeyCode.LeftArrow, 0f);
        manager.StartRecording();
        Require(manager.recordedActions.Count == 1 && manager.buttonManager.RecordPresses == 1,
            "Duplicate recording start must not clear actions");

        Hold(manager, KeyCode.RightArrow, 0.3f);
        Require(manager.recordedActions[0].time == 0f && manager.recordedActions[1].time == 0.3f,
            "Starting at Unity time zero must preserve the next timestamp delta");
        manager.StartPlayback();
        Require(manager.StartedRoutines.Count == 0, "Active recording must not start playback");
        manager.StopRecording();

        manager.StartRecording();
        Hold(manager, KeyCode.RightArrow, 0.35f);
        Require(manager.recordedActions.Count == 1 && manager.recordedActions[0].time == 0f,
            "A new recording must accept an identical first action during the previous cooldown");
        manager.StopRecording();

        manager.StartPlayback();
        manager.StartPlayback();
        Require(manager.StartedRoutines.Count == 1 && manager.buttonManager.PlaybackPresses == 1,
            "Duplicate playback start must not schedule a second coroutine");
        var routine = manager.StartedRoutines[0];
        Require(routine.MoveNext() && routine.Current is WaitForSeconds, "Playback preserves its delay");
        Require(!routine.MoveNext() && manager.player.LastMove == 1f && manager.buttonManager.StopPresses == 3,
            "Playback dispatches the action and returns controls to the stopped state");
        Console.WriteLine("Replay manager: 8 recording/playback checks passed.");
    }
}
