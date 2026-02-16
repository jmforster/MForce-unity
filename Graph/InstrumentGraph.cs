namespace MForce.Unity.Graph
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;

	[Serializable, CreateAssetMenu(fileName = "New Instrument Graph", menuName = "Instrument Graph")]
	public class InstrumentGraph : NodeGraph
	{
		private MUnityComponent Parent;

		private InstrumentNode InstNode;

		public void InitGraph(MUnityComponent parent)
		{
			// Debug.Log(this + " - Initialize, node count = " + nodes.Count);

			Parent = parent;

			for (int i = 0; i < nodes.Count; i++)
			{
				((MNode) nodes[i]).SetInitialized(false);
			}

			// Find the InstrumentNode
			for (int i = 0; i < nodes.Count; i++)
			{
				if (nodes[i] is InstrumentNode)
				{
					InstNode = (InstrumentNode) nodes[i];

					break;
				}
			}

			if (InstNode == null)
			{
				throw new EntryPointNotFoundException("No InstrumentNode found in graph " + this + ", check graph");
			}

			// Call init on instrument node, it will then cascade to all connected nodes
			InstNode.InitNode();

			// Debug.Log("IGW.InitGraph - InstNode = " + InstNode);
		}

		public bool IsInitialized()
		{
			if (Parent == null) return false;

			return Parent.IsInitialized();
		}

		public IMonoInstrument GetInstrument()
		{
			return InstNode.GetInstrument();
		}
	}
}