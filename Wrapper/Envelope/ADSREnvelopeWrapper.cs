namespace MForce.Unity.Wrapper.Envelope
{
	using MForce.Utility;
	using MForce.Sound.Envelope;

	public class ADSREnvelopeWrapper : ValueSourceWrapper
	{
		public float Attack_Pct = 0.1f, Decay_Pct = 0.1f, Sustain_Level = 0.6f, Release_Pct = 0.1f;

		public bool Fixed;

		public override void InitSource()
		{
			ADSREnvelope env = new ADSREnvelope();

			env.SetName(name);

			SetSource(env);

			UpdateSource();

			Initialized = true;
		}

		public override void UpdateSource()
		{
			ADSREnvelope env = (ADSREnvelope) GetSource();

			env.SetAttackParameters(Attack_Pct, 0, 99, 0, 1, RampType.Linear, 0);
			env.SetDecayParameters(Decay_Pct, 0, 99, 1, Sustain_Level, RampType.Linear, 0);
			env.SetReleaseParameters(Release_Pct, 0, 99, Sustain_Level, 0, RampType.Sine, 0);
			env.SetSustainLevel(Sustain_Level);
		}
	}
}
