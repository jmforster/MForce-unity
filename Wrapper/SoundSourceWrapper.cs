namespace MForce.Unity.Wrapper
{
	using UnityEngine;

	using MForce.Base;

	/*
	 * Unity wrapper for ISoundSource
	 */
	public abstract class SoundSourceWrapper : MUnityComponent
	{
		protected ISoundSource Source;

		protected void SetSource(ISoundSource source)
		{
			Source = source;
			Component = (MComponent) source;
		}

		public ISoundSource GetSource()
		{
			return Source;
		}

		void OnValidate()
		{
			if (Initialized)
			{
				UpdateSource();
			}
		}

		public virtual void InitSource()
		{
		}

		public virtual void UpdateSource()
		{
		}

		/*
		// TODO: This seems ambient-effect-specific, figure out why it's here
		public virtual void StartPlaying()
		{
		}
		*/
	}
}