using System;

using UnityEngine;

using XNode;

using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class RefNode : SourceNode
	{
		[Input (backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint=TypeConstraint.Inherited)] public SourceNode Input;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			base.InitNode();

			NodePort inPort = GetPort("Input");

			if (inPort.IsConnected)
			{
				MNode inputNode = ((MNode) inPort.Connection.node);

				if (!inputNode.IsInitialized())
				{
					Debug.Log("***************** Ref - call initNode on " + inputNode);
					inputNode.InitNode();
				}

				ISingleValueSource inputSrc = (ISingleValueSource) inPort.GetInputValue();

				RefSource refSrc = new RefSource(inputSrc);

				SetSource(refSrc);
			}

			Initialized = true;
		}

		public override void UpdateNode()
		{
			Debug.Log("Ref - updateNode");

			base.UpdateNode();

			NodePort inPort = GetPort("Input");

			if (inPort.IsConnected)
			{
				ISingleValueSource inputSrc = (ISingleValueSource) inPort.GetInputValue();

				RefSource refSrc = new RefSource(inputSrc);

				SetSource(refSrc);
			}
		}
	}
}
