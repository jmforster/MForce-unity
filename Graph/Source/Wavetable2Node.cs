namespace MForce.Unity.Graph.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;
	using MForce.Unity.Audio;

	public class Wavetable2Node : WaveNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public SourceNode Input_Source;

		public int Sample_Count;
		public int Advance_Count;
		public int Advance_Dec;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Input_Source").IsConnected)
			{
				((MNode) GetPort("Input_Source").Connection.node).InitNode();
			}

			Wavetable2Source source = new Wavetable2Source();

			SetSource(source);

			UpdateNode();

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			Wavetable2Source source = (Wavetable2Source) GetSource();

			source.UpdateSettings(AmplSrc, FreqSrc, InputSrc, Sample_Count, Advance_Count, Advance_Dec);
		}

		protected override void UpdateChildSources()
		{
			base.UpdateChildSources();

			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}
		}
	}
}
