namespace MForce.Unity.Graph.Source
{
	using System;

	using MForce.Sound.Source;

	[Serializable]
	public class PluckEvolutionNode : EvolutionNode
	{
		public float Muting = 0;

		public override void InitNode()
		{
			base.InitNode();

			Evolution = new PluckEvolution(Muting);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			((PluckEvolution) Evolution).SetMuting(Muting);
		}
	}
}
