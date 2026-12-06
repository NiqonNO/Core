using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace NiqonNO.Core
{
    public class NOEventAsset : NOScriptableObject
    {
        private readonly HashSet<INOEventListener> EventListeners = new();

        [SerializeField, PropertyOrder(float.MaxValue)] 
        private UnityEvent OnBeforeRaise;
        
        [Button, PropertyOrder(float.MaxValue)]
        public void Raise()
        {
            OnBeforeRaise?.Invoke();
            foreach (var listener in EventListeners)
            {
                listener.OnEventRaised();
            }
        }

        public void RegisterListener(INOEventListener listener)
        {
            EventListeners.Add(listener);
        }
        public void UnregisterListener(INOEventListener listener)
        {
            EventListeners.Remove(listener);
        }
    }
}
