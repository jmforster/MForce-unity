using System;

using UnityEngine;

using XNode;

using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class CombinedNode : SourceNode
	{
		[Input] public SourceNode Source1;
		[Input] public SourceNode Source2;

		[Input] public float Amplitude = 1;

		public CombineOperation Operation;

		public float Gain_Adjustment;

		[Output] public SourceNode Output;

		private ISingleValueSource Src1, Src2, AmplSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Source1").IsConnected)
			{
				((MNode) GetPort("Source1").Connection.node).InitNode();
			}

			if (GetPort("Source2").IsConnected)
			{
				((MNode) GetPort("Source2").Connection.node).InitNode();
			}

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			UpdateChildSources();

			CombinedSource source = new CombinedSource(Src1, Src2, AmplSrc, Operation, Gain_Adjustment);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			if (GetPort("Source1").IsConnected)
			{
				((MNode) GetPort("Source1").Connection.node).InitNode();
			}

			if (GetPort("Source2").IsConnected)
			{
				((MNode) GetPort("Source2").Connection.node).InitNode();
			}

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			UpdateChildSources();

			CombinedSource source = (CombinedSource) GetSource();

			source.SetSource1(Src1);
			source.SetSource2(Src2);
			source.SetAmplitude(AmplSrc);
			source.SetOperation(Operation);
			source.SetGainAdjustment(Gain_Adjustment);
		}

		private void UpdateChildSources()
		{
			if (GetPort("Source1").IsConnected)
			{
				Src1 = (ISingleValueSource) GetPort("Source1").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Source2").IsConnected)
			{
				Src2 = (ISingleValueSource) GetPort("Source2").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Amplitude").IsConnected)
			{
				AmplSrc = (ISingleValueSource) GetPort("Amplitude").GetConnection(0).GetOutputValue();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude);
			}
		}
	}
}