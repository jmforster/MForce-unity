namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;
	using MForce.Base;
	using MForce.Sound.Source;

	public class WhiteNoiseSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Boost_Source;
		public ValueSourceWrapper Density_Source;
		public ValueSourceWrapper Continuity_Source;

		[Header("Settings")]
		public float Boost;
		public float Density = 1;
		public float Continuity;

		private ISingleValueSource BoostSrc, DensSrc, ContSrc;

		public override void InitSource()
		{
			// Debug.Log("WNSW: Init");

			// Boost
			if (Boost_Source != null)
			{
				Boost_Source.InitSource();
				BoostSrc = Boost_Source.GetSource();
			}
			else
			{
				BoostSrc = new SimpleValueSource(Boost);
			}

			// Density
			if (Density_Source != null)
			{
				Density_Source.InitSource();
				DensSrc = Density_Source.GetSource();
			}
			else
			{
				DensSrc = new SimpleValueSource(Density);
			}

			// Continuity
			if (Continuity_Source != null)
			{
				Continuity_Source.InitSource();
				ContSrc = Continuity_Source.GetSource();
			}
			else
			{
				ContSrc = new SimpleValueSource(Continuity);
			}

			WhiteNoiseSource source = new WhiteNoiseSource(SimpleValueSource.ONE, BoostSrc, DensSrc, ContSrc);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			// Boost
			if (Boost_Source == null)
			{
				((SimpleValueSource) BoostSrc).SetValue(Boost);
			}

			// Density
			if (Density_Source == null)
			{
				((SimpleValueSource) DensSrc).SetValue(Density);
			}

			// Continuity
			if (Continuity_Source == null)
			{
				((SimpleValueSource) ContSrc).SetValue(Continuity);
			}
		}
	}

}