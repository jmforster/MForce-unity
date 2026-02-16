namespace MForce.Unity.Wrapper
{
	using MForce.Base;
	using MForce.Utility;

	public class ParameterMappingWrapper : MUnityComponent
	{
		public string Source_Param_Name, Target_Param_Name;

		public float Multiplier = 1;

		public bool Inverse;

		private ParameterMapping Mapping;

		public void InitMapping()
		{
			if (Inverse)
			{
				Mapping = new ParameterMapping(Source_Param_Name, Target_Param_Name, new NestedFunction(new OneMinusFunction(), new MultiplyFunction(Multiplier)));
			}
			else
			{
				Mapping = new ParameterMapping(Source_Param_Name, Target_Param_Name, new MultiplyFunction(Multiplier));
			}
			Initialized = true;
		}

		private void OnValidate()
		{
			if (Initialized)
			{
				UpdateMapping();
			}
		}

		public void UpdateMapping()
		{
			if (Inverse)
			{
				Mapping.SetFunction(new NestedFunction(new OneMinusFunction(), new MultiplyFunction(Multiplier)));
			}
			else
			{
				Mapping.SetFunction(new MultiplyFunction(Multiplier));
			}
		}

		public ParameterMapping GetMapping()
		{
			return Mapping;
		}
	}
}