namespace MForce.Unity.Graph
{
	using System;
	using System.Collections.Generic;
	using XNode;

	using MForce.Base;

	[Serializable]
	public abstract class InstrumentNode : InputNode
	{
		[Input] public List<Parameter> Parameters = new List<Parameter>();

		public float High_Boost;

		protected IMonoInstrument Instrument;

		protected void UpdateParameterValues()
		{
			for (int i = 0; i < Parameters.Count; i++)
			{
				Instrument.SetParameterValue(Parameters[i].Name, Parameters[i].Value);
			}
		}

		public override object GetValue(NodePort port)
		{
			return Instrument;
		}

		protected void SetInstrument(IMonoInstrument instrument)
		{
			Instrument = instrument;
		}

		public IMonoInstrument GetInstrument()
		{
			return Instrument;
		}
	}
}