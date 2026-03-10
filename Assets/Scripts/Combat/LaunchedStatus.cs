using UnityEngine;

// Optional helper: attach this to enemies to let abilities detect "launched" state.
public class LaunchedStatus : MonoBehaviour
{
    [SerializeField] private float launchedUntil;

    public bool IsLaunched => Time.time < launchedUntil;

    // Can be called from abilities via SendMessageUpwards("MarkLaunched", duration).
    public void MarkLaunched(float duration)
    {
        launchedUntil = Mathf.Max(launchedUntil, Time.time + duration);
    }
}
