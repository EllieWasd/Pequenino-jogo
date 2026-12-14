using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Eventos/Canal de Evento")]
public class EventChannel : ScriptableObject
{
    public event Action OnEventRaised;

    // Chama este método para avisar que algo aconteceu
    public void RaiseEvent()
    {
        OnEventRaised?.Invoke();
    }
}