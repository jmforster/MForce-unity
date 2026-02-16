namespace MForce.Unity.Wrapper
{
	using System.Collections.Generic;
	using UnityEngine;

	using MForce.Base;
	using MForce.Music;
	using MForce.Sound;
	using MForce.Utility;

	public class MixerWrapper : SoundSourceWrapper
	{
		public List<ChannelWrapper> Channels = new List<ChannelWrapper>();

		[Range(0f, 1f)]
		public float GainL = 1, GainR = 1;

		private StereoMixer Mixer;

		private SimpleValueSource GainLSrc, GainRSrc;

		private TimeSync Sync = new TimeSync();

		// Called by Controller
		public override void InitSource()
		{
			if (Debugging) Debug.Log("Mixer: InitSource");

			GainLSrc = new SimpleValueSource(GainL);
			GainRSrc = new SimpleValueSource(GainR);

			Mixer = new StereoMixer(GainLSrc, GainRSrc);

			for (int i = 0; i < Channels.Count; i++)
			{
				Channels[i].Initialize();

				Mixer.AddInputChannel(Channels[i].GetChannel());
			}

			SetSource(Mixer);

			Initialized = true;
		}

		private void OnValidate()
		{
			if (Initialized)
			{
				GainLSrc.SetValue(GainL);
				GainRSrc.SetValue(GainR);
			}
		}

		public StereoMixer GetMixer()
		{
			return Mixer;
		}

		public int GetChannelCount()
		{
			return Channels.Count;
		}

		/* Was this experimental, or....?
		public override void StartPlaying()
		{
			Debug.Log("MW.StartPlaying...");

			if (Channels[0] is InstrumentGraphWrapper)
			{
				MNote[][] parts = new MNote[Channels.Count][];

				for (int i = 0; i < Channels.Count; i++)
				{
					Debug.Log("MW call GetNotes on channel " + i);
					parts[i] = ((InstrumentGraphWrapper) Channels[i]).GetNotes();
				}

				Sync.SetTime(AudioSettings.dspTime);
				Debug.Log("MW time is " + Sync.GetTime());

				Debug.Log("MW make the MR");
				MultiRenderer mr = new MultiRenderer(parts, Mixer, Sync);

				mr.Start();
			}
		}
		*/
	}
}