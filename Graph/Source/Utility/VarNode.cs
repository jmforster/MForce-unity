using System;
using UnityEngine;
using XNode;
using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class VarNode : SourceNode
	{
		[Input] public float Val;
		[Input] public float Var;
		[Input] public float Var_Pct;

		public bool Absolute = true;

		[Output] public SourceNode Output;

		private ISingleValueSource ValSrc, VarSrc, VarPctSrc;

		public override void InitNode()
		{
			Debug.Log("Var - InitNode");

			base.InitNode();

			if (GetPort("Val").IsConnected)
			{
				((MNode) GetPort("Val").Connection.node).InitNode();
			}

			if (GetPort("Var").IsConnected)
			{
				((MNode) GetPort("Var").Connection.node).InitNode();
			}

			if (GetPort("Var_Pct").IsConnected)
			{
				((MNode) GetPort("Var_Pct").Connection.node).InitNode();
			}

			UpdateChildSources();

			VarSource source = new VarSource(ValSrc, VarSrc, VarPctSrc, Absolute);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();
			VarSource source = (VarSource) GetSource();

			source.SetVal(ValSrc);
			source.SetVar(VarSrc);
			source.SetVarPercent(VarPctSrc);
			source.SetAbsolute(Absolute);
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

			if (GetPort("Var").IsConnected)
			{
				VarSrc = (ISingleValueSource) GetPort("Var").GetConnection(0).GetOutputValue();
			}
			else
			{
				VarSrc = new SimpleValueSource(Var);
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