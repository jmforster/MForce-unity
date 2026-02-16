namespace MForce.Unity.Graph
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;

	[Serializable]
	[NodeTint("#90B090")]
	public abstract class SourceNode : InputNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public ParameterNode Parameters;

		protected ISingleValueSource Source;

		public override object GetValue(NodePort port)
		{
			return Source;
		}

		protected void SetSource(ISingleValueSource source)
		{
			if (Debugging) Debug.Log(this + " - set source = " + source);

			Source = source;

			((MComponent) source).SetName(name);

			UpdateParameters();
		}

		public ISingleValueSource GetSource()
		{
			return Source;
		}

		public override void InitNode()
		{
			base.InitNode();
		}

		public override void UpdateNode()
		{
			base.UpdateNode();
			UpdateParameters();
		}

		private void UpdateParameters()
		{
			((ValueSource) Source).RemoveAllParameterMappings();

			NodePort paramPort = GetPort("Parameters");

			MNode paramNode;

			ParameterMapping mapping;

			if (paramPort.IsConnected)
			{
				for (int i = 0; i < paramPort.ConnectionCount; i++)
				{
					paramNode = ((MNode) paramPort.GetConnection(i).node);

					if (!paramNode.IsInitialized())
					{
						paramNode.InitNode();
					}

					mapping = (ParameterMapping) paramPort.GetConnection(i).GetOutputValue();

					((ValueSource) Source).AddParameterMapping(mapping);
				}
			}
		}
	}
}