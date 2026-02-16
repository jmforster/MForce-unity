namespace MForce.Unity.Wrapper
{
	using MForce.Base;
	using MForce.Unity.Graph;

	/*
	 * Unity wrapper for a NodeGraph
	 */
	public class NodeGraphWrapper : SoundSourceWrapper
	{
		public MNodeGraph Graph;


		public override void InitSource()
		{
			Graph.InitGraph(this);

			SetSource(Graph.GetSoundSource());

			Initialized = true;
		}

		public override void UpdateSource()
		{
		}
	}
}
