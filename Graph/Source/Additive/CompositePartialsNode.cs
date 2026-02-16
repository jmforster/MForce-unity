namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;
	using MForce.Sound.Source.Additive;

	[Serializable]
	[NodeTint("#A0C0F0")]
	public class CompositePartialsNode : MNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public PartialsNode Partial_Sets;

		[Output] public PartialsNode Output;

		protected IPartials Partials;

		public override void InitNode()
		{
			base.InitNode();

			CompositePartials partials = new CompositePartials();

			SetPartials(partials);

			UpdatePartialSets();

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdatePartialSets();
		}

		private void UpdatePartialSets()
		{
			CompositePartials partials = (CompositePartials) GetPartials();

			partials.RemoveAllPartialSets();

			NodePort port = GetPort("Partial_Sets");

			PartialsNode node;

			IPartials partialSet;

			if (port.IsConnected)
			{
				for (int i = 0; i < port.ConnectionCount; i++)
				{
					node = ((PartialsNode) port.GetConnection(i).node);

					if (! node.IsInitialized())
					{
						node.InitNode();
					}

					partialSet = (IPartials) port.GetConnection(i).GetOutputValue();

					Debug.Log("Add partialSet " + ((MComponent) partialSet).GetFullName() + " to composite partials " + partials);

					partials.AddPartialSet(partialSet);
				}
			}
		}

		public override object GetValue(NodePort port)
		{
			return Partials;
		}

		public IPartials GetPartials()
		{
			return Partials;
		}

		public void SetPartials(IPartials partials)
		{
			Partials = partials;
		}
	}
}