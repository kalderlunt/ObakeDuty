using System;
using UnityEngine;

namespace ObakeDuty.Network
{
    public class SuppressLogHandler: ILogHandler
    {
        readonly ILogHandler _inner;
        public SuppressLogHandler(ILogHandler inner) => _inner = inner;

        public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
        {
            string msg = string.Format(format, args);
            // Filtre ici ce que tu veux cacher :
            if (msg.Contains("QosJob:"))
                return; // on droppe
            _inner.LogFormat(logType, context, "{0}", msg);
        }

        public void LogException(Exception exception, UnityEngine.Object context)
        {
            _inner.LogException(exception, context); // on garde les exceptions
        }
    }
}