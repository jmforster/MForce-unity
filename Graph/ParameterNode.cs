namespace MForce.Unity.Graph
{
	using XNode;

	using MForce.Base;
	using MForce.Utility;
	using MForce.Sound;

	[NodeWidth(200)]
	[NodeTint("#909090")]
	public class ParameterNode : MNode
	{
		public string Source_Name = "Frequency", Target_Name = "Frequency";

		public float Multiplier = 1;

		public bool Inverse;

		private ParameterMapping Mapping;

		[Output] public ParameterNode Output;

		public override object GetValue(NodePort port)
		{
			return Mapping;
		}

		public override void InitNode()
		{
			base.InitNode();

			if (Inverse)
			{
				Mapping = new ParameterMapping(Source_Name, Target_Name, new NestedFunction(new OneMinusFunction(), new MultiplyFunction(Multiplier)));
			}
			else
			{
				Mapping = new ParameterMapping(Source_Name, Target_Name, new MultiplyFunction(Multiplier));
			}
			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			if (Inverse)
			{
				Mapping.SetFunction(new NestedFunction(new OneMinusFunction(), new MultiplyFunction(Multiplier)));
			}
			else
			{
				Mapping.SetFunction(new MultiplyFunction(Multiplier));
			}
		}
	}
}