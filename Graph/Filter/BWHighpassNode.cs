namespace MForce.Unity.Graph.Filter
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Filter;

	[Serializable]
	public class BWHighpassNode : SourceNode
	{
		[Input] public SourceNode Input_Source;

		[Input] public float Cutoff_Frequency;

		public int Section_Count;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc, CFSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Input_Source").IsConnected)
			{
				((MNode) GetPort("Input_Source").Connection.node).InitNode();
			}

			if (GetPort("Cutoff_Frequency").IsConnected)
			{
				((MNode) GetPort("Cutoff_Frequency").Connection.node).InitNode();
			}

			UpdateChildSources();

			BWHighpassFilter source = new BWHighpassFilter(InputSrc, CFSrc, Section_Count);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			BWHighpassFilter source = (BWHighpassFilter) GetSource();

			source.SetSource(InputSrc);
			source.SetCutoffFrequency(CFSrc);
			source.SetSectionCount(Section_Count);

		}

		private void UpdateChildSources()
		{
			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Cutoff_Frequency").IsConnected)
			{
				CFSrc = (ISingleValueSource) GetPort("Cutoff_Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				CFSrc = new SimpleValueSource(Cutoff_Frequency);
			}
		}
	}
}