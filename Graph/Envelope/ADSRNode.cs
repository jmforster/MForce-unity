namespace MForce.Unity.Graph.Envelope
{
	using System;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(180)]
	[NodeTint("#B0B080")]
	public class ADSRNode : SourceNode
	{
		public float Attack_Pct = 0.2f, Decay_Pct = 0.1f, Sustain_Level = 0.6f, Release_Pct = 0.1f;

		public bool Fixed;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			ADSREnvelope env = new ADSREnvelope();

			SetSource(env);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			ADSREnvelope env = (ADSREnvelope) GetSource();

			env.SetAttackParameters(Attack_Pct, 0, 99, 0, 1, RampType.Linear, 0);
			env.SetDecayParameters(Decay_Pct, 0, 99, 1, Sustain_Level, RampType.Linear, 0);
			env.SetReleaseParameters(Release_Pct, 0, 99, Sustain_Level, 0, RampType.Sine, 0);
			env.SetSustainLevel(Sustain_Level);
		}
	}
}

