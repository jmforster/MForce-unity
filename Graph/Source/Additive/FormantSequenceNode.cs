namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using System.Collections.Generic;
	using UnityEngine;
	using Sirenix.OdinInspector;

	using MForce.Sound.Source;
	using MForce.Sound.Source.Additive;

	using MForce.Unity.Graph.Envelope;

	[Serializable]
	[NodeWidth(840)]
	[NodeTint("#B08080")]
	public class FormantSequenceNode : FormantNode
	{
		[Input] public EnvelopeNode Stages;

		[TableList]
		public List<MultiFormantSettings> Settings = new List<MultiFormantSettings>()
		{
			new MultiFormantSettings(0, 1, 300, 1, 0, 0.5f, 400, 1, 0, 0.2f, 700, 1.5f, 0, 0.1f, 1200, 2, 0, 0.05f, 1600, 2),
			new MultiFormantSettings(0, 1, 300, 1, 0, 0.5f, 400, 1, 0, 0.2f, 700, 1.5f, 0, 0.1f, 1200, 2, 0, 0.05f, 1600, 2),
			new MultiFormantSettings(0, 1, 300, 1, 0, 0.5f, 400, 1, 0, 0.2f, 700, 1.5f, 0, 0.1f, 1200, 2, 0, 0.05f, 1600, 2),
			new MultiFormantSettings(0, 1, 300, 1, 0, 0.5f, 400, 1, 0, 0.2f, 700, 1.5f, 0, 0.1f, 1200, 2, 0, 0.05f, 1600, 2),
			new MultiFormantSettings(0, 1, 300, 1, 0, 0.5f, 400, 1, 0, 0.2f, 700, 1.5f, 0, 0.1f, 1200, 2, 0, 0.05f, 1600, 2)
		};

		[Output] public FormantNode Output;

		public override void InitNode()
		{
			FormantSequence formantSeq = new FormantSequence();

			SetFormant(formantSeq);

			SetInitialized(true);

			UpdateNode();
		}

		public override void UpdateNode()
		{
			if (GetPort("Stages").IsConnected)
			{
				((MNode) GetPort("Stages").Connection.node).InitNode();

				StagedValueSource stages = (StagedValueSource) GetPort("Stages").GetConnection(0).GetOutputValue();

				List<IFormant> specList = new List<IFormant>();

				MultiFormantSettings s;

				FormantSpectrum formantSpec;

				for (int i = 0; i < Settings.Count; i++)
				{
					formantSpec = new FormantSpectrum();

					s = Settings[i];

					formantSpec.AddFormant(new FixedFormant(s.F1, s.G1, s.W1, s.P1));
					formantSpec.AddFormant(new FixedFormant(s.F2, s.G2, s.W2, s.P2));
					formantSpec.AddFormant(new FixedFormant(s.F3, s.G3, s.W3, s.P3));
					if (s.G4 > 0) formantSpec.AddFormant(new FixedFormant(s.F4, s.G4, s.W4, s.P4));
					if (s.G5 > 0) formantSpec.AddFormant(new FixedFormant(s.F5, s.G5, s.W5, s.P5));

					specList.Add(formantSpec);
				}

				FormantSequence formantSeq = (FormantSequence) GetFormant();

				formantSeq.Init(specList, stages);
			}
		}
	}

	[Serializable]
	public class MultiFormantSettings
	{
		public MultiFormantSettings(
			float f1, float g1, float w1, float p1,
			float f2, float g2, float w2, float p2,
			float f3, float g3, float w3, float p3,
			float f4, float g4, float w4, float p4,
			float f5, float g5, float w5, float p5)
		{
			F1 = f1;
			G1 = g1;
			W1 = w1;
			P1 = p1;

			F2 = f2;
			G2 = g2;
			W2 = w2;
			P2 = p2;

			F3 = f3;
			G3 = g3;
			W3 = w3;
			P3 = p3;

			F4 = f4;
			G4 = g4;
			W4 = w4;
			P4 = p4;

			F5 = f5;
			G5 = g5;
			W5 = w5;
			P5 = p5;
		}

		[TableColumnWidth(20)]
		public float F1, G1, W1, P1, F2, G2, W2, P2, F3, G3, W3, P3, F4, G4, W4, P4, F5, G5, W5, P5;
	}
}

