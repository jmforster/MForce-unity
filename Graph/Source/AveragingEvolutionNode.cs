namespace MForce.Unity.Graph.Source
{
	using System;

	using MForce.Sound.Source;

	[Serializable]
	public class AveragingEvolutionNode : EvolutionNode
	{
		public float Sample_Count = 2;
		public float Speed = 1;
		public float Decay_Factor = 0.996f;

		public bool Leading, Auto_Adjust;

		public override void InitNode()
		{
			base.InitNode();

			Evolution = new AveragingEvolution(Sample_Count, Speed, Decay_Factor, Leading, Auto_Adjust);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			((AveragingEvolution) Evolution).UpdateSettings(Sample_Count, Speed, Decay_Factor, Leading, Auto_Adjust);
		}
	}
}
