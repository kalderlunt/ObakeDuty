using UnityEngine;

namespace ObakeDuty.Network
{
    public class QosLogFilterInstaller
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            Debug.unityLogger.logHandler = new SuppressLogHandler(Debug.unityLogger.logHandler);
        }
    }
}