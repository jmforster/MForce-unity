namespace MForce.Unity.Graph.Filter
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class DelayNode : SourceNode
	{
		[Input] public SourceNode Input_Source;
		[Input] public int Sample_Count;
		[Input] public float Weight;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Input_Source").IsConnected)
			{
				((MNode) GetPort("Input_Source").Connection.node).InitNode();
			}

			UpdateChildSources();

			DelayFilter source = new DelayFilter(InputSrc, Sample_Count, Weight);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			DelayFilter source = (DelayFilter) GetSource();

			source.SetSource(InputSrc);
			source.SetSampleCount(Sample_Count);
			source.SetWeight(Weight);
		}

		private void UpdateChildSources()
		{
			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}
		}
	}
}