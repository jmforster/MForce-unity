namespace MForce.Unity
{
	using UnityEngine;
	using MForce.Base;

	public abstract class MUnityComponent : MonoBehaviour
	{
		protected bool Debugging = false;
		protected bool Initialized;

		// TODO: What is this used for?
		protected MComponent Component;

		public void SetInitialized(bool initialized)
		{
			Initialized = initialized;
		}

		public bool IsInitialized()
		{
			return Initialized;
		}
	}
}