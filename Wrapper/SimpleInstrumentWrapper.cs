namespace MForce.Unity.Wrapper
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Instrument;

	public class SimpleInstrumentWrapper : SoundSourceWrapper, IInstrumentWrapper
	{
		public ValueSourceWrapper[] Value_Sources;

		public string[] Parameter_Names;
		public float[] Parameter_Values;

		[Range(0f, 1f)]
		public float Volume = 1;

		private IInstrument Instrument;

		public override void InitSource()
		{
			ISingleValueSource[] sources = new ISingleValueSource[Value_Sources.Length];

			for (int i = 0; i < Value_Sources.Length; i++)
			{
				Value_Sources[i].InitSource();
				sources[i] = Value_Sources[i].GetSource();
			}

			if (Value_Sources.Length == 1)
			{
				Instrument = new SimpleInstrument(sources[0]);
			}
			else
			{
				Instrument = new SimpleInstrument(sources, 0);
			}

			Instrument.SetVolume(new SimpleValueSource(Volume));

			SetSource(Instrument);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			Instrument.SetVolume(new SimpleValueSource(Volume));

			for (int i = 0; i < Parameter_Names.Length; i++)
			{
				((SimpleInstrument) Instrument).SetParameterValue(Parameter_Names[i], Parameter_Values[i]);
			}
		}

		public IInstrument GetInstrument()
		{
			return Instrument;
		}
	}
}