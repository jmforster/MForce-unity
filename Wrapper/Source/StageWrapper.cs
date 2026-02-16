namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Sound.Source;

	public class StageWrapper : MUnityComponent
	{
		public ValueSourceWrapper Source;

		public float Percent, Min, Max;

		// Ugh
		private Stage Stage;

		void OnValidate()
		{
			if (Initialized)
			{
				UpdateStage();
			}
		}

		public void InitStage()
		{
			Source.InitSource();
			Stage = new Stage(Source.GetSource(), Percent, Min, Max);

			if (Debugging) Debug.Log("StageWrapper.Init, stage = " + Stage);

			Initialized = true;
		}

		public void UpdateStage()
		{
			Stage.SetPercent(Percent);
			Stage.SetMin(Min);
			Stage.SetMax(Max);
		}

		public Stage GetStage()
		{
			return Stage;
		}
	}
}