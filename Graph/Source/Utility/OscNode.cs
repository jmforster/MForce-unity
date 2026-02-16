using System;
using UnityEngine;
using XNode;
using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class OscNode : SourceNode
	{
		[Input] public float Frequency;

		[Output] public SourceNode Output;

		private ISingleValueSource FreqSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Frequency").IsConnected)
			{
				((MNode) GetPort("Frequency").Connection.node).InitNode();
			}

			UpdateChildSources();

			RangeSource source = new RangeSource(SimpleValueSource.ZERO, SimpleValueSource.ONE, new SineSource(SimpleValueSource.ONE, FreqSrc, SimpleValueSource.ZERO));

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			RangeSource source = (RangeSource) GetSource();

			source.SetVar(new SineSource(SimpleValueSource.ONE, FreqSrc, SimpleValueSource.ZERO));
		}

		private void UpdateChildSources()
		{
			if (GetPort("Frequency").IsConnected)
			{
				FreqSrc = (ISingleValueSource) GetPort("Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				FreqSrc = new SimpleValueSource(Frequency);
			}
		}
	}
}