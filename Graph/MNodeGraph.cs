namespace MForce.Unity.Graph
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;

	[Serializable, CreateAssetMenu(fileName = "New MF Node Graph", menuName = "MF Node Graph")]
	public class MNodeGraph : NodeGraph
	{
		private MUnityComponent Parent;

		private OutputNode Output_Node;

		public void InitGraph(MUnityComponent parent)
		{
			Debug.Log(this + " - Initialize, node count = " + nodes.Count);

			Parent = parent;

			for (int i = 0; i < nodes.Count; i++)
			{
				Debug.Log("Set node " + nodes[i] + " to false");

				((MNode) nodes[i]).SetInitialized(false);
			}

			for (int i = 0; i < nodes.Count; i++)
			{
				if (nodes[i] is OutputNode)
				{
					Output_Node = (OutputNode) nodes[i];

					// Call init on output node, it will then cascade to all connected nodes
					Output_Node.InitNode();

					Debug.Log("MNG: output node = " + nodes[i]);
				}
				else
				{
					// If a node's output is not connected, call init on it directly (and it will cascade to any connected nodes)
					if (! nodes[i].GetPort("Output").IsConnected)
					{
						Debug.Log("Node " + nodes[i] + " has no output connection, calling init");
						((MNode) nodes[i]).InitNode();
					}
				}
			}
		}

		public bool IsInitialized()
		{
			if (Parent == null) return false;

			return Parent.IsInitialized();
		}

		public ISoundSource GetSoundSource()
		{
			return Output_Node.GetSoundSource();
		}
	}
}