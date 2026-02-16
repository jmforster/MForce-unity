namespace MForce.Unity.Wrapper
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Unity.Graph;

	/*
	 * Unity wrapper for a Graph Instrument
	 */
	public class InstrumentGraphWrapper : SoundSourceWrapper, IInstrumentWrapper
	{
		public InstrumentGraph Instrument_Graph;

		private IInstrument Instrument;

		public override void InitSource()
		{
			// Connect wrapper as "parent"
			Instrument_Graph.InitGraph(this);

			Instrument = Instrument_Graph.GetInstrument();

			UpdateSource();

			SetSource(Instrument);

			if (Debugging) Debug.Log("IGW.Initsource - Instrument = " + Instrument + ", source = " + GetSource());

			Initialized = true;
		}

		public override void UpdateSource()
		{
		}

		public IInstrument GetInstrument()
		{
			return Instrument;
		}
	}
}
