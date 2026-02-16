namespace MForce.Unity
{
	using UnityEngine;

	using MForce.Utility;

	// Static link from non-Unity classes to Unity Debug.Log logging
	public class DebugLogger : MonoBehaviour, IDebugListener
	{
		void Awake()
		{
			MDebug.AddDebugListener(this);
		}

		public void Log(string msg)
		{
			Debug.Log(msg);
		}
	}
}