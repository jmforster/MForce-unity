namespace MForce.Unity.Wrapper.Source
{
	using System.Collections.Generic;

	using MForce.Sound.Source;

	public class MultiSourceWrapper : ValueSourceWrapper
	{
		public List<ValueSourceWrapper> Sources = new List<ValueSourceWrapper>();
		public List<float> Weights = new List<float>();

		public bool Scaled;

		public override void InitSource()
		{

			MultiSource source = new MultiSource(Scaled);

			for (int i = 0; i < Sources.Count; i++)
			{
				Sources[i].InitSource();
				source.AddSource(Sources[i].GetSource(), Weights[i]);
			}

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			for (int i = 0; i < Weights.Count; i++)
			{
				((MultiSource) GetSource()).SetWeight(i, Weights[i]);
			}

			((MultiSource) GetSource()).SetScaled(Scaled);
		}
	}
}