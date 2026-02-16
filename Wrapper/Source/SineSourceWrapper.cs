namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class SineSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Ampl_Source;
		public ValueSourceWrapper Freq_Source;
		public ValueSourceWrapper Phase_Source;

		[Header("Settings")]
		public float Amplitude;
		public float Frequency;
		public float Phase;

		public bool Normalized;

		private ISingleValueSource AmplSrc, FreqSrc, PhaseSrc;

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

			SineSource source = new SineSource(AmplSrc, FreqSrc, PhaseSrc);

			source.SetName(name);
			Debug.Log("SSW source = " + source.GetFullName() + ", source.GetAmpl = " + source.GetAmplitude());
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

			((SineSource) GetSource()).SetNormalized(Normalized);
		}
	}
}