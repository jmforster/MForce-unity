namespace MForce.Unity.Graph.Envelope
{
	using System;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(180)]
	[NodeTint("#B0B080")]
	public class RampNode : SourceNode
	{
		[Output] public SourceNode Output;

		public override void InitNode()
		{
			MEnvelope src = new MEnvelope();
			SetSource(src);

			// Single stage envelope - ramp down
			src.AddStage("Ramp", 0, 0, 0, 1, 0, RampType.Linear, 0);

			SetInitialized(true);

			UpdateNode();
		}
	}
}

