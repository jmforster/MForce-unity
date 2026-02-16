namespace MForce.Unity.Graph.Filter
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Filter;

	[Serializable]
	public class BWBandpassNode : SourceNode
	{
		[Input] public SourceNode Input_Source;

		[Input] public float Low_Cutoff;
		[Input] public float High_Cutoff;

		public int Section_Count;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc, LCSrc, HCSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Input_Source").IsConnected)
			{
				((MNode) GetPort("Input_Source").Connection.node).InitNode();
			}

			if (GetPort("Low_Cutoff").IsConnected)
			{
				((MNode) GetPort("Low_Cutoff").Connection.node).InitNode();
			}

			if (GetPort("High_Cutoff").IsConnected)
			{
				((MNode) GetPort("High_Cutoff").Connection.node).InitNode();
			}

			UpdateChildSources();

			BWBandpassFilter source = new BWBandpassFilter(InputSrc, LCSrc, HCSrc, Section_Count);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			BWBandpassFilter source = (BWBandpassFilter) GetSource();

			source.SetSource(InputSrc);
			source.SetLowCutoff(LCSrc);
			source.SetHighCutoff(HCSrc);
			source.SetSectionCount(Section_Count);

		}

		private void UpdateChildSources()
		{
			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Low_Cutoff").IsConnected)
			{
				LCSrc = (ISingleValueSource) GetPort("Low_Cutoff").GetConnection(0).GetOutputValue();
			}
			else
			{
				LCSrc = new SimpleValueSource(Low_Cutoff);
			}

			if (GetPort("High_Cutoff").IsConnected)
			{
				HCSrc = (ISingleValueSource) GetPort("High_Cutoff").GetConnection(0).GetOutputValue();
			}
			else
			{
				HCSrc = new SimpleValueSource(High_Cutoff);
			}
		}
	}
}