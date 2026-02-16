namespace MForce.Unity.UI
{
	using System;
	using System.Collections;
	using System.Collections.Generic;
	using UnityEngine;
	using Vectrosity;

	using MForce.Utility;
	using MForce.Sound.Source.Additive;

	public class VPartialPlot // : MUnityComponent
	{
		private IPartials Parts;

		private int PosX, PosY, Width, Height, TickSpacing, TickSize;
		private int ValueCount, Interval, StartPos;

		private Color BorderColor, ScaleColor, ValueColor;

		private Vector2[] Points;

		private VectorLine[] PartialLines;

		private VRectangle Border;
		private VectorLine TopLine, ScaleLine, BottomLine;
		private VectorLine Title, StartPosLabel, EndPosLabel, FactorLabel;
		private VectorLine[] TickMarks;

		private int LabelHeight = 18;

		public VPartialPlot(
			IPartials partials,
			Color borderColor, Color scaleColor, Color valueColor,
			int posX, int posY, int width, int height, int tickSpacing, int tickSize)
		{
			Parts = partials;

			BorderColor = borderColor;
			ScaleColor = scaleColor;
			ValueColor = valueColor;

			PosX = posX;
			PosY = posY;
			Width = width;
			Height = height;
			TickSpacing = tickSpacing;
			TickSize = tickSize;

			Interval = 1;
			StartPos = 0;
		}

		public void DrawScale()
		{
			//if (Debugging) Debug.Log("VMeter.DrawScale, posX = " + PosX + ", posY = " + PosY);

			Border = new VRectangle(BorderColor, PosX, PosY, Width, Height);

			// Top line
			Vector2 topStart = new Vector2(PosX + 1, PosY + Height - LabelHeight);
			Vector2 topEnd = new Vector2(PosX + Width - 1, PosY + Height - LabelHeight);
			TopLine = VectorLine.SetLine(ScaleColor, topStart, topEnd);

			// Mid line
			Vector2 scaleStart = new Vector2(PosX + 1, PosY + Height / 2);
			Vector2 scaleEnd = new Vector2(PosX + Width - 1, PosY + Height / 2);
			ScaleLine = VectorLine.SetLine(ScaleColor, scaleStart, scaleEnd);

			// Bottom line
			Vector2 botStart = new Vector2(PosX + 1, PosY + LabelHeight);
			Vector2 botEnd = new Vector2(PosX + Width - 1, PosY + LabelHeight);
			BottomLine = VectorLine.SetLine(ScaleColor, botStart, botEnd);

			int tickCount = (Width / TickSpacing) - 1;
			TickMarks = new VectorLine[tickCount];
			Vector2 tickTop, tickBot;

			for (int i = 0; i < tickCount; i++)
			{
				tickTop = new Vector2(PosX + (i + 1) * TickSpacing, PosY + Height / 2 + TickSize / 2);
				tickBot = new Vector2(PosX + (i + 1) * TickSpacing, PosY + Height / 2 - TickSize / 2 - 1);
				TickMarks[i] = VectorLine.SetLine(ScaleColor, tickTop, tickBot);
			}

			// This seems clunky
			Vector2 topCorner = new Vector2(PosX + 4, PosY + Height - 6);
			List<Vector2> tcList = new List<Vector2>();
			tcList.Add(topCorner);
			tcList.Add(topCorner);
			Title = new VectorLine("Title", tcList, 1, LineType.Discrete);
			Title.MakeText(((Partials) Parts).GetName(), topCorner, 8);

			Border.Draw();
			Title.Draw();
			ScaleLine.Draw();
			for (int i = 0; i < TickMarks.Length; i++)
			{
				TickMarks[i].Draw();
			}
		}

		public void DrawValues()
		{
			if (PartialLines != null)
			{
				for (int i = 0; i < PartialLines.Length; i++)
				{
					VectorLine.Destroy(ref PartialLines[i]);
				}
				VectorLine.Destroy(ref StartPosLabel);
				VectorLine.Destroy(ref EndPosLabel);
				VectorLine.Destroy(ref FactorLabel);
			}

			float mult, ampl;
			Points = new Vector2[2];
			PartialLines = new VectorLine[Parts.GetPartialCount() * 2];

			for (int i = 0; i < Parts.GetPartialCount() / 2; i++)
			{
				/* MF 2024
				mult = Parts.GetMinMultiplier(i);
				ampl = Parts.GetMinAmplitude(i);
				Points[0] = GetScreenPoint(0, mult, 0);
				Points[1] = GetScreenPoint(0, mult, ampl);
				PartialLines[i] = VectorLine.SetLine(ValueColor, Points);
				*/
			}

			for (int i = Parts.GetPartialCount() / 2; i < Parts.GetPartialCount(); i++)
			{
				/* MF2024
							mult = Parts.GetMaxMultiplier(i);
							ampl = Parts.GetMaxAmplitude(i);
							Points[0] = GetScreenPoint(1, mult, 0);
							Points[1] = GetScreenPoint(1, mult, ampl);
				*/
				PartialLines[i] = VectorLine.SetLine(ValueColor, Points);
			}

			for (int i = 0; i < PartialLines.Length; i++)
			{
				PartialLines[i].Draw();
			}

			/*
			// This seems clunky, like title above
			// Start pos label
			string startPosTxt = StartPos.ToString();
			Vector2 blCorner = new Vector2(PosX + 4, PosY + 12);
			List<Vector2> blList = new List<Vector2>();
			blList.Add(blCorner);
			blList.Add(blCorner);
			StartPosLabel = new VectorLine("StartPos", blList, 1, LineType.Discrete);
			StartPosLabel.MakeText(startPosTxt, blCorner, 8);
			StartPosLabel.Draw();

			// End pos label
			string endPosTxt = (Math.Min(StartPos + Width * Interval, Cache.GetCount())).ToString();
			Vector2 brCorner = new Vector2(PosX + Width - (2 + 8 * endPosTxt.Length), PosY + 12);
			List<Vector2> brList = new List<Vector2>();
			brList.Add(brCorner);
			brList.Add(brCorner);
			EndPosLabel = new VectorLine("EndPos", brList, 1, LineType.Discrete);
			EndPosLabel.MakeText(endPosTxt, brCorner, 8);
			EndPosLabel.Draw();

			// Factor label
			string factorTxt = Math.Round(1 / Factor,2).ToString();
			Vector2 trCorner = new Vector2(PosX + Width - (2 + 8 * factorTxt.Length), PosY + Height - 6);
			List<Vector2> trList = new List<Vector2>();
			trList.Add(trCorner);
			trList.Add(trCorner);
			FactorLabel = new VectorLine("Factor", trList, 1, LineType.Discrete);
			FactorLabel.MakeText(factorTxt, trCorner, 8);
			FactorLabel.Draw();
			*/
		}

		private Vector2 GetScreenPoint(int minMax, float mult, float ampl)
		{
			float val;

			return new Vector2(PosX + minMax * Width / 2 + mult, PosY + ampl * (Height - 2 * LabelHeight));
		}

		public void SetStartPos(int startPos)
		{
			StartPos = startPos;
		}

		/*
		public void ZoomIn()
		{
			if (Interval > 1)
			{
				Interval /= 2;
			}
			DrawValues();
		}

		public void ZoomOut()
		{
			Interval *= 2;
			DrawValues();
		}

		public void ScrollLeft()
		{
			if (StartPos > 0)
			{
				StartPos = StartPos > Width * Interval ? StartPos - Width * Interval : 0;
			}
			DrawValues();
		}

		public void ScrollRight()
		{
			StartPos = Math.Min(StartPos + Width * Interval, Cache.GetCount() - Width * Interval);
			DrawValues();
		}

		public void Roll()
		{
		}

		public void SetInterval(int interval)
		{
			//if (Debugging) Debug.Log("VMeter: Set interval to " + interval);
			Interval = interval;
		}
		*/

		public void Clear()
		{
			for (int i = 0; i < PartialLines.Length; i++)
			{
				VectorLine.Destroy(ref PartialLines[i]);
			}
			VectorLine.Destroy(ref StartPosLabel);
			VectorLine.Destroy(ref EndPosLabel);
			VectorLine.Destroy(ref FactorLabel);
		}

		public void Destroy()
		{
			Border.Destroy();
			VectorLine.Destroy(ref TopLine);
			VectorLine.Destroy(ref ScaleLine);
			VectorLine.Destroy(ref BottomLine);
			for (int i = 0; i < TickMarks.Length; i++)
			{
				VectorLine.Destroy(ref TickMarks[i]);
			}
			for (int i = 0; i < PartialLines.Length; i++)
			{
				VectorLine.Destroy(ref PartialLines[i]);
			}
			VectorLine.Destroy(ref Title);
			VectorLine.Destroy(ref StartPosLabel);
			VectorLine.Destroy(ref EndPosLabel);
			VectorLine.Destroy(ref FactorLabel);
		}
	}
}