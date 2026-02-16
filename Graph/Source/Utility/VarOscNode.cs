using System;
using UnityEngine;
using XNode;
using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class VarOscNode : SourceNode
	{
		[Input] public float Val;
		[Input] public float Frequency;
		[Input] public float Var_Pct;

		[Output] public SourceNode Output;

		private ISingleValueSource ValSrc, FreqSrc, VarPctSrc;

		public override void InitNode()
		{
			Debug.Log("Var - InitNode");

			base.InitNode();

			if (GetPort("Val").IsConnected)
			{
				((MNode) GetPort("Val").Connection.node).InitNode();
			}

			if (GetPort("Frequency").IsConnected)
			{
				((MNode) GetPort("Frequency").Connection.node).InitNode();
			}

			if (GetPort("Var_Pct").IsConnected)
			{
				((MNode) GetPort("Var_Pct").Connection.node).InitNode();
			}

			UpdateChildSources();

			VarSource source = new VarSource(ValSrc, new SineSource(SimpleValueSource.ONE, FreqSrc, SimpleValueSource.ZERO), VarPctSrc);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();
			VarSource source = (VarSource) GetSource();

			source.SetVal(ValSrc);
			source.SetVar(new VarSource(ValSrc, new SineSource(SimpleValueSource.ONE, FreqSrc, SimpleValueSource.ZERO), VarPctSrc));
			source.SetVarPercent(VarPctSrc);
		}

		private void UpdateChildSources()
		{
			if (GetPort("Val").IsConnected)
			{
				ValSrc = (ISingleValueSource) GetPort("Val").GetConnection(0).GetOutputValue();
			}
			else
			{
				ValSrc = new SimpleValueSource(Val);
			}

			if (GetPort("Frequency").IsConnected)
			{
				FreqSrc = (ISingleValueSource) GetPort("Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				FreqSrc = new SimpleValueSource(Frequency);
			}

			if (GetPort("Var_Pct").IsConnected)
			{
				VarPctSrc = (ISingleValueSource) GetPort("Var_Pct").GetConnection(0).GetOutputValue();
			}
			else
			{
				VarPctSrc = new SimpleValueSource(Var_Pct);
			}
		}
	}
}