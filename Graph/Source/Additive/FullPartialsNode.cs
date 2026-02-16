namespace MForce.Unity.Graph.Source.Additive
{
	using System;

	using MForce.Sound.Source.Additive;

	[Serializable]
	[NodeWidth(180)]
	public class FullPartialsNode : PartialsNode
	{
		public int Max_Partials = 5;

		public int Start_Index = 1;

		public float Even_Weight_1 = 1;
		public float Even_Weight_2 = 1;

		public float Odd_Weight_1 = 1;
		public float Odd_Weight_2 = 1;

		public float Phase_Offset_1;
		public float Phase_Offset_2;

		public float Rolloff_1 = 1;
		public float Rolloff_2 = 1;

		public float Detune_1;
		public float Detune_2;

		[Output] public PartialsNode Output;

		// --------------------------------------------------------

		public override void InitNode()
		{
			base.InitNode();

			FullPartials partials = new FullPartials();

			partials.UpdateSettings(MultSrc, AmplSrc, POSrc, ROSrc, DTSrc, Max_Partials, Start_Index,
									Even_Weight_1, Even_Weight_2, Odd_Weight_1, Odd_Weight_2,
									Phase_Offset_1, Phase_Offset_2, Rolloff_1, Rolloff_2, Detune_1, Detune_2);

			SetPartials(partials);

			if (ExpRule != null)
			{
				partials.SetExpandRule(ExpRule);
			}

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			FullPartials partials = (FullPartials) GetPartials();

			partials.UpdateSettings(MultSrc, AmplSrc, POSrc, ROSrc, DTSrc, Max_Partials, Start_Index,
									Even_Weight_1, Even_Weight_2, Odd_Weight_1, Odd_Weight_2,
									Phase_Offset_1, Phase_Offset_2, Rolloff_1, Rolloff_2, Detune_1, Detune_2);

			SetPartials(partials);
		}
	}
}