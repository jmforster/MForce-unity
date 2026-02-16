namespace MForce.Unity.Graph
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;
	using MForce.Sound.Instrument;

	[Serializable]
	public class SimpleInstrumentNode : InstrumentNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public SourceNode Sources;

		public float Volume = 1;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			base.InitNode();

			NodePort srcPort = GetPort("Sources");

			SourceNode srcNode;

			if (srcPort.IsConnected)
			{
				ISingleValueSource[] sources = new ISingleValueSource[srcPort.ConnectionCount];

				for (int i = 0; i < srcPort.ConnectionCount; i++)
				{
					srcNode = ((SourceNode) srcPort.GetConnection(i).node);

					srcNode.InitNode();

					sources[i] = (ISingleValueSource) srcPort.GetConnection(i).GetOutputValue();
				}

				if (sources.Length == 1)
				{
					Instrument = new SimpleInstrument(sources[0]);
				}
				else
				{
					Instrument = new SimpleInstrument(sources, 0);
				}

				Instrument.SetVolume(new SimpleValueSource(Volume));

				SetInstrument(Instrument);
			}
			else
			{
				throw new MissingComponentException("Instrument node has no source connected");
			}

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			NodePort srcPort = GetPort("Source");

			/*
			if (srcPort.IsConnected)
			{
				ISingleValueSource source = (ISingleValueSource) srcPort.GetInputValue();

				SimpleInstrument inst = (SimpleInstrument) GetInstrument();

				inst.SetSource(source);

				inst.SetHighBoost(High_Boost);

				UpdateParameterValues();
			}
			*/
		}

	}

	[Serializable]
	public class Parameter
	{
			public string Name;
			public float Value;
	}
}