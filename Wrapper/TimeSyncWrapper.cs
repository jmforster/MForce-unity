namespace MForce.Unity.Wrapper
{
	using UnityEngine;

	using MForce.Utility;

	public class TimeSyncWrapper : MonoBehaviour
	{
		private TimeSync Sync;

		void Awake()
		{
			Sync = new TimeSync();
		}

		void Update()
		{
			Sync.SetTime(AudioSettings.dspTime);
		}

		public TimeSync GetTimeSync()
		{
			return Sync;
		}
	}
}
