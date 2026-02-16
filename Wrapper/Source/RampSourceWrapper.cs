namespace MForce.Unity.Wrapper.Source
{
	using MForce.Base;
	using MForce.Utility;
	using MForce.Sound.Source;

	public class RampSourceWrapper : ValueSourceWrapper
	{
		public float Start_Value;
		public float End_Value;
		public RampType Ramp_Type;
		public float Power;

		public override void InitSource()
		{
			// Debug.Log("RampVSWrapper: Init");

			RampSource source = new RampSource(new Ramp(Start_Value, End_Value, Ramp_Type, Power));
			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			((RampSource) GetSource()).SetStartValue(Start_Value);
			((RampSource) GetSource()).SetEndValue(End_Value);
			((RampSource) GetSource()).SetRampType(Ramp_Type);
			((RampSource) GetSource()).SetPower(Power);
		}
	}
}