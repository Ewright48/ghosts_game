using System;

public static class WorldEventBus
{
    public static event Action<string, string, string> OnWorldEvent;
  

    public static void RaiseEvent(string eventId, string sourceItemId, string sceneName)
    {
        OnWorldEvent?.Invoke(eventId, sourceItemId, sceneName);
        UnityEngine.Debug.Log($"[WorldEvent] {eventId} from {sourceItemId} in {sceneName}");
    }
}
