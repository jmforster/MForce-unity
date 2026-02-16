namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class PulseSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Ampl_Source;
		public ValueSourceWrapper Freq_Source;
		public ValueSourceWrapper Phase_Source;
		public ValueSourceWrapper Duty_Cycle_Source;
		public ValueSourceWrapper Bend_Source;

		[Header("Settings")]
		public float Amplitude, Frequency, Phase, Duty_Cycle, Bend;

		public bool Fixed_Frequency;

		private ISingleValueSource FreqSrc, PhaseSrc, AmplSrc, DutySrc, BendSrc;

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

			// Duty
			if (Duty_Cycle_Source != null)
			{
				Duty_Cycle_Source.InitSource();
				DutySrc = Duty_Cycle_Source.GetSource();
			}
			else
			{
				DutySrc = new SimpleValueSource(Duty_Cycle);
			}

			// Bend
			if (Bend_Source != null)
			{
				Bend_Source.InitSource();
				BendSrc = Bend_Source.GetSource();
			}
			else
			{
				BendSrc = new SimpleValueSource(Bend);
			}

			PulseSource source = new PulseSource(AmplSrc, FreqSrc, PhaseSrc, DutySrc, BendSrc);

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

			// Duty
			if (Duty_Cycle_Source == null)
			{
				((SimpleValueSource) DutySrc).SetValue(Duty_Cycle);
			}

			// Bend
			if (Bend_Source == null)
			{
				((SimpleValueSource) BendSrc).SetValue(Bend);
			}
		}
	}
}