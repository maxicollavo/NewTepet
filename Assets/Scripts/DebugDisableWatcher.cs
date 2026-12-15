using System;
using UnityEngine;

public class DebugDisableWatcher : MonoBehaviour
{
    private void OnDisable()
    {
        Debug.LogWarning($"[Watcher] '{name}' se desactivó en frame {Time.frameCount}.\nStackTrace:\n{Environment.StackTrace}", this);
    }
}