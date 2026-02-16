namespace MForce.Unity.Graph.Source.Additive
{
	using System;

	using MForce.Sound.Source.Additive;

	[Serializable]
	public class SequencePartialsNode : PartialsNode
	{
		public int Max_Partials;

		public float Start_Index_1;
		public float Start_Index_2;

		public float Increment_1;
		public float Increment_2;

		public float Phase_Offset_1;
		public float Phase_Offset_2;

		public float Rolloff_1 = 1;
		public float Rolloff_2 = 1;

		public float Detune_1;
		public float Detune_2;

		[Output] public PartialsNode Output;

		public override void InitNode()
		{
			base.InitNode();

			SequencePartials partials = new SequencePartials();

			partials.UpdateSettings(MultSrc, AmplSrc, POSrc, ROSrc, DTSrc, Max_Partials, Start_Index_1, Start_Index_2, Increment_1, Increment_2, Phase_Offset_1, Phase_Offset_2, Rolloff_1, Rolloff_2, Detune_1, Detune_2);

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

			SequencePartials partials = (SequencePartials) GetPartials();

			partials.UpdateSettings(MultSrc, AmplSrc, POSrc, ROSrc, DTSrc, Max_Partials, Start_Index_1, Start_Index_2, Increment_1, Increment_2, Phase_Offset_1, Phase_Offset_2, Rolloff_1, Rolloff_2, Detune_1, Detune_2);

			if (ExpRule != null)
			{
				partials.SetExpandRule(ExpRule);
			}
		}
	}
}