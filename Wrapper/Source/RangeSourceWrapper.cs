namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class RangeSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Min_Source;
		public ValueSourceWrapper Max_Source;
		public ValueSourceWrapper Var_Source;

		[Header("Settings")]
		public float Min;
		public float Max;

		private ISingleValueSource MinSrc, MaxSrc, VarSrc;

		public override void InitSource()
		{
			// Debug.Log("RVSW: Init");
			// Min
			if (Min_Source != null)
			{
				Min_Source.InitSource();
				MinSrc = Min_Source.GetSource();
			}
			else
			{
				MinSrc = new SimpleValueSource(Min);
			}

			// Max
			if (Max_Source != null)
			{
				Max_Source.InitSource();
				MaxSrc = Max_Source.GetSource();
			}
			else
			{
				MaxSrc = new SimpleValueSource(Max);
			}

			// Var - source should always be specified, but don't fail if not, just return MIN
			if (Var_Source != null)
			{
				Var_Source.InitSource();
				VarSrc = Var_Source.GetSource();
			}
			else
			{
				VarSrc = new SimpleValueSource(0);
			}

			RangeSource source = new RangeSource(MinSrc, MaxSrc, VarSrc);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			// Min
			if (Min_Source == null)
			{
				((SimpleValueSource) MinSrc).SetValue(Min);
			}

			// Max
			if (Max_Source == null)
			{
				((SimpleValueSource) MaxSrc).SetValue(Max);
			}
		}
	}
}