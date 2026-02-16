namespace MForce.Unity.Graph.Source
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class SegmentNode : SourceNode
	{
		[Input] public float Amplitude;
		[Input] public float Smoothness;
		[Input] public float Width_Var_Pct;
		[Input] public float Val_Var_Pct;
		[Input] public float Gap;
		[Input] public float Gap_Var_Pct;

		[Space]
		public string Segment_Values;
		public int Repeats;

		[Space]
		public bool One_Shot;

		[Output] public SourceNode Output;

		private ISingleValueSource AmplSrc, SmoothSrc, WVSrc, VVSrc, GapSrc, GVSrc;

		private float[] SegVals;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			if (GetPort("Smoothness").IsConnected)
			{
				((MNode) GetPort("Smoothness").Connection.node).InitNode();
			}

			if (GetPort("Width_Var_Pct").IsConnected)
			{
				((MNode) GetPort("Width_Var_Pct").Connection.node).InitNode();
			}

			if (GetPort("Val_Var_Pct").IsConnected)
			{
				((MNode) GetPort("Val_Var_Pct").Connection.node).InitNode();
			}

			if (GetPort("Gap").IsConnected)
			{
				((MNode) GetPort("Gap").Connection.node).InitNode();
			}

			if (GetPort("Gap_Var_Pct").IsConnected)
			{
				((MNode) GetPort("Gap_Var_Pct").Connection.node).InitNode();
			}

			ParseSegValString();

			UpdateChildSources();

			SegmentSource source = new SegmentSource(SegVals, AmplSrc, SmoothSrc, WVSrc, VVSrc, GapSrc, GVSrc, One_Shot);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			SegmentSource source = (SegmentSource) GetSource();

			ParseSegValString();

			source.SetValues(SegVals);

			source.SetAmplitude(AmplSrc);
			source.SetSmoothness(SmoothSrc);
			source.SetWidthVarPct(WVSrc);
			source.SetValVarPct(VVSrc);
			source.SetGap(GapSrc);
			source.SetGapVarPct(GVSrc);

			source.SetOneShot(One_Shot);
		}

		protected void UpdateChildSources()
		{
			if (GetPort("Amplitude").IsConnected)
			{
				AmplSrc = (ISingleValueSource) GetPort("Amplitude").GetConnection(0).GetOutputValue();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude);
			}

			if (GetPort("Smoothness").IsConnected)
			{
				SmoothSrc = (ISingleValueSource) GetPort("Smoothness").GetConnection(0).GetOutputValue();
			}
			else
			{
				SmoothSrc = new SimpleValueSource(Smoothness);
			}

			if (GetPort("Width_Var_Pct").IsConnected)
			{
				WVSrc = (ISingleValueSource) GetPort("Width_Var_Pct").GetConnection(0).GetOutputValue();
			}
			else
			{
				WVSrc = new SimpleValueSource(Width_Var_Pct);
			}

			if (GetPort("Val_Var_Pct").IsConnected)
			{
				VVSrc = (ISingleValueSource) GetPort("Val_Var_Pct").GetConnection(0).GetOutputValue();
			}
			else
			{
				VVSrc = new SimpleValueSource(Val_Var_Pct);
			}

			if (GetPort("Gap").IsConnected)
			{
				GapSrc = (ISingleValueSource) GetPort("Gap").GetConnection(0).GetOutputValue();
			}
			else
			{
				GapSrc = new SimpleValueSource(Gap);
			}

			if (GetPort("Gap_Var_Pct").IsConnected)
			{
				GVSrc = (ISingleValueSource) GetPort("Gap_Var_Pct").GetConnection(0).GetOutputValue();
			}
			else
			{
				GVSrc = new SimpleValueSource(Gap_Var_Pct);
			}
		}

		private void ParseSegValString()
		{
			if (Segment_Values != "")
			{
				SegVals = Array.ConvertAll(Segment_Values.Split(','), float.Parse);

				if (Repeats > 1)
				{
					float[] segVals = SegVals;
					SegVals = new float[segVals.Length * Repeats];

					for (int i = 0; i < Repeats; i++)
					{
						Array.Copy(segVals, 0, SegVals, i * segVals.Length, segVals.Length);
					}
				}
			}
		}
	}
}