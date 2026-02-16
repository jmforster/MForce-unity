using System;

using UnityEngine;

using XNode;

using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class StagedNode : SourceNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public StageNode Stages;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			Debug.Log("Staged = initNode");

			StagedValueSource source = new StagedValueSource();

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

					Debug.Log("add stage " + stage);
					source.AddStage(stage);
				}
			}

			source.SetName(name);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			StagedValueSource source = (StagedValueSource) GetSource();

			source.RemoveAllStages();

			NodePort inPort = GetPort("Stages");

			if (inPort.IsConnected)
			{
				Stage stage;

				for (int i = 0; i < inPort.ConnectionCount; i++)
				{
					stage = (Stage) inPort.GetConnection(i).GetOutputValue();

					source.AddStage(stage);
				}
			}
		}
	}
}