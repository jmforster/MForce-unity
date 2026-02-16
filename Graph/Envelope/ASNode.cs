namespace MForce.Unity.Graph.Envelope
{
	using System;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(180)]
	[NodeTint("#B0B080")]
	public class ASNode : SourceNode
	{
		public float Attack = 0.2f, Sustain_Level = 1;

		public bool Fixed_Attack;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			ASEnvelope env = new ASEnvelope();
			SetSource(env);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			ASEnvelope env = (ASEnvelope) GetSource();

			env.SetAttackParameters(Attack, Fixed_Attack ? Attack : 0, Fixed_Attack ? Attack : 99, 0, Sustain_Level, RampType.Linear, 0);
			env.SetSustainLevel(Sustain_Level);
		}
	}
}

