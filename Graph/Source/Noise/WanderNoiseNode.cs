namespace MForce.Unity.Graph.Source.Noise
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class WanderNoiseNode : SourceNode
	{
		[Input] public float Amplitude = 1;
		[Input] public float Speed = 1;
		[Input] public float Delta_Speed = 0;
		[Input] public float Slope_Limit = 0;

		[Output] public SourceNode Output;

		private ISingleValueSource AmplSrc, SpeedSrc, DSSrc, SLSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			if (GetPort("Speed").IsConnected)
			{
				((MNode) GetPort("Speed").Connection.node).InitNode();
			}

			if (GetPort("Delta_Speed").IsConnected)
			{
				((MNode) GetPort("Delta_Speed").Connection.node).InitNode();
			}

			if (GetPort("Slope_Limit").IsConnected)
			{
				((MNode) GetPort("Slope_Limit").Connection.node).InitNode();
			}

			UpdateChildSources();

			WanderNoiseSource source = new WanderNoiseSource(AmplSrc, SpeedSrc, DSSrc, SLSrc);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			WanderNoiseSource source = (WanderNoiseSource) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetSpeed(SpeedSrc);
			source.SetDeltaSpeed(DSSrc);
			source.SetSlopeLimit(SLSrc);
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

			if (GetPort("Speed").IsConnected)
			{
				SpeedSrc = (ISingleValueSource) GetPort("Speed").GetConnection(0).GetOutputValue();
			}
			else
			{
				SpeedSrc = new SimpleValueSource(Speed);
			}

			if (GetPort("Delta_Speed").IsConnected)
			{
				DSSrc = (ISingleValueSource) GetPort("Delta_Speed").GetConnection(0).GetOutputValue();
			}
			else
			{
				DSSrc = new SimpleValueSource(Delta_Speed);
			}

			if (GetPort("Slope_Limit").IsConnected)
			{
				SLSrc = (ISingleValueSource) GetPort("Slope_Limit").GetConnection(0).GetOutputValue();
			}
			else
			{
				SLSrc = new SimpleValueSource(Slope_Limit);
			}
		}
	}
}