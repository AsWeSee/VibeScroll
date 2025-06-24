using UnityEngine;
using UnityEngine.Events;

// Generic-класс для подписчиков
public class GameEventListener : MonoBehaviour
{
    public GameEvent Event;
    public UnityEvent<Vector3> Response;

    private void OnEnable() { Event.RegisterListener(this); }
    private void OnDisable() { Event.UnregisterListener(this); }

    public void OnEventRaised(Vector3 position) { Response.Invoke(position); }
}
