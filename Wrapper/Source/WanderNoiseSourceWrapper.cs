namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class WanderNoiseSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Speed_Source;
		public ValueSourceWrapper Delta_Speed_Source;
		public ValueSourceWrapper Slope_Limit_Source;

		[Header("Settings")]
		public float Speed;
		public float Delta_Speed;
		public float Slope_Limit;

		private ISingleValueSource SpeedSrc, DSSrc, SLSrc;

		public override void InitSource()
		{
			// Debug.Log("WNSW: Init");

			// Speed
			if (Speed_Source != null)
			{
				Speed_Source.InitSource();
				SpeedSrc = Speed_Source.GetSource();
			}
			else
			{
				SpeedSrc = new SimpleValueSource(Speed);
			}

			// Delta Speed
			if (Delta_Speed_Source != null)
			{
				Delta_Speed_Source.InitSource();
				DSSrc = Delta_Speed_Source.GetSource();
			}
			else
			{
				DSSrc = new SimpleValueSource(Delta_Speed);
			}

			// Slope Limit
			if (Slope_Limit_Source != null)
			{
				Slope_Limit_Source.InitSource();
				SLSrc = Slope_Limit_Source.GetSource();
			}
			else
			{
				SLSrc = new SimpleValueSource(Slope_Limit);
			}

			WanderNoiseSource source = new WanderNoiseSource(SimpleValueSource.ONE, SpeedSrc, DSSrc, SLSrc);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			// Speed
			if (Speed_Source == null)
			{
				((SimpleValueSource) SpeedSrc).SetValue(Speed);
			}

			// Delta Speed
			if (Delta_Speed_Source == null)
			{
				((SimpleValueSource) DSSrc).SetValue(Delta_Speed);
			}

			// Slope Limit
			if (Slope_Limit_Source == null)
			{
				((SimpleValueSource) SLSrc).SetValue(Slope_Limit);
			}
		}
	}

}