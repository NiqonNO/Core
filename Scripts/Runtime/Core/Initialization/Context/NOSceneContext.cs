using System.Collections.Generic;
using Sirenix.Utilities;
using UnityEngine;

namespace NiqonNO.Core
{
    public class NOSceneContext : NOMonoBehaviour, INOContext<NOManagerSO>, INOContext<NOManagerMB>
    {
        [field: SerializeField]
        public bool MainScene { get; private set; }
        
        [field: SerializeField] 
        public NOManagerMB[] MonoBehaviourManagers { get; private set; }
        IEnumerable<NOManagerMB> INOContext<NOManagerMB>.Managers => MonoBehaviourManagers;
        
        [field: SerializeField] 
        public NOManagerSO[] ScriptableObjectManagers { get; private set; }
        IEnumerable<NOManagerSO>  INOContext<NOManagerSO>.Managers => ScriptableObjectManagers;

        public NOContainer Container { get; private set; }
        public NOFactory Factory { get; private set;  }

        public void InitializeContext()
        {
            Container = new NOContainer(gameObject.scene.name);
            Factory = new NOFactory(Container);

            if (!ScriptableObjectManagers.IsNullOrEmpty())
                (this as INOContext<NOManagerSO>).RegisterServices();
            if (!MonoBehaviourManagers.IsNullOrEmpty())
                (this as INOContext<NOManagerMB>).RegisterServices();

            Container.ActivateScope(this);
        }

        public void DisposeContext()
        {
            if (!ScriptableObjectManagers.IsNullOrEmpty())
                (this as INOContext<NOManagerSO>).UnregisterServices();
            if (!MonoBehaviourManagers.IsNullOrEmpty())
                (this as INOContext<NOManagerMB>).UnregisterServices();
            
            Container.DeactivateScope();
            
            Container = null;
            Factory = null;
        }
    }
}