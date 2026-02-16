namespace MForce.Unity.Graph
{
	using XNode;

	using MForce.Base;
	using MForce.Sound;

	using UnityEngine;

	[NodeTint("#B090B0")]
	public class OutputNode : MNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override)] public SourceNode Input;

		public override void InitNode()
		{
			base.InitNode();

			NodePort inPort = GetPort("Input");

			if (inPort.IsConnected)
			{
				MNode node = (MNode) inPort.Connection.node;

				node.InitNode();
			}
		}

		public ISoundSource GetSoundSource()
		{
			NodePort inPort = GetPort("Input");

			if (inPort.IsConnected)
			{
				object val = inPort.GetInputValue();

				if (val is ISingleValueSource)
				{
					return new SimpleSoundSource((ISingleValueSource) val);
				}

				return (ISoundSource) val;
			}

			return null;
		}
	}
}