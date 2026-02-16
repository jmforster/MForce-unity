namespace MForce.Unity.Graph
{
	using XNodeEditor;

	[CustomNodeGraphEditor(typeof(MNodeGraph))]
	public class MNodeGraphEditor : NodeGraphEditor {

		// Return only nodes in MForce/Unity/Graph namespace and child namespaces
		public override string GetNodeMenuName(System.Type type)
		{
			if (type.Namespace == "MForce.Unity.Graph" ||
				type.Namespace == "MForce.Unity.Graph.Instrument" ||
				type.Namespace == "MForce.Unity.Graph.Envelope" ||
				type.Namespace == "MForce.Unity.Graph.Filter" ||
				type.Namespace == "MForce.Unity.Graph.Source" ||
				type.Namespace == "MForce.Unity.Graph.Source.Additive" ||
				type.Namespace == "MForce.Unity.Graph.Source.Instrument" ||
				type.Namespace == "MForce.Unity.Graph.Source.Noise" ||
				type.Namespace == "MForce.Unity.Graph.Source.Utility")
			{
				return base.GetNodeMenuName(type).Replace("M Force/Unity/Graph/", "");
			}
			else
			{
				return null;
			}
		}
	}
}