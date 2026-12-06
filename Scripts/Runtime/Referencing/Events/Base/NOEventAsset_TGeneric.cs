using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace NiqonNO.Core
{
    public abstract class NOEventAsset<T> : NOScriptableObject
    {
        private readonly HashSet<INOEventListener<T>> EventListeners = new();

        [SerializeField, PropertyOrder(float.MaxValue)] 
        private UnityEvent<T> OnBeforeRaise;
        
        [Button, PropertyOrder(float.MaxValue)]
        public void Raise(T item)
        {
            OnBeforeRaise?.Invoke(item);
            foreach (var listener in EventListeners)
            {
                listener.OnEventRaised(item);
            }
        }

        public void RegisterListener(INOEventListener<T> listener)
        {
            EventListeners.Add(listener);
        }
        public void UnregisterListener(INOEventListener<T> listener)
        {
            EventListeners.Remove(listener);
        }
    }
}