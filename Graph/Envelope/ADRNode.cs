namespace MForce.Unity.Graph.Envelope
{
	using System;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(320)]
	[NodeTint("#B0B080")]
	public class ADRNode : SourceNode
	{
		public float Attack_Pct = 0.2f, Decay_Pct = 0.1f, Decay_To_Level = 0.6f;

		public bool Fixed;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			ADREnvelope env = new ADREnvelope();
			SetSource(env);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			ADREnvelope env = (ADREnvelope) GetSource();

			env.SetAttackParameters(Attack_Pct, 0, 99, 0, 1, RampType.Linear, 0);
			env.SetDecayParameters(Decay_Pct, 0, 99, 1, Decay_To_Level, RampType.Linear, 0);
			env.SetReleaseParameters(1 - Attack_Pct - Decay_Pct, 0, 99, Decay_To_Level, 0, RampType.Sine, 0);
		}
	}
}

