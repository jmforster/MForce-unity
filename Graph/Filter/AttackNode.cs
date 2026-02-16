namespace MForce.Unity.Graph.Filter
{
	using System;
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	[Serializable]
	public class AttackNode : SourceNode
	{
		[Input] public SourceNode Input_Source;
		public int Window_Size;
		public float Factor;

		[Output] public SourceNode Output;

		private ISingleValueSource InputSrc;

		public override void InitNode()
		{
			base.InitNode();

			if (GetPort("Input_Source").IsConnected)
			{
				((MNode) GetPort("Input_Source").Connection.node).InitNode();
			}

			UpdateChildSources();

			AttackFilter source = new AttackFilter(InputSrc, Window_Size, Factor);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			AttackFilter source = (AttackFilter) GetSource();

			source.SetSource(InputSrc);
			source.SetWindowSize(Window_Size);
			source.SetFactor(Factor);
		}

		private void UpdateChildSources()
		{
			if (GetPort("Input_Source").IsConnected)
			{
				InputSrc = (ISingleValueSource) GetPort("Input_Source").GetConnection(0).GetOutputValue();
			}
		}
	}
}