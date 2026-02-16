namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source.Additive;

	[Serializable]
	public class SingleFormantNode : FormantNode
	{
		[Input] public float Frequency;
		[Input] public float Gain;
		[Input] public float Width;
		[Input] public float Power;

		[Output] public FormantNode Output;

		protected ISingleValueSource FreqSrc, GainSrc, WidthSrc, PowerSrc;

		public override void InitNode()
		{
			if (GetPort("Frequency").IsConnected)
			{
				((MNode) GetPort("Frequency").Connection.node).InitNode();
			}

			if (GetPort("Gain").IsConnected)
			{
				((MNode) GetPort("Gain").Connection.node).InitNode();
			}

			if (GetPort("Width").IsConnected)
			{
				((MNode) GetPort("Width").Connection.node).InitNode();
			}

			if (GetPort("Power").IsConnected)
			{
				((MNode) GetPort("Power").Connection.node).InitNode();
			}

			UpdateChildSources();

			Formant formant = new Formant(FreqSrc, GainSrc, WidthSrc, PowerSrc);

			SetFormant(formant);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			Formant formant = (Formant) GetFormant();

			formant.SetFrequency(FreqSrc);
			formant.SetGain(GainSrc);
			formant.SetWidth(WidthSrc);
			formant.SetPower(PowerSrc);

			Debug.Log("Set formant " + formant.GetFullName() + " to f = " + FreqSrc.GetCurrent() + ", g = " + GainSrc.GetCurrent());
		}

		protected virtual void UpdateChildSources()
		{
			if (GetPort("Frequency").IsConnected)
			{
				FreqSrc = (ISingleValueSource) GetPort("Frequency").GetConnection(0).GetOutputValue();
			}
			else
			{
				FreqSrc = new SimpleValueSource(Frequency);
			}

			if (GetPort("Gain").IsConnected)
			{
				GainSrc = (ISingleValueSource) GetPort("Gain").GetConnection(0).GetOutputValue();
			}
			else
			{
				GainSrc = new SimpleValueSource(Gain);
			}

			if (GetPort("Width").IsConnected)
			{
				WidthSrc = (ISingleValueSource) GetPort("Width").GetConnection(0).GetOutputValue();
			}
			else
			{
				WidthSrc = new SimpleValueSource(Width);
			}

			if (GetPort("Power").IsConnected)
			{
				PowerSrc = (ISingleValueSource) GetPort("Power").GetConnection(0).GetOutputValue();
			}
			else
			{
				PowerSrc = new SimpleValueSource(Power);
			}
		}
	}
}
