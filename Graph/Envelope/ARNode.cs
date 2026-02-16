namespace MForce.Unity.Graph.Envelope
{
	using System;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	using UnityEngine;

	[Serializable]
	[NodeWidth(180)]
	[NodeTint("#B0B080")]
	public class ARNode : SourceNode
	{
		public float Attack = 0.2f;
		public RampType A_Shape = RampType.Linear;
		public float A_Power = 1;

		public float Release = 1;
		public RampType R_Shape = RampType.Sine;
		public float R_Power = 0;

		public bool Fixed = true;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			AREnvelope env = new AREnvelope();

			SetSource(env);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			AREnvelope env = (AREnvelope) GetSource();

			env.SetAttackParameters(Attack, Fixed ? Attack : 0, Fixed ? Attack : 99, 0, 1, A_Shape, A_Power);
			env.SetReleaseParameters(Release, Fixed ? Release : 0, Fixed ? Release : 99, 1, 0, R_Shape, R_Power);
		}
	}
}

