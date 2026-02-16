using System;
using UnityEngine;
using XNode;
using MForce.Base;
using MForce.Sound.Source;

namespace MForce.Unity.Graph.Source.Utility
{
	[Serializable]
	public class MultiplexNode : SourceNode
	{
		[Input] public SourceNode Input_Source;
		[Input] public int Count;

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

			MultiplexSource source = new MultiplexSource(InputSrc, Count);

			SetSource(source);

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();

			MultiplexSource source = (MultiplexSource) GetSource();

			source.SetInputSource(InputSrc, Count);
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