namespace MForce.Unity.Graph.Filter
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class DistortionNode : SourceNode
	{
		[Input] public SourceNode Input_Source;

		[Input] public float Amplitude = 1;
		[Input] public float Density = 1;
		[Input] public float Gain = 1;
		[Input] public float Shift= 0;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc, AmplSrc, DensitySrc, GainSrc, ShiftSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Input_Source").IsConnected)
			{
				((MNode) GetPort("Input_Source").Connection.node).InitNode();
			}

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			if (GetPort("Density").IsConnected)
			{
				((MNode) GetPort("Density").Connection.node).InitNode();
			}

			if (GetPort("Gain").IsConnected)
			{
				((MNode) GetPort("Gain").Connection.node).InitNode();
			}

			if (GetPort("Shift").IsConnected)
			{
				((MNode) GetPort("Shift").Connection.node).InitNode();
			}

			UpdateChildSources();

			DistortedSource source = new DistortedSource(InputSrc, AmplSrc, DensitySrc, GainSrc, ShiftSrc);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			DistortedSource source = (DistortedSource) GetSource();

			source.SetSource(InputSrc);
			source.SetAmplitude(AmplSrc);
			source.SetDensity(DensitySrc);
			source.SetGain(GainSrc);
			source.SetShift(ShiftSrc);
		}

		private void UpdateChildSources()
		{
			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Amplitude").IsConnected)
			{
				AmplSrc = (ISingleValueSource) GetPort("Amplitude").GetConnection(0).GetOutputValue();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude);
			}

			if (GetPort("Density").IsConnected)
			{
				DensitySrc = (ISingleValueSource) GetPort("Density").GetConnection(0).GetOutputValue();
			}
			else
			{
				DensitySrc = new SimpleValueSource(Density);
			}

			if (GetPort("Gain").IsConnected)
			{
				GainSrc = (ISingleValueSource) GetPort("Gain").GetConnection(0).GetOutputValue();
			}
			else
			{
				GainSrc = new SimpleValueSource(Gain);
			}

			if (GetPort("Shift").IsConnected)
			{
				ShiftSrc = (ISingleValueSource) GetPort("Shift").GetConnection(0).GetOutputValue();
			}
			else
			{
				ShiftSrc = new SimpleValueSource(Shift);
			}
		}
	}
}