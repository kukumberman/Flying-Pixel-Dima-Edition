using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

// https://stackoverflow.com/questions/48570573/how-to-get-class-name-that-is-calling-my-method

public class DebugManager : MonoBehaviour
{
    void Awake()
    {
        Log("d-m on awake");
    }

    public static bool IsTypeAllowed(string typeName)
    {
        return true;
    }

    public static void Log(string message)
    {
        int skipFrames = 0;

        MethodBase lastMethod = null;

        while (true)
        {
            MethodBase method = new StackFrame(skipFrames++).GetMethod();

            //StackTrace trace = new StackTrace();
            //StackFrame frame = trace.GetFrame(skipFrames);
            //MethodBase method = frame.GetMethod();

            if (method != null)
            {
                lastMethod = method;
            }
            else
            {
                break;
            }

            if (skipFrames >= 100)
            {
                Debug.Log("endless loop");
                break;
            }
        }

        string typeName = lastMethod.ReflectedType.Name;

        if (IsTypeAllowed(typeName))
        {
            Debug.Log($"{typeName}: {lastMethod.Name}: {message}");
        }

    }
}
