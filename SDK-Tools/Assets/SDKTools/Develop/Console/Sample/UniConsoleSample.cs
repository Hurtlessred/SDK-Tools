using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using SDKTools.Develop;

public class UniConsoleSample : MonoBehaviour
{
    private int m_ClickCount = 0;
    private int m_UpdateCount = 0;

    private ResultInput<Unit> m_Input;
    private ResultOutput<string> m_Output;

    async void Start()
    {
        var result = await UniConsole.OnInitialized;

        if (result.IsValid)
        {
            // Default item of Unit type input is a Button.
            m_Input = UniConsole.Instance.GetInput("Sample Input", Unit.Default);

            // Default item of String type output is a Label.
            m_Output = UniConsole.Instance.GetOutput("Sample Output", "Initial message");

            m_Input.Subscribe(_ => m_Output.Send($"Count : {m_ClickCount++}"));
        }
    }

	// private UniConsoleCustoms.InputField custom;

	private void Update()
    {
        if (UniConsole.IsValid)
        {
			// Default item is bufferd and reused.
			UniConsole.Instance.GetOutput("Sample Update Output", "Initial message").Send($"Count : {m_UpdateCount++}");

			// Custom item is generated each time when GetOutput method is called.
			// Don't use in update like this.
			// UniConsole.Instance.GetOutput("Sample Custom Output", "Initial message", custom);

		}
    }
}
