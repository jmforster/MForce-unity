namespace MForce.Unity.Graph
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class RepeaterNode : SourceNode
	{
		[Input] public SourceNode Repeat_Source;

		public float Duration;
		public float Dur_Var_Pct;
		public float Gap;
		public float Gap_Var_Pct;

		[Output] public SourceNode Output;

		private ISingleValueSource RepeatSrc, DurSrc, DurVarSrc, GapSrc, GapVPSrc;

		public override void InitNode()
		{
			if (GetPort("Repeat_Source").IsConnected)
			{
				((MNode) GetPort("Repeat_Source").Connection.node).InitNode();
			}

			UpdateChildSources();

			RepeatingSource source = new RepeatingSource(RepeatSrc, Duration, Dur_Var_Pct, Gap, Gap_Var_Pct);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			RepeatingSource source = (RepeatingSource) GetSource();

			// TODO: Do we want to be able to vary *these* over time?
			source.SetDuration(Duration);
			source.SetDurVarPct(Dur_Var_Pct);
			source.SetGap(Gap);
			source.SetGapVarPct(Gap_Var_Pct);
		}

		protected void UpdateChildSources()
		{
			if (GetPort("Repeat_Source").IsConnected)
			{
				RepeatSrc = (ISingleValueSource) GetPort("Repeat_Source").GetConnection(0).GetOutputValue();
			}
		}
	}
}
 