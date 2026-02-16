namespace MForce.Unity.Wrapper.Source
{
	using System.Collections.Generic;

	using MForce.Base;
	using MForce.Sound.Source;

	public class PhasedSourceWrapper : ValueSourceWrapper
	{
		public ValueSourceWrapper Ampl_Source;

		public float Amplitude = 1;

		public List<StageWrapper> Stages = new List<StageWrapper>();

		public float Overlap;

		private ISingleValueSource AmplSrc;

		public override void InitSource()
		{
			// Amplitude
			if (Ampl_Source != null)
			{
				Ampl_Source.InitSource();
				AmplSrc = Ampl_Source.GetSource();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude);
			}

			PhasedValueSource source = new PhasedValueSource(AmplSrc, Overlap);

			for (int i = 0; i < Stages.Count; i++)
			{
				Stages[i].InitStage();
				source.AddStage(Stages[i].GetStage());
			}

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			// Amplitude
			if (Ampl_Source == null)
			{
				((SimpleValueSource) AmplSrc).SetValue(Amplitude);
			}

			((PhasedValueSource) GetSource()).SetOverlap(Overlap);
		}
	}
}