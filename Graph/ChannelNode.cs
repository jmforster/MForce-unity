namespace MForce.Unity.Graph
{
	using System;
	using XNode;

	using MForce.Sound;
	using MForce.Utility;

	[Serializable]
	public abstract class ChannelNode : MNode
	{
		protected SoundChannel Channel;
		protected TimeSync Sync;

		public override object GetValue(NodePort port)
		{
			return Channel;
		}

		public SoundChannel GetChannel()
		{
			return Channel;
		}

		public void SetChannel(SoundChannel channel)
		{
			Channel = channel;
		}
	}
}
