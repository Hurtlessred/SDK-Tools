using SDKTools;
using SDKTools.Develop;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class UniConsoleSample : MonoBehaviour, UniConsole.IObserver
{
    #region UniConsole.IObserver

    void StaticHolder<IUniConsole>.IObserver.InstanceRegistered(IUniConsole console)
    {
        // Default item of Unit type input is a Button.
        m_Input = console.GetInput("Sample Input", Unit.Default);

        // Default item of String type output is a Label.
        m_Output = console.GetOutput("Sample Output", "Initial message");

        m_Input.Read(_ => m_Output.Write($"Count : {m_ClickCount++}"));
    }

    void StaticHolder<IUniConsole>.IObserver.InstanceUnregistered(IUniConsole console)
    {

    }

    #endregion

    private int m_ClickCount = 0;
    private int m_UpdateCount = 0;

    private ConsoleInput<Unit> m_Input;
    private ConsoleOutput<string> m_Output;

    private void OnEnable()
    {
        UniConsole.Observe(this);
    }

    private void OnDisable()
    {
        UniConsole.Unobserve(this);
    }

    // private UniConsoleCustoms.InputField custom;

    private void Update()
    {
        if (UniConsole.TryGetInstance(out IUniConsole console))
        {
            // Default item is bufferd and reused.
            console.GetOutput("Sample Update Output", "Initial message").Write($"Count : {m_UpdateCount++}");

            // Custom item is generated each time when GetOutput method is called.
            // Don't use in update like this.
            // console.GetOutput("Sample Custom Output", "Initial message", custom);
        }
    }
}
