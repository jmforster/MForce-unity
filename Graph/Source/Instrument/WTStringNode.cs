namespace MForce.Unity.Graph.Source.Instrument
{
	using System;

	using MForce.Sound.Instrument;

	[Serializable]
	[NodeWidth(240), NodeTint("#D0A040")]
	public class WTStringNode : InstrumentNode
	{
		public float Attack, Decay, Sustain, Brightness, Muting, Resonance, Feedback;

		public bool Override;
		// TODO: Rename this descriptively?
		public float RNWeight, TriWeight, PulseWeight;


		public override void InitNode()
		{
			base.InitNode();

			WTString inst = new WTString();

			SetInstrument(inst);

			UpdateNode();

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			WTString inst = (WTString) GetInstrument();

			inst.UpdateSettings(Attack, Decay, Sustain, Brightness, Muting, Resonance, Feedback);

			if (Override)
			{
				inst.OverrideWeights(RNWeight, TriWeight, PulseWeight);
			}
			else
			{
				inst.DisableOverride();
			}
		}
	}
}