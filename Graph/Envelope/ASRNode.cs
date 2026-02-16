namespace MForce.Unity.Graph.Envelope
{
	using System;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(320)]
	[NodeTint("#B0B080")]
	public class ASRNode : SourceNode
	{
		public float Attack_Pct = 0.2f, Sustain_Level = 0.6f, Release_Pct = 0.1f;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			ASREnvelope env = new ASREnvelope();
			SetSource(env);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			ASREnvelope env = (ASREnvelope) GetSource();

			env.SetAttackParameters(Attack_Pct, 0, 99, 0, Sustain_Level, RampType.Linear, 0);
			env.SetReleaseParameters(Release_Pct, 0, 99, Sustain_Level, 0, RampType.Sine, 0);
			env.SetSustainLevel(Sustain_Level);
		}
	}
}

