namespace MForce.Unity.Graph.Filter
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class Delay2Node : SourceNode
	{
		[Input] public SourceNode Input_Source;
		[Input] public float Delay_Time;
		[Input] public float Delay_Level;
		[Input] public float Feedback;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc, DTSrc, DLSrc, FBSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Input_Source").IsConnected)
			{
				((MNode) GetPort("Input_Source").Connection.node).InitNode();
			}

			if (GetPort("Delay_Time").IsConnected)
			{
				((MNode) GetPort("Delay_Time").Connection.node).InitNode();
			}

			if (GetPort("Delay_Level").IsConnected)
			{
				((MNode) GetPort("Delay_Level").Connection.node).InitNode();
			}

			if (GetPort("Feedback").IsConnected)
			{
				((MNode) GetPort("Feedback").Connection.node).InitNode();
			}

			UpdateChildSources();

			DelayFilter2 source = new DelayFilter2(InputSrc, DTSrc, DLSrc, FBSrc);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			DelayFilter2 source = (DelayFilter2) GetSource();

			source.SetSource(InputSrc);
			source.SetDelayTime(DTSrc);
			source.SetDelayLevel(DLSrc);
			source.SetFeedback(FBSrc);
		}

		private void UpdateChildSources()
		{
			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Delay_Time").IsConnected)
			{
				DTSrc = (ISingleValueSource) GetPort("Delay_Time").GetConnection(0).GetOutputValue();
			}
			else
			{
				DTSrc = new SimpleValueSource(Delay_Time);
			}

			if (GetPort("Delay_Level").IsConnected)
			{
				DLSrc = (ISingleValueSource) GetPort("Delay_Level").GetConnection(0).GetOutputValue();
			}
			else
			{
				DLSrc = new SimpleValueSource(Delay_Level);
			}

			if (GetPort("Feedback").IsConnected)
			{
				FBSrc = (ISingleValueSource) GetPort("Feedback").GetConnection(0).GetOutputValue();
			}
			else
			{
				FBSrc = new SimpleValueSource(Feedback);
			}
		}
	}
}