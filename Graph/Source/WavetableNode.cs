namespace MForce.Unity.Graph.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;
	using MForce.Unity.Audio;

	public class WavetableNode : WaveNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public SourceNode Input_Source;
		public string Input_File;
		public int Wave_Type;

		[Input] public SourceNode Speed_Factor;

		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Inherited)] public EvolutionNode Wave_Evolution;

		// public float FreqAdj = 0; // testing

		public float Sample_Length;

		public bool Interpolation;

		protected float[] Table_Data;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc, SFSrc;

		private IWaveEvolution Evolution;

		public override void InitNode()
		{
			base.InitNode();

			if (Wave_Type == 0)
			{
				if (GetPort("Input_Source").IsConnected)
				{
					((MNode) GetPort("Input_Source").Connection.node).InitNode();
				}
				else if (!Input_File.Trim().Equals(""))
				{
					LoadWaveData();
				}
			}

			if (GetPort("Speed_Factor").IsConnected)
			{
				((MNode) GetPort("Speed_Factor").Connection.node).InitNode();
			}

			if (GetPort("Wave_Evolution").IsConnected)
			{
				((MNode) GetPort("Wave_Evolution").Connection.node).InitNode();
			}

			UpdateChildSources();

			WavetableSource source = new WavetableSource(AmplSrc, FreqSrc, PhaseSrc);

			SetSource(source);

			UpdateNode();

			Initialized = true;
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			WavetableSource source = (WavetableSource) GetSource();

			source.SetAmplitude(AmplSrc);
			source.SetFrequency(FreqSrc);
			source.SetPhase(PhaseSrc);

			if (Wave_Type != 0)
			{
				source.SetWavetable(Wave_Type);
			}
			else
			{
				source.SetInputSource(InputSrc, Sample_Length);
			}

			source.SetSpeedFactor(SFSrc);

			if (Evolution != null)
			{
				source.SetEvolution(Evolution);
			}

			source.SetInterpolation(Interpolation);
		}

		protected override void UpdateChildSources()
		{
			base.UpdateChildSources();

			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}

			if (GetPort("Speed_Factor").IsConnected)
			{
				SFSrc = (ISingleValueSource) GetPort("Speed_Factor").GetConnection(0).GetOutputValue();
			}
			else
			{
				SFSrc = SimpleValueSource.ONE;
			}

			if (GetPort("Wave_Evolution").IsConnected)
			{
				Evolution = (IWaveEvolution) GetPort("Wave_Evolution").GetConnection(0).GetOutputValue();
			}
		}

		protected void LoadWaveData()
		{
			AudioClip clip = WavUtil.ToAudioClip("c:/@dev/Unity/MForce/audio/" + Input_File + ".wav");

			Table_Data = new float[clip.samples];
			clip.GetData(Table_Data, 0);
		}
	}
}
