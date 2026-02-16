namespace MForce.Unity.Graph
{
	using UnityEngine;
	using UnityEditor;

	using XNode;
	using XNodeEditor;

	[CustomNodeEditor(typeof(MNode))]
	public class MNodeEditor : NodeEditor
	{
		private MNode node;
		private MNodeGraphEditor graphEditor;

		public override void OnHeaderGUI()
		{
			// Initialization
			if (node == null)
			{
				node = target as MNode;
				graphEditor = NodeGraphEditor.GetEditor(target.graph, window) as MNodeGraphEditor;
			}

			base.OnHeaderGUI();

			/*
			Rect dotRect = GUILayoutUtility.GetLastRect();
			dotRect.size = new Vector2(16, 16);
			dotRect.y += 6;
			dotRect.x += 30;
			GUI.color = Color.red;
			GUI.DrawTexture(dotRect, NodeEditorResources.dot);
			GUI.color = Color.white;
			*/
		}

		public override void OnBodyGUI()
		{
			if (target == null)
			{
				Debug.LogWarning("Null target node for node editor!");
				return;
			}
			NodePort input = target.GetPort("input");
			NodePort output = target.GetPort("output");

			GUILayout.BeginHorizontal();
			if (input != null) NodeEditorGUILayout.PortField(GUIContent.none, input, GUILayout.MinWidth(0));
			if (output != null) NodeEditorGUILayout.PortField(GUIContent.none, output, GUILayout.MinWidth(0));
			GUILayout.EndHorizontal();
			EditorGUIUtility.labelWidth = 60;

			base.OnBodyGUI();

			((MNode) target).DrawData();
			//Rect rect = GUILayoutUtility.GetLastRect();
			//rect.size = new Vector2(rect.size.x, rect.size.y + 60);
		}

		public void DrawScale()
		{
			Shader shader = Shader.Find("Hidden/Internal-Colored");
			Material lineMaterial = new Material(shader);
			lineMaterial.hideFlags = HideFlags.HideAndDontSave;
			// Turn on alpha blending
			lineMaterial.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
			lineMaterial.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
			// Turn backface culling off
			lineMaterial.SetInt("_Cull", (int) UnityEngine.Rendering.CullMode.Off);
			// Turn off depth writes
			lineMaterial.SetInt("_ZWrite", 0);

			lineMaterial.SetPass(0);

			GL.PushMatrix();
			//GL.MultMatrix(transform.localToWorldMatrix);

			int vertCount = 36;

			// Draw lines
			GL.Begin(GL.LINES);

			GL.Color(new Color(0.5f, 0.9f, 0.8f));

			float x = 10;
			float y = 60;

			GL.Vertex3(x, y, 0);

			for (int i = 0; i < vertCount; ++i)
			{
				x = x + 100 / vertCount;
				y = 60 + 20 * Mathf.Sin((float) i / (float) vertCount * 2 * Mathf.PI);
				GL.Vertex3(x, y, 0);
			}
			GL.End();
			GL.PopMatrix();
		}
	}
}