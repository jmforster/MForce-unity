namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class TriangleSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Ampl_Source, Freq_Source, Phase_Source;
		public ValueSourceWrapper Bias_Source;

		[Header("Settings")]
		public float Amplitude, Frequency, Phase, Bias;

		public bool Normalized;

		private ISingleValueSource FreqSrc, PhaseSrc, AmplSrc, BiasSrc;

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

			// Frequency
			if (Freq_Source != null)
			{
				Freq_Source.InitSource();
				FreqSrc = Freq_Source.GetSource();
			}
			else
			{
				FreqSrc = new SimpleValueSource(Frequency);
			}

			// Phase
			if (Phase_Source != null)
			{
				Phase_Source.InitSource();
				PhaseSrc = Phase_Source.GetSource();
			}
			else
			{
				PhaseSrc = new SimpleValueSource(Phase);
			}

			// Bias
			if (Bias_Source != null)
			{
				Bias_Source.InitSource();
				BiasSrc = Bias_Source.GetSource();
			}
			else
			{
				BiasSrc = new SimpleValueSource(Bias);
			}

			TriangleSource source = new TriangleSource(AmplSrc, FreqSrc, PhaseSrc, BiasSrc);

			source.SetName(name);
			source.SetNormalized(Normalized);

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

			// Frequency
			if (Freq_Source == null)
			{
				((SimpleValueSource) FreqSrc).SetValue(Frequency);
			}

			// Phase
			if (Phase_Source == null)
			{
				((SimpleValueSource) PhaseSrc).SetValue(Phase);
			}

			// Bias
			if (Bias_Source == null)
			{
				((SimpleValueSource) BiasSrc).SetValue(Bias);
			}

			((TriangleSource) GetSource()).SetNormalized(Normalized);
		}
	}
}