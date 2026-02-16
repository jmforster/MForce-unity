namespace MForce.Unity.Graph
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;
	using MForce.Sound;

	[Serializable]
	public class MixerNode : MNode
	{
		// TODO: New keyword was suggested by IDE due to hiding same member in Node... was this intentional?
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Inherited)] public new ChannelNode Inputs;

		[Range(0f, 1f)]
		[Input] public float GainL = 1;

		[Range(0f, 1f)]
		[Input] public float GainR = 1;

		[Output] public MixerNode Output;

		private StereoMixer Mixer;

		private SimpleValueSource GainLSrc, GainRSrc;

		public override object GetValue(NodePort port)
		{
			return Mixer;
		}

		public override void InitNode()
		{
			if (Debugging) Debug.Log("Mixer: InitNode");

			GainLSrc = new SimpleValueSource(GainL);
			GainRSrc = new SimpleValueSource(GainR);

			Mixer = new StereoMixer(GainLSrc, GainRSrc);

			NodePort inPort = GetPort("Inputs");

			if (inPort.IsConnected)
			{
				SoundChannel channel;

				for (int i = 0; i < inPort.ConnectionCount; i++)
				{
					((MNode) inPort.GetConnection(i).node).InitNode();

					channel = (SoundChannel) inPort.GetConnection(i).GetOutputValue();

					if (Debugging) Debug.Log("Mixer, channel " + i + " = " + channel);

					Mixer.AddInputChannel(channel);
				}
			}

			Mixer.SetName("Stereo Mixer");

			Initialized = true;
		}

		public override void UpdateNode()
		{
			if (Initialized)
			{
				GainLSrc.SetValue(GainL);
				GainRSrc.SetValue(GainR);

				Mixer.RemoveAllChannels();

				NodePort inPort = GetPort("Inputs");

				if (inPort.IsConnected)
				{
					SoundChannel channel;

					for (int i = 0; i < inPort.ConnectionCount; i++)
					{
						channel = (SoundChannel) inPort.GetConnection(i).GetOutputValue();
						Mixer.AddInputChannel(channel);
					}
				}
			}
		}

		public StereoMixer GetMixer()
		{
			return Mixer;
		}

		public int GetChannelCount()
		{
			return Mixer.GetChannelCount();
		}
	}
}