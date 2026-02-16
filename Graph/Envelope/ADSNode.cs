namespace MForce.Unity.Graph.Envelope
{
	using System;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(320)]
	[NodeTint("#B0B080")]
	public class ADSNode : SourceNode
	{
		public float Attack_Pct = 0.2f, Decay_Pct = 0.1f, Sustain_Level = 0.6f;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			ADSEnvelope env = new ADSEnvelope();
			SetSource(env);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			ADSEnvelope env = (ADSEnvelope) GetSource();

			env.SetAttackParameters(Attack_Pct, 0, 99, 0, 1, RampType.Linear, 0);
			env.SetDecayParameters(Decay_Pct, 0, 99, 1, Sustain_Level, RampType.Linear, 0);
			env.SetSustainLevel(Sustain_Level);
		}
	}
}

