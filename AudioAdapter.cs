namespace MForce.Unity
{
	using System;
	using UnityEngine;
	using UnityEngine.Audio;

	using MForce.Base;
	using MForce.Unity.Wrapper;

	/*
	 * Routes the output of an AudioBuffer to a Unity AudioSource
	 */
	public class AudioAdapter : MUnityComponent
	{
		public int Buffer_Size;


		public SoundSourceWrapper Sound_Source;
		public AudioMixerGroup Output_Group;

		private ISoundSource Source;

		private AudioSource Audio_Source;
		private bool Playing;

		private int Count;
		private float[] Samples;

		// Called by SoundController
		public void Initialize()
		{
			Audio_Source = gameObject.AddComponent<AudioSource>();

			Audio_Source.outputAudioMixerGroup = Output_Group;
			Audio_Source.playOnAwake = true;
			Audio_Source.spatialBlend = 0;

			Audio_Source.Stop();

			if (Sound_Source != null)
			{
				Sound_Source.InitSource();
				Source = Sound_Source.GetSource();
			}

			if (Debugging) Debug.Log("AudioAdapter: Initialize - Source = " + Source);

			Initialized = true;
		}

		void Update()
		{
			if (Initialized)
			{
				// Turn AudioSource on or off based on state of Playing
				if (Audio_Source.isPlaying && (!Playing))
				{
					Audio_Source.Pause();
				}
				else if ((!Audio_Source.isPlaying) && Playing)
				{
					Audio_Source.Play();
				}
			}
		}

		void OnAudioFilterRead(float[] data, int channels)
		{
			//		Debug.Log("OAFR, ss = " + Source + ", playing = " + Playing);
			//		if (Source is StereoMixer)
			//		{
			//			Debug.Log("OAFR, mixer chan 1 source = " + ((StereoMixer) Source).GetInputChannel(0).GetSource());
			//		}

			//Debug.Log("OAFR: Playing = " + Playing + ", Source = " + Source + " available count = " + Source.GetAvailableCount());
			if (Source == null || !Playing)
			{
				//Debug.Log("OAFR: NULL?!?");
				return;
			}

			if (Source.GetAvailableCount() == 0)
			{
				//Debug.Log("OAFR: ZERO?!?");
				//			Debug.Log("OAFR, no samples available");
				Playing = false;
			}
			else
			{
				//Debug.Log("OAFR: OK!");
				Count = Math.Min(Source.GetAvailableCount(), 2048);
				/*
				for (int i = 0; i < count; i += 2)
				{
					data[i] = Source.GetNextSample();
					data[i + 1] = data[i];
				}
				*/
				Samples = Source.GetNextSamples(Count);
				// if (Samples.Length > 10) Debug.Log("Sample[10] = " + Samples[10]);
				Array.Copy(Samples, 0, data, 0, Count);
				//			Debug.Log("OAFR, sample samples: " + Samples[5] + "/" + Samples[8]);
			}
		}

		public void SetSource(ISoundSource source)
		{
			Source = source;
		}

		public ISoundSource GetSource()
		{
			return Source;
		}

		public void Play()
		{
			Playing = true;
		}

		public void Stop()
		{
			Playing = false;
		}
	}
}