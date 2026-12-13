namespace NiqonNO.Core
{
    public abstract class NOManagerMB : NOMonoBehaviour, INOManager
    {
        [NOInject] 
        protected INOContext Context;
        
        public abstract void Initialize();
        public abstract void Dispose();
    }
}