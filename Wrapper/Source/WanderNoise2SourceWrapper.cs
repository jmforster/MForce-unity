namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class WanderNoise2SourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Min_Speed_Source;
		public ValueSourceWrapper Max_Speed_Source;
		public ValueSourceWrapper Reverse_Prob_Source;
		public ValueSourceWrapper Retrace_Prob_Source;
		public ValueSourceWrapper Retrace_Pct_Source;

		[Header("Settings")]
		public float Min_Speed;
		public float Max_Speed;
		public float Reverse_Prob;
		public float Retrace_Prob;
		public float Retrace_Pct;

		private ISingleValueSource MinSrc, MaxSrc, RVSrc, RTSrc, RTPSrc;

		public override void InitSource()
		{
			// Debug.Log("WNSW: Init");

			// Min Speed
			if (Min_Speed_Source != null)
			{
				Min_Speed_Source.InitSource();
				MinSrc = Min_Speed_Source.GetSource();
			}
			else
			{
				MinSrc = new SimpleValueSource(Min_Speed);
			}

			// Max Speed
			if (Max_Speed_Source != null)
			{
				Max_Speed_Source.InitSource();
				MaxSrc = Max_Speed_Source.GetSource();
			}
			else
			{
				MaxSrc = new SimpleValueSource(Max_Speed);
			}

			// Reverse probability
			if (Reverse_Prob_Source != null)
			{
				Reverse_Prob_Source.InitSource();
				RVSrc = Reverse_Prob_Source.GetSource();
			}
			else
			{
				RVSrc = new SimpleValueSource(Reverse_Prob);
			}

			// Retrace probability
			if (Retrace_Prob_Source != null)
			{
				Retrace_Prob_Source.InitSource();
				RTSrc = Retrace_Prob_Source.GetSource();
			}
			else
			{
				RTSrc = new SimpleValueSource(Retrace_Prob);
			}

			// Retrace pct
			if (Retrace_Pct_Source != null)
			{
				Retrace_Pct_Source.InitSource();
				RTPSrc = Retrace_Pct_Source.GetSource();
			}
			else
			{
				RTPSrc = new SimpleValueSource(Retrace_Pct);
			}

			WanderNoise2Source source = new WanderNoise2Source(SimpleValueSource.ONE, MinSrc, MaxSrc, RVSrc, RTSrc, RTPSrc);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			// Min Speed
			if (Min_Speed_Source == null)
			{
				((SimpleValueSource) MinSrc).SetValue(Min_Speed);
			}

			// Max Speed
			if (Max_Speed_Source == null)
			{
				((SimpleValueSource) MaxSrc).SetValue(Max_Speed);
			}

			// Reverse probability
			if (Reverse_Prob_Source == null)
			{
				((SimpleValueSource) RVSrc).SetValue(Reverse_Prob);
			}

			// Retrace probability
			if (Retrace_Prob_Source == null)
			{
				((SimpleValueSource) RTSrc).SetValue(Retrace_Prob);
			}

			// Retrace pct
			if (Retrace_Pct_Source == null)
			{
				((SimpleValueSource) RTPSrc).SetValue(Retrace_Pct);
			}
		}
	}

}