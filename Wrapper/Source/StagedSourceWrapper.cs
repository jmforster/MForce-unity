namespace MForce.Unity.Wrapper.Source
{
	using System.Collections.Generic;

	using MForce.Sound.Source;

	public class StagedSourceWrapper : ValueSourceWrapper
	{
		public List<StageWrapper> Stages = new List<StageWrapper>();

		public override void InitSource()
		{
			StagedValueSource source = new StagedValueSource();

			for (int i = 0; i < Stages.Count; i++)
			{
				Stages[i].InitStage();
				source.AddStage(Stages[i].GetStage());
			}

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}
	}
}