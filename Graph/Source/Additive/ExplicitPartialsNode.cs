namespace MForce.Unity.Graph.Source.Additive
{
	using System;

	using MForce.Base;
	using MForce.Sound.Source.Additive;

	[Serializable]
	[NodeWidth(360)]
	public class ExplicitPartialsNode : PartialsNode
	{
		public string Multipliers1;
		public string Multipliers2;

		public string Amplitudes1;
		public string Amplitudes2;

		public string Phase_Offsets_1;
		public string Phase_Offsets_2;

		public float Unit_PO_1;
		public float Unit_PO_2;

		public float Rolloff_1 = 1;
		public float Rolloff_2 = 1;

		public float Detune_1;
		public float Detune_2;

		[Output] public PartialsNode Output;

		private float[] Mult1, Mult2, Ampl1, Ampl2, PO1, PO2;

		protected ISingleValueSource ROSrc, DTSrc;

		public override void InitNode()
		{
			base.InitNode();

			ParseValues();

			if (Mult2 == null || Mult2.Length == 0)
			{
				Mult2 = Mult1;
				Ampl2 = Ampl1;
				PO2 = PO1;
			}

			ExplicitPartials partials = new ExplicitPartials();

			partials.UpdateSettings(MultSrc, AmplSrc, POSrc, ROSrc, DTSrc, Mult1, Mult2, Ampl1, Ampl2, Rolloff_1, Rolloff_2, Detune_1, Detune_2);

			if (PO1 != null || PO1.Length != 0)
			{
				partials.SetPhaseOffsets(PO1, PO2);
			}
			else
			{
				partials.SetPhaseOffsets(Unit_PO_1, Unit_PO_2);
			}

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

			ParseValues();

			if (Mult2 == null || Mult2.Length == 0)
			{
				Mult2 = Mult1;
				Ampl2 = Ampl1;
			}

			ExplicitPartials partials = (ExplicitPartials) GetPartials();

			partials.UpdateSettings(MultSrc, AmplSrc, POSrc, ROSrc, DTSrc, Mult1, Mult2, Ampl1, Ampl2, Rolloff_1, Rolloff_2, Detune_1, Detune_2);

			SetPartials(partials);
		}

		protected void ParseValues()
		{
			Mult1 = null;
			Mult2 = null;
			Ampl1 = null;
			Ampl2 = null;

			if (Multipliers1 != "")
			{
				Mult1 = Array.ConvertAll(Multipliers1.Split(','), float.Parse);
			}

			if (Multipliers2 != "")
			{
				Mult2 = Array.ConvertAll(Multipliers2.Split(','), float.Parse);
			}

			if (Amplitudes1 != "")
			{
				Ampl1 = Array.ConvertAll(Amplitudes1.Split(','), float.Parse);
			}

			if (Amplitudes2 != "")
			{
				Ampl2 = Array.ConvertAll(Amplitudes2.Split(','), float.Parse);
			}

			if (Phase_Offsets_1 != "")
			{
				Ampl2 = Array.ConvertAll(Phase_Offsets_1.Split(','), float.Parse);
			}

			if (Phase_Offsets_2 != "")
			{
				Ampl2 = Array.ConvertAll(Phase_Offsets_2.Split(','), float.Parse);
			}
		}

	}
}
