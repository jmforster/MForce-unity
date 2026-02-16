namespace MForce.Unity.Graph.Envelope
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(320)]
	[NodeTint("#B0B080")]
	public class VibratoNode : SourceNode
	{
		[Input] public float Frequency;

		public float Threshold = 0.5f;

		public float Attack = 0.2f;

		public float Speed = 6;
		public float SpeedVar = 0.1f;

		public float Depth = 0.02f;
		public float DepthVar = 0.1f;

		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public SourceNode Speed_Envelope;
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public SourceNode Depth_Envelope;


		[Output] public SourceNode Output;

		private ISingleValueSource FreqSrc;

		private MEnvelope SpeedEnv, DepthEnv;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Frequency").IsConnected)
			{
				((MNode) GetPort("Frequency").Connection.node).InitNode();
			}

			if (GetPort("Speed_Envelope").IsConnected)
			{
				((MNode) GetPort("Speed_Envelope").Connection.node).InitNode();
			}
/*
			if (GetPort("Depth_Envelope").IsConnected)
			{
				((MNode) GetPort("Depth_Envelope").Connection.node).InitNode();
			}
*/
			UpdateChildSources();

			Vibrato vib = new Vibrato(FreqSrc, Threshold, Attack, Speed, Depth, SpeedVar, DepthVar);
			vib.SetName(name);

			SetSource(vib);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			Vibrato vib = (Vibrato) GetSource();

			vib.SetFrequency(FreqSrc);
			vib.SetThreshold(Threshold);
			vib.SetAttack(Attack);

			if (SpeedEnv != null)
			{
				vib.SetSpeedEnvelope(SpeedEnv);
			}
			else
			{
				vib.SetSpeed(Speed);
				vib.SetSpeedVar(SpeedVar);
			}

			if (GetPort("Speed_Envelope").IsConnected)
			{
				DepthEnv = (MEnvelope) GetPort("Depth_Envelope").GetConnection(0).GetOutputValue();
				vib.SetDepthEnvelope(DepthEnv);
			}
			else
			{
				vib.SetDepth(Depth);
				vib.SetDepthVar(DepthVar);
			}
		}

		private void UpdateChildSources()
		{
			if (GetPort("Frequency").IsConnected)
			{
				FreqSrc = (ISingleValueSource) GetPort("Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				FreqSrc = new SimpleValueSource(Frequency);
			}

			if (GetPort("Speed_Envelope").IsConnected)
			{
				SpeedEnv = (MEnvelope) GetPort("Speed_Envelope").GetConnection(0).GetOutputValue();
			}
		}
	}
}