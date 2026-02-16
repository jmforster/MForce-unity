namespace MForce.Unity.Graph
{
	using System;
	using System.Collections.Generic;
	using UnityEngine;
	using XNode;

	using MForce.Base;

	[Serializable]
	[NodeTint("#B0B0B0")]
	[NodeWidth(160)]
	public abstract class MNode : Node // , IDebugListener
	{
		public MComponent Component;
		protected IDebugListener DebugListener;

		protected bool Debugging = false;
		protected bool Initialized;

		protected List<MNode> Dependent_Nodes;

		public override void OnCreateConnection(NodePort from, NodePort to)
		{
			base.OnCreateConnection(from, to);
			UpdateNode();
		}

		public override void OnRemoveConnection(NodePort port)
		{
			base.OnRemoveConnection(port);
			UpdateNode();
		}

		protected override void Init()
		{
			base.Init();

			if (!Initialized)
			{
				InitNode();
			}
		}

		void OnValidate()
		{
			// Gross
			if ((graph is MNodeGraph && ((MNodeGraph) graph).IsInitialized()) ||
				(graph is InstrumentGraph && ((InstrumentGraph) graph).IsInitialized()))
			{
				if (!Initialized)
				{
					InitNode();
				}
				Debug.Log(")> Call updateNode");
				UpdateNode();
			}
		}

		public virtual void InitNode()
		{
		}

		public virtual void UpdateNode()
		{
		}

		public void SetInitialized(bool initialized)
		{
			Initialized = initialized;
		}

		public bool IsInitialized()
		{
			return Initialized;
		}

		public virtual void DrawData() { }
	}
}