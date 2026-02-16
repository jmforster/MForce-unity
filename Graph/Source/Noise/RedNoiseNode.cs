namespace MForce.Unity.Graph.Source.Noise
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class RedNoiseNode : WaveNode
	{
		[Input] public float Density = 1;
		[Input] public float Smoothness = 0.5f;
		[Input] public float Ramp_Variation;
		[Input] public float Boost;
		[Input] public float Continuity;
		[Input] public float Zero_Cross_Tendency;

		public bool Normalized;

		[Output] public SourceNode Output;

		private ISingleValueSource DensSrc, SmoothSrc, RampVarSrc, BoostSrc, ContSrc, ZeroCrossSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Density").IsConnected)
			{
				((MNode) GetPort("Density").Connection.node).InitNode();
			}

			if (GetPort("Smoothness").IsConnected)
			{
				((MNode) GetPort("Smoothness").Connection.node).InitNode();
			}

			if (GetPort("Ramp_Variation").IsConnected)
			{
				((MNode) GetPort("Ramp_Variation").Connection.node).InitNode();
			}

			if (GetPort("Boost").IsConnected)
			{
				((MNode) GetPort("Boost").Connection.node).InitNode();
			}

			if (GetPort("Continuity").IsConnected)
			{
				((MNode) GetPort("Continuity").Connection.node).InitNode();
			}

			if (GetPort("Zero_Cross_Tendency").IsConnected)
			{
				((MNode) GetPort("Zero_Cross_Tendency").Connection.node).InitNode();
			}

			UpdateChildSources();

			// NOTE: Phase note used by RedNoise
			RedNoiseSource source = new RedNoiseSource(AmplSrc, FreqSrc, DensSrc, SmoothSrc, RampVarSrc, BoostSrc, ContSrc, ZeroCrossSrc);

			source.SetName(name);
			source.SetNormalized(Normalized);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();
			RedNoiseSource source = (RedNoiseSource) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetFrequency(FreqSrc);
			source.SetPhase(PhaseSrc);

			source.SetDensity(DensSrc);
			source.SetSmoothness(SmoothSrc);
			source.SetRampVariation(RampVarSrc);
			source.SetBoost(BoostSrc);
			source.SetContinuity(ContSrc);
			source.SetZeroCrossTendency(ZeroCrossSrc);

			source.SetNormalized(Normalized);
		}

		protected override void UpdateChildSources()
		{
			base.UpdateChildSources();

			if (GetPort("Density").IsConnected)
			{
				DensSrc = (ISingleValueSource) GetPort("Density").GetConnection(0).GetOutputValue();
			}
			else
			{
				DensSrc = new SimpleValueSource(Density);
			}

			if (GetPort("Smoothness").IsConnected)
			{
				SmoothSrc = (ISingleValueSource) GetPort("Smoothness").GetConnection(0).GetOutputValue();
			}
			else
			{
				SmoothSrc = new SimpleValueSource(Smoothness);
			}

			if (GetPort("Ramp_Variation").IsConnected)
			{
				RampVarSrc = (ISingleValueSource) GetPort("Ramp_Variation").GetConnection(0).GetOutputValue();
			}
			else
			{
				RampVarSrc = new SimpleValueSource(Ramp_Variation);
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

			if (GetPort("Zero_Cross_Tendency").IsConnected)
			{
				ZeroCrossSrc = (ISingleValueSource) GetPort("Zero_Cross_Tendency").GetConnection(0).GetOutputValue();
			}
			else
			{
				ZeroCrossSrc = new SimpleValueSource(Zero_Cross_Tendency);
			}
		}
	}
}