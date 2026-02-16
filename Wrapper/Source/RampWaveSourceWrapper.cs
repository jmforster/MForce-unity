namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;
	using MForce.Utility;

	public class RampWaveSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Ampl_Source;
		public ValueSourceWrapper Freq_Source;
		public ValueSourceWrapper Phase_Source;

		[Header("Settings")]
		public float Amplitude;
		public float Frequency;
		public float Phase;

		[Header("Ramp")]
		public float Start_Value;
		public float End_Value;
		public RampType Ramp_Type;
		public float Power;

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

			RampWaveSource source = new RampWaveSource(AmplSrc, FreqSrc, PhaseSrc, new Ramp(Start_Value, End_Value, Ramp_Type, Power));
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

			// Ramp
			((RampWaveSource) GetSource()).SetStartValue(Start_Value);
			((RampWaveSource) GetSource()).SetEndValue(End_Value);
			((RampWaveSource) GetSource()).SetRampType(Ramp_Type);
			((RampWaveSource) GetSource()).SetPower(Power);
		}
	}
}