namespace MForce.Unity.Graph
{
	using System;
	using System.Reflection;
	using UnityEngine;
	using XNode;
	using Sirenix.OdinInspector;

	using MForce.Base;
	using MForce.Sound;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(280)]
	[NodeTint("#A0A0A0")]
	public class Mixer2Node : MNode
	{
		public int Channels;
		[Space]

		[ShowIf("@this.Channels > 0")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel1;

		[ShowIf("@this.Channels > 0")]
		[HorizontalGroup("Group1", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V1;

		[ShowIf("@this.Channels > 0")]
		[HorizontalGroup("Group1", LabelWidth = 24)]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P1;

		[ShowIf("@this.Channels > 1")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel2;

		[ShowIf("@this.Channels > 1")]
		[HorizontalGroup("Group2", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V2;

		[ShowIf("@this.Channels > 1")]
		[HorizontalGroup("Group2", LabelWidth = 24)]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P2;

		[ShowIf("@this.Channels > 2")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel3;

		[ShowIf("@Channels > 2")]
		[HorizontalGroup("Group3", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V3;

		[ShowIf("@this.Channels > 2")]
		[HorizontalGroup("Group3", LabelWidth = 24)]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P3;

		[ShowIf("@this.Channels > 3")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel4;

		[ShowIf("@this.Channels > 3")]
		[HorizontalGroup("Group4", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V4;

		[ShowIf("@this.Channels > 3")]
		[HorizontalGroup("Group4", LabelWidth = 24)]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P4;

		[ShowIf("@this.Channels > 4")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel5;

		[ShowIf("@this.Channels > 4")]
		[HorizontalGroup("Group5", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V5;

		[ShowIf("@this.Channels > 4")]
		[HorizontalGroup("Group5")]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P5;

		[ShowIf("@this.Channels > 5")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel6;

		[ShowIf("@this.Channels > 5")]
		[HorizontalGroup("Group6", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V6;

		[ShowIf("@this.Channels > 5")]
		[HorizontalGroup("Group6", LabelWidth = 24)]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P6;

		[ShowIf("@this.Channels > 6")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel7;

		[ShowIf("@this.Channels > 6")]
		[HorizontalGroup("Group7", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V7;

		[ShowIf("@this.Channels > 6")]
		[HorizontalGroup("Group7", LabelWidth = 24)]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P7;

		[ShowIf("@this.Channels > 7")]
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public InputNode Channel8;

		[ShowIf("@this.Channels > 7")]
		[HorizontalGroup("Group8", LabelWidth = 24)]
		[LabelText("Vol")]
		[Range(0f, 1f)]
		public float V8;

		[ShowIf("@this.Channels > 7")]
		[HorizontalGroup("Group8", LabelWidth = 24)]
		[LabelText("Pan")]
		[Range(0f, 1f)]
		public float P8;

		[Space]
		[HorizontalGroup("Gain", LabelWidth = 42)]
		[Range(0f, 5f)]
		public float GainL = 1;

		[PropertyOrder(91)]
		[Space]
		[HorizontalGroup("Gain", LabelWidth = 42)]
		[Range(0f, 5f)]
		public float GainR = 1;

		[Space]
		[PropertyOrder(100)]
		[Output] public MixerNode Output;

		private StereoMixer Mixer;

		// private List<SimpleValueSource> VolSrc, PanSrc;
		private SimpleValueSource GainLSrc, GainRSrc;

		public override object GetValue(NodePort port)
		{
			return Mixer;
		}

		public override void InitNode()
		{
			Debug.Log("Mixer2Node - InitNode");

			GainLSrc = new SimpleValueSource(GainL);
			GainRSrc = new SimpleValueSource(GainR);

			Mixer = new StereoMixer(GainLSrc, GainRSrc);

			// VolSrc = new List<SimpleValueSource>();
			// PanSrc = new List<SimpleValueSource>();

			UpdateMixerChannels();
			Mixer.SetName("Stereo Mixer");

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			Mixer.RemoveAllChannels();

			UpdateMixerChannels();

			GainLSrc.SetValue(GainL);
			GainRSrc.SetValue(GainR);
		}


		public StereoMixer GetMixer()
		{
			return Mixer;
		}

		public int GetChannelCount()
		{
			return Mixer.GetChannelCount();
		}

		private void UpdateMixerChannels()
		{
			TimeSync sync;
			SoundChannel channel;
			ISoundSource player;

			int index;

			foreach (NodePort port in Ports)
			{
				if (port.fieldName.Equals("Output")) continue;

				if (port.IsConnected)
				{
					((MNode) port.Connection.node).InitNode();

					index = int.Parse(port.fieldName.Substring(port.fieldName.Length - 1));

					object source = port.GetInputValue();

					sync = new TimeSync();

					channel = new SoundChannel((IInstrument) source, new SimpleValueSource(GetFloatValue("V" + index)), new SimpleValueSource(GetFloatValue("P" + index)));

					Debug.Log("M2Node, channel " + index + ", source = "+ source + ", channel = " + channel +
						", mixer gain = " + Mixer.GetLeftOutputChannel().GetGain() + "/" + Mixer.GetRightOutputChannel().GetGain() + ", cv = " + channel.GetVolume());

					Mixer.AddInputChannel(channel);
				}
			}
		}

		private float GetFloatValue(string fieldName)
		{
			Debug.Log("get float [" + fieldName + "]");
			FieldInfo field = GetType().GetField(fieldName);
			return (float) field.GetValue(this);
		}
	}
}