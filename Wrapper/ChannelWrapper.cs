namespace MForce.Unity.Wrapper
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound;
	using MForce.Utility;

	public class ChannelWrapper : MUnityComponent
	{
		[Header("Sources")]
		public SoundSourceWrapper Sound_Source;
		public ValueSourceWrapper Volume_Source;
		public ValueSourceWrapper Pan_Source;

		[Header("Settings")]
		[Range(0f, 1f)]
		public float Volume = 1;
		[Range(0f, 1f)]
		public float Pan = 0.5f;

		private ISoundSource SoundSrc;
		private ISingleValueSource VolSrc, PanSrc;

		private SoundChannel Channel;

		// Called by MixerWrapper
		public void Initialize()
		{
			if (Debugging) Debug.Log("ChannelWrapper: Init");

			Sound_Source.InitSource();
			SoundSrc = Sound_Source.GetSource();

			// Volume
			if (Volume_Source != null)
			{
				Volume_Source.InitSource();
				VolSrc = Volume_Source.GetSource();
			}
			else
			{
				VolSrc = new SimpleValueSource(Volume);
			}

			// Pan
			if (Pan_Source != null)
			{
				Pan_Source.InitSource();
				PanSrc = Pan_Source.GetSource();
			}
			else
			{
				PanSrc = new SimpleValueSource(Pan);
			}

			Channel = new SoundChannel(SoundSrc, VolSrc, PanSrc);

			Initialized = true;
		}

		protected void UpdateSource()
		{
			if (VolSrc is SimpleValueSource) ((SimpleValueSource) VolSrc).SetValue(Volume);

			if (PanSrc is SimpleValueSource) ((SimpleValueSource) PanSrc).SetValue(Pan);
		}

		void OnValidate()
		{
			if (Initialized)
			{
				UpdateSource();
			}
		}

		public SoundChannel GetChannel()
		{
			return Channel;
		}
	}
}