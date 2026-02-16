namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source.Additive;

	[Serializable]
	[NodeWidth(360), NodeTint("#9090C0")]
	public class BandSpectrumNode : FormantNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public ParameterNode Parameters;

		[Input] public float Start_Frequency;
		[Input] public float Frequency_Increment;

		public string Gain_Values;

		[Output] public FormantNode Output;

		protected float[] GainVals;

		protected ISingleValueSource SFSrc, FISrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Start_Frequency").IsConnected)
			{
				((MNode) GetPort("Start_Frequency").Connection.node).InitNode();
			}

			if (GetPort("Frequency_Increment").IsConnected)
			{
				((MNode) GetPort("Frequency_Increment").Connection.node).InitNode();
			}

			UpdateChildSources();

			ParseGainValues();

			BandSpectrum spectrum = new BandSpectrum();
			spectrum.Init(SFSrc, FISrc, GainVals);

			SetFormant(spectrum);

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			ParseGainValues();

			BandSpectrum spectrum = (BandSpectrum) GetFormant();

			spectrum.SetStartFrequency(SFSrc);
			spectrum.SetFrequencyIncrement(FISrc);
			spectrum.SetGainValues(GainVals);
		}

		protected void UpdateChildSources()
		{
			if (GetPort("Start_Frequency").IsConnected)
			{
				SFSrc = (ISingleValueSource) GetPort("Start_Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				SFSrc = new SimpleValueSource(Start_Frequency);
			}

			if (GetPort("Frequency_Increment").IsConnected)
			{
				FISrc = (ISingleValueSource) GetPort("Frequency_Increment").GetConnection(0).GetOutputValue();
			}
			else
			{
				FISrc = new SimpleValueSource(Frequency_Increment);
			}
		}

		protected void ParseGainValues()
		{
			if (Gain_Values != "")
			{
				GainVals = Array.ConvertAll(Gain_Values.Split(','), float.Parse);
			}
		}
	}
}