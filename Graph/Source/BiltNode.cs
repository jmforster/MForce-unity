namespace MForce.Unity.Graph.Source
{
	using System;
	using UnityEngine;

	using MForce.Sound.Source;

	[Serializable]
	public class BlitNode : WaveNode
	{
		[Output] public SourceNode Output;

		public override void InitNode()
		{
			base.InitNode();

			UpdateChildSources();

			Debug.Log("Blit.InitNode, ampl src = " + AmplSrc);

			BlitSource source = new BlitSource(AmplSrc, FreqSrc, PhaseSrc);

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			BlitSource source = (BlitSource) GetSource();
		}
	}
}