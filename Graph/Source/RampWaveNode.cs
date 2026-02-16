namespace MForce.Unity.Graph.Source
{
	using System;

	using MForce.Sound.Source;
	using MForce.Utility;

	[Serializable]
	public class RampWaveNode : WaveNode
	{
		public float Start_Value;
		public float End_Value;
		public RampType Ramp_Type;
		public float Power;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			base.InitNode();

			RampWaveSource source = new RampWaveSource(AmplSrc, FreqSrc, PhaseSrc, new Ramp(Start_Value, End_Value, Ramp_Type, Power));

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			RampWaveSource source = (RampWaveSource) GetSource();

			source.SetStartValue(Start_Value);
			source.SetEndValue(End_Value);
			source.SetRampType(Ramp_Type);
			source.SetPower(Power);
		}
	}
}