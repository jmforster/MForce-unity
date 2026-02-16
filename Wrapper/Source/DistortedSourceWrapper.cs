namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class DistortedSourceWrapper : ValueSourceWrapper
	{
		public ValueSourceWrapper Value_Source;
		public ValueSourceWrapper Amplitude_Source;
		public ValueSourceWrapper Density_Source;
		public ValueSourceWrapper Gain_Source;
		public ValueSourceWrapper Shift_Source;

		public float Amplitude = 1;
		public float Density;
		public float Gain;
		public float Shift;

		private ISingleValueSource ValSrc, AmplSrc, DensSrc, GainSrc, ShiftSrc;

		public override void InitSource()
		{
			if (Debugging) Debug.Log("VarSourceWrapper: Init");

			// Value
			if (Value_Source != null)
			{
				Value_Source.InitSource();
				ValSrc = Value_Source.GetSource();
			}
			else
			{
				throw new MissingReferenceException("Value Source is required.");
			}

			// Amplitude
			if (Amplitude_Source != null)
			{
				Amplitude_Source.InitSource();
				AmplSrc = Amplitude_Source.GetSource();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude);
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

			// Gain
			if (Gain_Source != null)
			{
				Gain_Source.InitSource();
				GainSrc = Gain_Source.GetSource();
			}
			else
			{
				GainSrc = new SimpleValueSource(Gain);
			}

			// Shift
			if (Shift_Source != null)
			{
				Shift_Source.InitSource();
				ShiftSrc = Shift_Source.GetSource();
			}
			else
			{
				ShiftSrc = new SimpleValueSource(Shift);
			}

			DistortedSource source = new DistortedSource(ValSrc, AmplSrc, DensSrc, GainSrc, ShiftSrc);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			// Amplitude
			if (Amplitude_Source == null)
			{
				((SimpleValueSource) AmplSrc).SetValue(Amplitude);
			}

			// Density
			if (Density_Source == null)
			{
				((SimpleValueSource) DensSrc).SetValue(Density);
			}

			// Gain
			if (Gain_Source == null)
			{
				((SimpleValueSource) GainSrc).SetValue(Gain);
			}

			// Shift
			if (Shift_Source == null)
			{
				((SimpleValueSource) ShiftSrc).SetValue(Shift);
			}
		}
	}
}