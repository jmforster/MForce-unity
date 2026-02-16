namespace MForce.Unity.Graph.Envelope
{
	using System;
	using System.Collections.Generic;

	using Sirenix.OdinInspector;

	using MForce.Sound.Envelope;
	using MForce.Utility;

	[Serializable]
	[NodeWidth(480)]
	[NodeTint("#B0B080")]
	public class EnvelopeNode : SourceNode
	{
		[TableList]
		public List<EnvelopeSettings> Settings = new List<EnvelopeSettings>()
		{
			new EnvelopeSettings("Attack", 0.3f, 0.1f, 0.6f, 0, 1, 0, 0, 0),
			new EnvelopeSettings("Decay", 0.1f, 0.05f, 0.1f, 1, 0.7f, 0, 0, 0),
			new EnvelopeSettings("Sustain", 0, 0, 0, 0.7f, 0.7f, 0, 0, 0),
			new EnvelopeSettings("Release", 0.1f, 0.01f, 0.1f, 0.7f, 0, 3, 0, 0),
		};

		[PropertySpace]

		[Output] public SourceNode Output;

		public override void InitNode()
		{
			MEnvelope src = new MEnvelope();
			SetSource(src);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			MEnvelope src = (MEnvelope) GetSource();

			src.RemoveAllStages();

			EnvelopeSettings s;

			for (int i = 0; i < Settings.Count; i++)
			{
				s = Settings[i];
				src.AddStage(s.Name, s.Pct, s.Min, s.Max, s.Start, s.End, (RampType) s.Shape, s.Power, s.Hold);
			}
		}
	}

	[Serializable]
	public class EnvelopeSettings
	{
		public EnvelopeSettings(string name, float pct, float min, float max, float start, float end, int shape, float power, float hold)
		{
			Name = name;
			Pct = pct;
			Min = min;
			Max = max;
			Start = start;
			End = end;
			Shape = shape;
			Power = power;
			Hold = hold;
		}

		[TableColumnWidth(36)]
		public string Name;

		[TableColumnWidth(12)]
		public float Pct, Min, Max, Start, End;

		[TableColumnWidth(12)]
		public int Shape;

		[TableColumnWidth(12)]
		public float Power;

		[TableColumnWidth(12)]
		public float Hold;
	}
}

