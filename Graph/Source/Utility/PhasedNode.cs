using System;

using UnityEngine;

using XNode;

using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class PhasedNode : SourceNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public StageNode Stages;

		[Input] public float Amplitude;

		public float Overlap;

		[Output] public SourceNode Output;

		private ISingleValueSource AmplSrc;

		public override void InitNode()
		{
			Debug.Log("Phased = initNode");

			if (GetPort("Amplitude").IsConnected)
			{
				((MNode) GetPort("Amplitude").Connection.node).InitNode();
			}

			UpdateChildSources();

			PhasedValueSource source = new PhasedValueSource(AmplSrc, Overlap);

			NodePort inPort = GetPort("Stages");

			Debug.Log("inPort = " + inPort + ", isConn = " + inPort.IsConnected);

			if (inPort.IsConnected)
			{
				MNode node;
				Stage stage;

				for (int i = 0; i < inPort.ConnectionCount; i++)
				{
					Debug.Log("stage " + i);
					node = (MNode) inPort.GetConnection(i).node;
					Debug.Log("node = " + node + ", initi'ed = " + node.IsInitialized());

					if (!node.IsInitialized())
					{
						node.InitNode();
					}

					stage = (Stage) inPort.GetConnection(i).GetOutputValue();

					Debug.Log("********************************* add stage " + stage);
					source.AddStage(stage);
				}
			}

			source.SetName(name);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			Debug.Log("Staged - updateNode");

			base.UpdateNode();

			PhasedValueSource source = (PhasedValueSource) GetSource();

			source.RemoveAllStages();

			NodePort inPort = GetPort("Stages");

			if (inPort.IsConnected)
			{
				Stage stage;

				for (int i = 0; i < inPort.ConnectionCount; i++)
				{
					stage = (Stage) inPort.GetConnection(i).GetOutputValue();

					source.AddStage(stage);

					Debug.Log("Staged, stage " + i + " = " + stage);
				}
			}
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
		}


	}
}