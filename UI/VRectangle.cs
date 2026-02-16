namespace MForce.Unity.UI
{
	using System.Collections;
	using System.Collections.Generic;
	using UnityEngine;
	using Vectrosity;

	public class VRectangle
	{
		private VectorLine Left, Right, Top, Bottom;

		public VRectangle(Color color, int posX, int posY, int width, int height)
		{
			Vector2 bl = new Vector2(posX, posY);
			Vector2 tl = new Vector2(posX, posY + height);
			Vector2 tr = new Vector2(posX + width, posY + height);
			Vector2 br = new Vector2(posX + width, posY);

			Left = VectorLine.SetLine(color, bl, tl);
			Right = VectorLine.SetLine(color, br, tr);
			Top = VectorLine.SetLine(color, tl, tr);
			Bottom = VectorLine.SetLine(color, bl, br);
		}

		public void Draw()
		{
			Left.Draw();
			Right.Draw();
			Top.Draw();
			Bottom.Draw();
		}

		public void Destroy()
		{
			VectorLine.Destroy(ref Left);
			VectorLine.Destroy(ref Right);
			VectorLine.Destroy(ref Top);
			VectorLine.Destroy(ref Bottom);
		}
	}
}