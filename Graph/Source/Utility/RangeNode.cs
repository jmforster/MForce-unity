using System;
using UnityEngine;
using XNode;
using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class RangeNode : SourceNode
	{
		[Input] public float Min;
		[Input] public float Max;
		[Input] public float Var;

		[Output] public SourceNode Output;

		private ISingleValueSource MinSrc, MaxSrc, VarSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Min").IsConnected)
			{
				((MNode) GetPort("Min").Connection.node).InitNode();
			}

			if (GetPort("Max").IsConnected)
			{
				((MNode) GetPort("Max").Connection.node).InitNode();
			}

			if (GetPort("Var").IsConnected)
			{
				((MNode) GetPort("Var").Connection.node).InitNode();
			}

			UpdateChildSources();

			RangeSource source = new RangeSource(MinSrc, MaxSrc, VarSrc);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			if (GetPort("Min").IsConnected)
			{
				((MNode) GetPort("Min").Connection.node).InitNode();
			}

			if (GetPort("Max").IsConnected)
			{
				((MNode) GetPort("Max").Connection.node).InitNode();
			}

			if (GetPort("Var").IsConnected)
			{
				((MNode) GetPort("Var").Connection.node).InitNode();
			}

			UpdateChildSources();

			RangeSource source = (RangeSource) GetSource();

			source.SetMin(MinSrc);
			source.SetMax(MaxSrc);
			source.SetVar(VarSrc);
		}

		private void UpdateChildSources()
		{
			if (GetPort("Min").IsConnected)
			{
				MinSrc = (ISingleValueSource) GetPort("Min").GetConnection(0).GetOutputValue();
			}
			else
			{
				MinSrc = new SimpleValueSource(Min);
			}

			if (GetPort("Max").IsConnected)
			{
				MaxSrc = (ISingleValueSource) GetPort("Max").GetConnection(0).GetOutputValue();
			}
			else
			{
				MaxSrc = new SimpleValueSource(Max);
			}

			if (GetPort("Var").IsConnected)
			{
				VarSrc = (ISingleValueSource) GetPort("Var").GetConnection(0).GetOutputValue();
			}
			else
			{
				VarSrc = new SimpleValueSource(Var);
			}
		}
	}
}