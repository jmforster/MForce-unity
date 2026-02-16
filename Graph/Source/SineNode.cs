namespace MForce.Unity.Graph.Source
{
	using System;
	using UnityEngine;

	using MForce.Sound.Source;

	[Serializable]
	public class SineNode : WaveNode
	{
		// Only here vs. in base for sake of appearance
		public bool Normalized;

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			base.InitNode();

			UpdateChildSources();

			Debug.Log("Sine.InitNode, ampl src = " + AmplSrc);

			SineSource source = new SineSource(AmplSrc, FreqSrc, PhaseSrc);

			source.SetName(name);
			source.SetNormalized(Normalized);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			SineSource source = (SineSource) GetSource();

			source.SetNormalized(Normalized);

			Debug.Log("Sine.UpdateNode, freq = " + ((SineSource) Source).GetFrequency() + ", ampl src = " + AmplSrc);
		}
	}
}