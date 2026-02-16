using System;
using UnityEngine;
using XNode;
using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class RangeOscNode : SourceNode
	{
		[Input] public float Min;
		[Input] public float Max;
		[Input] public float Frequency;

		[Output] public SourceNode Output;

		private ISingleValueSource MinSrc, MaxSrc, FreqSrc;

		public override void InitNode()
		{
			Debug.Log("Range - InitNode");

			base.InitNode();

			if (GetPort("Min").IsConnected)
			{
				((MNode) GetPort("Min").Connection.node).InitNode();
			}

			if (GetPort("Max").IsConnected)
			{
				((MNode) GetPort("Max").Connection.node).InitNode();
			}

			if (GetPort("Frequency").IsConnected)
			{
				((MNode) GetPort("Frequency").Connection.node).InitNode();
			}

			UpdateChildSources();

			RangeSource source = new RangeSource(MinSrc, MaxSrc, new SineSource(SimpleValueSource.ONE, FreqSrc, SimpleValueSource.ZERO));

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			if (GetPort("Min").IsConnected)
			{
				((MNode) GetPort("Min").Connection.node).InitNode();
			}

			if (GetPort("Max").IsConnected)
			{
				((MNode) GetPort("Max").Connection.node).InitNode();
			}

			if (GetPort("Frequency").IsConnected)
			{
				FreqSrc = (ISingleValueSource) GetPort("Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				FreqSrc = new SimpleValueSource(Frequency);
			}

			UpdateChildSources();

			RangeSource source = (RangeSource) GetSource();

			source.SetMin(MinSrc);
			source.SetMax(MaxSrc);
			source.SetVar(new SineSource(SimpleValueSource.ONE, FreqSrc, SimpleValueSource.ZERO));
		}

		private void UpdateChildSources()
		{
			if (GetPort("Min").IsConnected)
			{
				MinSrc = (ISingleValueSource) GetPort("Min").GetConnection(0).GetOutputValue();
			}
			else
			{
				MinSrc = new SimpleValueSource(Min);
			}

			if (GetPort("Max").IsConnected)
			{
				MaxSrc = (ISingleValueSource) GetPort("Max").GetConnection(0).GetOutputValue();
			}
			else
			{
				MaxSrc = new SimpleValueSource(Max);
			}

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