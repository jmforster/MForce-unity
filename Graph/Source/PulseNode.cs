namespace MForce.Unity.Graph.Source
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class PulseNode : WaveNode
	{
		[Input] public float Duty_Cycle = 0.5f;
		[Input] public float Bend;

		public bool Normalized;

		[Output] public SourceNode Output;

		private ISingleValueSource DutySrc, BendSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Duty_Cycle").IsConnected)
			{
				((MNode) GetPort("Duty_Cycle").Connection.node).InitNode();
			}

			if (GetPort("Bend").IsConnected)
			{
				((MNode) GetPort("Bend").Connection.node).InitNode();
			}

			UpdateChildSources();

			PulseSource source = new PulseSource(AmplSrc, FreqSrc, PhaseSrc, DutySrc, BendSrc);

			source.SetName(name);
			source.SetNormalized(Normalized);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			PulseSource source = (PulseSource) GetSource();

			source.SetDutyCycle(DutySrc);
			source.SetBend(BendSrc);

			source.SetNormalized(Normalized);
		}

		protected override void UpdateChildSources()
		{
			base.UpdateChildSources();

			if (GetPort("Duty_Cycle").IsConnected)
			{
				DutySrc = (ISingleValueSource) GetPort("Duty_Cycle").GetConnection(0).GetOutputValue();
			}
			else
			{
				DutySrc = new SimpleValueSource(Duty_Cycle);
			}

			if (GetPort("Bend").IsConnected)
			{
				BendSrc = (ISingleValueSource) GetPort("Bend").GetConnection(0).GetOutputValue();
			}
			else
			{
				BendSrc = new SimpleValueSource(Bend);
			}
		}
	}
}
