namespace MForce.Unity.Graph.Source
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class FMNode : WaveNode
	{
		[Input] public WaveNode Carrier;
		[Input] public WaveNode Modulator;
		[Input] public float Carrier_Ratio;
		[Input] public float Mod_Ratio;
		[Input] public float Depth;

		[Output] public SourceNode Output;

		private WaveSource CarrierSrc, ModSrc;
		private ISingleValueSource CRSrc, MRSrc, DepthSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Carrier").IsConnected)
			{
				((MNode) GetPort("Carrier").Connection.node).InitNode();
			}

			if (GetPort("Modulator").IsConnected)
			{
				((MNode) GetPort("Modulator").Connection.node).InitNode();
			}

			if (GetPort("Carrier_Ratio").IsConnected)
			{
				((MNode) GetPort("Carrier_Ratio").Connection.node).InitNode();
			}

			if (GetPort("Mod_Ratio").IsConnected)
			{
				((MNode) GetPort("Mod_Ratio").Connection.node).InitNode();
			}

			if (GetPort("Depth").IsConnected)
			{
				((MNode) GetPort("Depth").Connection.node).InitNode();
			}

			UpdateChildSources();

			FMSource source = new FMSource(AmplSrc, FreqSrc, PhaseSrc, CarrierSrc, CRSrc, ModSrc, MRSrc, DepthSrc);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			FMSource source = (FMSource) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetFrequency(FreqSrc);
			source.SetPhase(PhaseSrc);

			if (CarrierSrc != null)
			{
				source.SetCarrier(CarrierSrc);
			}

			if (ModSrc != null)
			{
				source.SetModulator(ModSrc);
			}

			source.SetCarrierRatio(CRSrc);
			source.SetModRatio(MRSrc);
			source.SetDepth(DepthSrc);
		}

		protected override void UpdateChildSources()
		{
			base.UpdateChildSources();

			if (GetPort("Carrier").IsConnected)
			{
				CarrierSrc = (WaveSource) GetPort("Carrier").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Modulator").IsConnected)
			{
				ModSrc = (WaveSource) GetPort("Modulator").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Carrier_Ratio").IsConnected)
			{
				CRSrc = (ISingleValueSource) GetPort("Carrier_Ratio").GetConnection(0).GetOutputValue();
			}
			else
			{
				CRSrc = new SimpleValueSource(Carrier_Ratio);
			}

			if (GetPort("Mod_Ratio").IsConnected)
			{
				MRSrc = (ISingleValueSource) GetPort("Mod_Ratio").GetConnection(0).GetOutputValue();
			}
			else
			{
				MRSrc = new SimpleValueSource(Mod_Ratio);
			}

			if (GetPort("Depth").IsConnected)
			{
				DepthSrc = (ISingleValueSource) GetPort("Mod_Ratio").GetConnection(0).GetOutputValue();
			}
			else
			{
				DepthSrc = new SimpleValueSource(Depth);
			}
		}
	}
}