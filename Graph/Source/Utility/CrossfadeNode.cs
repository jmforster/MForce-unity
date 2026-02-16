using System;

using UnityEngine;

using XNode;

using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class CrossfadeNode : SourceNode
	{
		[Input] public SourceNode Source1;
		[Input] public SourceNode Source2;

		[Input] public float Amplitude = 1;

		public float Ratio, Overlap, Gain_Adjustment;

		[Output] public SourceNode Output;

		private ISingleValueSource Src1, Src2, AmplSrc;

		public override void InitNode()
		{
			Debug.Log("Crossfade - InitNode");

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

			CrossfadeSource source = new CrossfadeSource(Src1, Src2, AmplSrc, Ratio, Overlap, Gain_Adjustment);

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

			CrossfadeSource source = (CrossfadeSource) GetSource();

			source.SetSource1(Src1);
			source.SetSource2(Src2);
			source.SetAmplitude(AmplSrc);
			Debug.Log("Set ratio to " + Ratio);
			source.SetRatio(Ratio);
			source.SetOverlap(Overlap);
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