namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source.Additive;

	[Serializable]
	public class AdditiveNode : WaveNode
	{
		[Input] public PartialsNode Partials;

		[Input] public FormantNode Formant;

		[Input] public float Formant_Weight;

		[Output] public SourceNode Output;

		protected ISingleValueSource FWSrc;

		public override void InitNode()
		{
			Debug.Log(this + ": InitNode");

			base.InitNode();

			if (GetPort("Partials").IsConnected)
			{
				Debug.Log("~~~ conn = " + GetPort("Partials").Connection);
				Debug.Log("~~~ conn.node = " + GetPort("Partials").Connection.node);
				((MNode) GetPort("Partials").Connection.node).InitNode();
			}

			if (GetPort("Formant").IsConnected)
			{
				((MNode) GetPort("Formant").Connection.node).InitNode();
			}

			if (GetPort("Formant_Weight").IsConnected)
			{
				((MNode) GetPort("Formant_Weight").Connection.node).InitNode();
			}

			UpdateChildSources();

			AdditiveSource source = new AdditiveSource(AmplSrc, FreqSrc, PhaseSrc);

			if (GetPort("Partials").IsConnected)
			{
				source.SetPartials((IPartials) GetPort("Partials").GetConnection(0).GetOutputValue());
			}

			if (GetPort("Formant").IsConnected)
			{
				IFormant formant = (IFormant) GetPort("Formant").GetConnection(0).GetOutputValue();
				Debug.Log("Set formant " + formant + " to additive source " + source);
				source.SetFormant(formant, FWSrc);
			}

			Debug.Log(this + ": source = " + source);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			AdditiveSource source = (AdditiveSource) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetFrequency(FreqSrc);
			source.SetPhase(PhaseSrc);

			if (GetPort("Partials").IsConnected)
			{
				source.SetPartials((IPartials) GetPort("Partials").GetConnection(0).GetOutputValue());
			}

			if (GetPort("Formant").IsConnected)
			{
				IFormant formant = (IFormant) GetPort("Formant").GetConnection(0).GetOutputValue();
				Debug.Log("Set formant " + formant + " to additive source " + source);
				source.SetFormant(formant, FWSrc);
			}
		}

		protected override void UpdateChildSources()
		{
			base.UpdateChildSources();

			if (GetPort("Formant_Weight").IsConnected)
			{
				FWSrc = (ISingleValueSource) GetPort("Formant_Weight").GetConnection(0).GetOutputValue();
			}
			else
			{
				FWSrc = new SimpleValueSource(Formant_Weight);
			}
		}
	}
}