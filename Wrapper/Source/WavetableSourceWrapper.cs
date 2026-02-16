namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class WavetableSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Ampl_Source;
		public ValueSourceWrapper Freq_Source;
		public ValueSourceWrapper Phase_Source;
		public ValueSourceWrapper Input_Source;

		[Header("Settings")]
		public float Amplitude;
		public float Frequency;
		public float Phase;

		public float Sample_Length = 0.1f;
		public float Evol_Samples = 2;
		public float Evol_Speed = 1;

		public int Table_Count = 1;
		public int Table_Offset;

		public string Input_File;

		private ISingleValueSource AmplSrc, FreqSrc, PhaseSrc, InputSrc;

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

			// Input Source (optional)
			if (Input_Source != null)
			{
				Input_Source.InitSource();
				InputSrc = Input_Source.GetSource();
			}

			WavetableSource source = new WavetableSource(AmplSrc, FreqSrc, PhaseSrc);

			if (Evol_Samples != 0)
			{
				// TODO: Fix.. 3rd arg is decay factor
				source.SetEvolution(new AveragingEvolution(Evol_Samples, Evol_Speed, 0.996f));
			}

			if (InputSrc != null)
			{
				source.SetInputSource(InputSrc, Sample_Length);
			}

			// Debug.Log("SineSourceWrapper: Init, source = " + GetSource());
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

			if (Evol_Samples != 0)
			{
				// TODO: Fix.. 3rd arg is decay factor
				((WavetableSource) GetSource()).SetEvolution(new AveragingEvolution(Evol_Samples, Evol_Speed, 0.996f));
			}
		}
	}
}