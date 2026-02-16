namespace MForce.Unity.Graph.Source
{
	using System;
	using XNode;

	using MForce.Sound.Source;

	[Serializable]
	public abstract class EvolutionNode : MNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public ParameterNode Parameters;

		[Output] public EvolutionNode Output;

		protected IWaveEvolution Evolution;

		public override object GetValue(NodePort port)
		{
			return Evolution;
		}
	}
}
