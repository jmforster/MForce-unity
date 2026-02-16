namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class RedNoiseSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Freq_Source;
		public ValueSourceWrapper Phase_Source;
		public ValueSourceWrapper Ampl_Source;
		public ValueSourceWrapper Density_Source;
		public ValueSourceWrapper Smooth_Source;
		public ValueSourceWrapper Ramp_Var_Source;
		public ValueSourceWrapper Boost_Source;
		public ValueSourceWrapper Cont_Source;
		public ValueSourceWrapper ZCT_Source;

		[Header("Settings")]
		public float Amplitude = 1;
		public float Frequency = 0.5f;
		public float Phase;
		public float Density = 1;
		public float Smoothness = 0.5f;
		public float Ramp_Variation;
		public float Boost;
		public float Continuity;
		public float Zero_Cross_Tendency;

		private ISingleValueSource FreqSrc, PhaseSrc, AmplSrc, DensSrc, SmoothSrc, RampVarSrc, BoostSrc, ContSrc, ZeroCrossSrc;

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

			// Density
			if (Density_Source != null)
			{
				Density_Source.InitSource();
				DensSrc = Density_Source.GetSource();
			}
			else
			{
				DensSrc = new SimpleValueSource(Density);
			}

			// Smoothness
			if (Smooth_Source != null)
			{
				Smooth_Source.InitSource();
				SmoothSrc = Smooth_Source.GetSource();
			}
			else
			{
				SmoothSrc = new SimpleValueSource(Smoothness);
			}

			// Ramp Variation
			if (Ramp_Var_Source != null)
			{
				Ramp_Var_Source.InitSource();
				RampVarSrc = Ramp_Var_Source.GetSource();
			}
			else
			{
				RampVarSrc = new SimpleValueSource(Ramp_Variation);
			}

			// Boost
			if (Boost_Source != null)
			{
				Boost_Source.InitSource();
				BoostSrc = Boost_Source.GetSource();
			}
			else
			{
				BoostSrc = new SimpleValueSource(Boost);
			}

			// Continuity
			if (Cont_Source != null)
			{
				Cont_Source.InitSource();
				ContSrc = Cont_Source.GetSource();
			}
			else
			{
				ContSrc = new SimpleValueSource(Continuity);
			}

			// Zero Cross Tendency
			if (ZCT_Source != null)
			{
				ZCT_Source.InitSource();
				ZeroCrossSrc = ZCT_Source.GetSource();
			}
			else
			{
				ZeroCrossSrc = new SimpleValueSource(Zero_Cross_Tendency);
			}

			RedNoiseSource source = new RedNoiseSource(AmplSrc, FreqSrc, DensSrc, SmoothSrc, RampVarSrc, BoostSrc, ContSrc, ZeroCrossSrc);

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

			// Density
			if (Density_Source == null)
			{
				((SimpleValueSource) DensSrc).SetValue(Density);
			}

			// Smoothness
			if (Smooth_Source == null)
			{
				((SimpleValueSource) SmoothSrc).SetValue(Smoothness);
			}

			// Ramp Variation
			if (Ramp_Var_Source == null)
			{
				((SimpleValueSource) RampVarSrc).SetValue(Ramp_Variation);
			}

			// Boost
			if (Boost_Source == null)
			{
				((SimpleValueSource) BoostSrc).SetValue(Boost);
			}

			// Zero Cross Tendency
			if (ZCT_Source == null)
			{
				((SimpleValueSource) ZeroCrossSrc).SetValue(Zero_Cross_Tendency);
			}
		}
	}
}