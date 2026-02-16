using System;
using UnityEngine;

using XNode;

using MForce.Base;
using MForce.Sound.Source;
using MForce.Utility;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class StageNode : MNode
	{
		[Input(connectionType = ConnectionType.Override)] public float Value;

		public float Percent, Min, Max;

		[Output] public StageNode Output;

		private ISingleValueSource ValSrc;

		private Stage Stage;

		public override object GetValue(NodePort port)
		{
			return Stage;
		}

		public override void InitNode()
		{
			Debug.Log(this + ", initNode");

			base.InitNode();

			if (GetPort("Value").IsConnected)
			{
				((MNode) GetPort("Value").Connection.node).InitNode();
			}

			UpdateValueSource();

			Stage = new Stage(ValSrc, Percent, Min, Max);

			Debug.Log("Stage, val src = " + ValSrc);

			Stage.SetName(name);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			Debug.Log("Stage - updateNode");

			base.UpdateNode();

			UpdateValueSource();

			Stage.SetPercent(Percent);
			Stage.SetMin(Min);
			Stage.SetMax(Max);
		}

		private void UpdateValueSource()
		{
			if (GetPort("Value").IsConnected)
			{
				ValSrc = (ISingleValueSource) GetPort("Value").GetConnection(0).GetOutputValue();
			}
			else
			{
				ValSrc = new SimpleValueSource(Value);
			}

		}
	}
}