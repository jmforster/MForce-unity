namespace MForce.Unity.Graph.Source.Noise
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class WhiteNoiseNode : SourceNode
	{
		[Input] public float Amplitude = 1;
		[Input] public float Density = 1;
		[Input] public float Boost = 0;
		[Input] public float Continuity = 0;

		[Output] public SourceNode Output;

		private ISingleValueSource AmplSrc, DensSrc, BoostSrc, ContSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			if (GetPort("Density").IsConnected)
			{
				((MNode) GetPort("Density").Connection.node).InitNode();
			}

			if (GetPort("Boost").IsConnected)
			{
				((MNode) GetPort("Boost").Connection.node).InitNode();
			}

			if (GetPort("Continuity").IsConnected)
			{
				((MNode) GetPort("Continuity").Connection.node).InitNode();
			}

			UpdateChildSources();

			WhiteNoiseSource source = new WhiteNoiseSource(AmplSrc, DensSrc, BoostSrc, ContSrc);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			WhiteNoiseSource source = (WhiteNoiseSource) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetDensity(DensSrc);
			source.SetBoost(BoostSrc);
			source.SetContinuity(ContSrc);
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

			if (GetPort("Density").IsConnected)
			{
				DensSrc = (ISingleValueSource) GetPort("Density").GetConnection(0).GetOutputValue();
			}
			else
			{
				DensSrc = new SimpleValueSource(Density);
			}

			if (GetPort("Boost").IsConnected)
			{
				BoostSrc = (ISingleValueSource) GetPort("Boost").GetConnection(0).GetOutputValue();
			}
			else
			{
				BoostSrc = new SimpleValueSource(Boost);
			}

			if (GetPort("Continuity").IsConnected)
			{
				ContSrc = (ISingleValueSource) GetPort("Continuity").GetConnection(0).GetOutputValue();
			}
			else
			{
				ContSrc = new SimpleValueSource(Continuity);
			}
		}
	}
}