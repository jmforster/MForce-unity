namespace MForce.Unity.Graph.Source.Noise
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class WanderNoise2Node : SourceNode
	{
		[Input] public float Amplitude = 1;
		[Input] public float Min_Speed = 0.5f;
		[Input] public float Max_Speed = 1;
		[Input] public float Reverse_Probability = 0;
		[Input] public float Retrace_Probability = 0;
		[Input] public float Retrace_Percent = 0;

		[Output] public SourceNode Output;

		private ISingleValueSource AmplSrc, MinSpeedSrc, MaxSpeedSrc, RevProbSrc, RetProbSrc, RetPctSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			if (GetPort("Min_Speed").IsConnected)
			{
				((MNode) GetPort("Min_Speed").Connection.node).InitNode();
			}

			if (GetPort("Max_Speed").IsConnected)
			{
				((MNode) GetPort("Max_Speed").Connection.node).InitNode();
			}

			if (GetPort("Reverse_Probability").IsConnected)
			{
				((MNode) GetPort("Reverse_Probability").Connection.node).InitNode();
			}

			if (GetPort("Retrace_Probability").IsConnected)
			{
				((MNode) GetPort("Retrace_Probability").Connection.node).InitNode();
			}

			if (GetPort("Retrace_Percent").IsConnected)
			{
				((MNode) GetPort("Retrace_Percent").Connection.node).InitNode();
			}

			UpdateChildSources();

			WanderNoise2Source source = new WanderNoise2Source(AmplSrc, MinSpeedSrc, MaxSpeedSrc, RevProbSrc, RetProbSrc, RetPctSrc);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			WanderNoise2Source source = (WanderNoise2Source) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetMinSpeed(MinSpeedSrc);
			source.SetMaxSpeed(MaxSpeedSrc);
			source.SetReverseProbability(RevProbSrc);
			source.SetRetraceProbability(RetProbSrc);
			source.SetRetracePercent(RetPctSrc);
		}

		protected void UpdateChildSources()
		{
			if (GetPort("Amplitude").IsConnected)
			{
				AmplSrc = (ISingleValueSource) GetPort("Amplitude").GetConnection(0).GetOutputValue();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude);
			}

			if (GetPort("Min_Speed").IsConnected)
			{
				MinSpeedSrc = (ISingleValueSource) GetPort("Min_Speed").GetConnection(0).GetOutputValue();
			}
			else
			{
				MinSpeedSrc = new SimpleValueSource(Min_Speed);
			}

			if (GetPort("Max_Speed").IsConnected)
			{
				MaxSpeedSrc = (ISingleValueSource) GetPort("Max_Speed").GetConnection(0).GetOutputValue();
			}
			else
			{
				MaxSpeedSrc = new SimpleValueSource(Max_Speed);
			}

			if (GetPort("Reverse_Probability").IsConnected)
			{
				RevProbSrc = (ISingleValueSource) GetPort("Reverse_Probability").GetConnection(0).GetOutputValue();
			}
			else
			{
				RevProbSrc = new SimpleValueSource(Reverse_Probability);
			}

			if (GetPort("Retrace_Probability").IsConnected)
			{
				RetProbSrc = (ISingleValueSource) GetPort("Retrace_Probability").GetConnection(0).GetOutputValue();
			}
			else
			{
				RetProbSrc = new SimpleValueSource(Retrace_Probability);
			}

			if (GetPort("Retrace_Percent").IsConnected)
			{
				RetPctSrc = (ISingleValueSource) GetPort("Retrace_Percent").GetConnection(0).GetOutputValue();
			}
			else
			{
				RetPctSrc = new SimpleValueSource(Reverse_Probability);
			}
		}
	}
}