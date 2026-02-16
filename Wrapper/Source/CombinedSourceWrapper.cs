namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class CombinedSourceWrapper : ValueSourceWrapper
	{
		public ValueSourceWrapper Source1;
		public ValueSourceWrapper Source2;

		public CombineOperation Operation;

		public float Gain_Adjustment;

		private ISingleValueSource Src1, Src2;

		public override void InitSource()
		{
			if (Debugging) Debug.Log("CombinedSourceWrapper: Init");

			Source1.InitSource();
			Src1 = Source1.GetSource();

			Source2.InitSource();
			Src2 = Source2.GetSource();

			SetSource(new CombinedSource(Src1, Src2, Operation, Gain_Adjustment));

			((SingleValueSource) GetSource()).SetName(name);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			((CombinedSource) GetSource()).SetOperation(Operation);
		}
	}
}