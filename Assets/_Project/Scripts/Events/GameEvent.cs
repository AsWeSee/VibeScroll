using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game Event")]
public class GameEvent : ScriptableObject
{
    private List<GameEventListener> _listeners = new List<GameEventListener>();

    public void Raise(Vector3 position)
    {
        for(int i = _listeners.Count -1; i >= 0; i--)
            _listeners[i].OnEventRaised(position);
    }

    public void RegisterListener(GameEventListener listener) { _listeners.Add(listener); }
    public void UnregisterListener(GameEventListener listener) { _listeners.Remove(listener); }
}