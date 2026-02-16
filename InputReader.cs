namespace MForce.Unity
{
	using System.Collections.Generic;
	using UnityEngine;

	/*
	 * Detects user inputs
	 */
	public class InputReader : MonoBehaviour
	{
		private List<IKeyboardInputListener> KeyListeners;

		private void Awake()
		{
			KeyListeners = new List<IKeyboardInputListener>();
		}

		void Update()
		{
			foreach (char c in Input.inputString)
			{
				if (c == '\b') // has backspace/delete been pressed?
				{
					/*
					if (gt.text.Length != 0)
					{
						gt.text = gt.text.Substring(0, gt.text.Length - 1);
					}
					*/
				}
				else if ((c == '\n') || (c == '\r')) // enter/return
				{
					// print("User entered their name: " + gt.text);
				}
				else
				{
					SendKeyPressed(c);
				}
			}
		}

		private void SendKeyPressed(char c)
		{
			for (int i = 0; i < KeyListeners.Count; i++)
			{
				KeyListeners[i].KeyPressed(c);
			}
		}
		void Start()
		{
		}

		public void AddKeyboardInputListener(IKeyboardInputListener listener)
		{
			KeyListeners.Add(listener);
		}
	}
}