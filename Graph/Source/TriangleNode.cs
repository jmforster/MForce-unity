namespace MForce.Unity.Graph.Source
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class TriangleNode : WaveNode
	{
		[Input] public float Bias;

		public bool Normalized;

		[Output] public SourceNode Output;

		private ISingleValueSource BiasSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Bias").IsConnected)
			{
				((MNode) GetPort("Bias").Connection.node).InitNode();
			}

			UpdateChildSources();

			TriangleSource source = new TriangleSource(AmplSrc, FreqSrc, PhaseSrc, BiasSrc);

			source.SetName(name);
			source.SetNormalized(Normalized);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();
			TriangleSource source = (TriangleSource) GetSource();

			source.SetBias(BiasSrc);
			source.SetNormalized(Normalized);
		}

		protected override void UpdateChildSources()
		{
			base.UpdateChildSources();

			if (GetPort("Bias").IsConnected)
			{
				BiasSrc = (ISingleValueSource) GetPort("Bias").GetConnection(0).GetOutputValue();
			}
			else
			{
				BiasSrc = new SimpleValueSource(Bias);
			}
		}
	}
}
