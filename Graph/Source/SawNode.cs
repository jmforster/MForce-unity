namespace MForce.Unity.Graph.Source
{
	using System;

	using MForce.Sound.Source;

	[Serializable]
	public class SawNode : WaveNode
	{
		public bool Normalized;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			base.InitNode();

			UpdateChildSources();

			SawSource source = new SawSource(AmplSrc, FreqSrc, PhaseSrc);

			source.SetName(name);
			source.SetNormalized(Normalized);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			SawSource source = (SawSource) GetSource();

			source.SetNormalized(Normalized);
		}
	}
}
