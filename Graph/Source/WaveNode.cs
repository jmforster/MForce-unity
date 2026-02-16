namespace MForce.Unity.Graph.Source
{
	using System;
	using UnityEngine;

	using MForce.Base;

	[Serializable]
	public abstract class WaveNode : SourceNode
	{
		[Input]
		public float Amplitude = 1;

		[Input]
		public float Frequency;

		[Input]
		public float Phase;

		protected ISingleValueSource AmplSrc, FreqSrc, PhaseSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			if (GetPort("Frequency").IsConnected)
			{
				((MNode) GetPort("Frequency").Connection.node).InitNode();
			}

			if (GetPort("Phase").IsConnected)
			{
				((MNode) GetPort("Phase").Connection.node).InitNode();
			}

			UpdateChildSources();
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			WaveSource source = (WaveSource) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetFrequency(FreqSrc);
			source.SetPhase(PhaseSrc);
		}

		protected virtual void UpdateChildSources()
		{
			if (GetPort("Amplitude").IsConnected)
			{
				AmplSrc = (ISingleValueSource) GetPort("Amplitude").GetConnection(0).GetOutputValue();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude);
			}

			if (GetPort("Frequency").IsConnected)
			{
				FreqSrc = (ISingleValueSource) GetPort("Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				FreqSrc = new SimpleValueSource(Frequency);
			}

			if (GetPort("Phase").IsConnected)
			{
				PhaseSrc = (ISingleValueSource) GetPort("Phase").GetConnection(0).GetOutputValue();
			}
			else
			{
				PhaseSrc = new SimpleValueSource(Phase);
			}
		}
	}
}