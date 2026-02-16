namespace MForce.Unity.UI
{
	using System;
	using System.Collections.Generic;

	using UnityEngine;
	using Vectrosity;

	using MForce.Base;
	using MForce.Utility;

	public class VMeter : MUnityComponent
	{
		private ValueCache VCache;

		private int PosX, PosY, Width, Height, TickSize;
		private int ValueCount, Interval, StartPos;

		private float Factor;

		private Color BorderColor, ScaleColor, ValueColor;

		private Vector2[] Points;

		private VRectangle Border;
		private VectorLine TopLine, ScaleLine, BottomLine, ValueLine;
		private VectorLine Title, StartPosLabel, EndPosLabel, FactorLabel;
		private VectorLine[] TickMarks, FreqLabels;

		private int LabelHeight = 18;

		public void Initialize(ValueCache cache, Color borderColor, Color scaleColor, Color valueColor, int posX, int posY, int width, int height, int tickSize)
		{
			VCache = cache;

			BorderColor = borderColor;
			ScaleColor = scaleColor;
			ValueColor = valueColor;

			PosX = posX;
			PosY = posY;
			Width = width;
			Height = height;
			TickSize = tickSize;

			Interval = 1;
			StartPos = 0;
		}

		public void DrawMeter()
		{
			//if (Debugging) Debug.Log("VMeter.DrawScale, posX = " + PosX + ", posY = " + PosY);

			Border = new VRectangle(BorderColor, PosX, PosY, Width, Height);

			// Top line
			Vector2 topStart = new Vector2(PosX + 1, PosY + Height - LabelHeight);
			Vector2 topEnd = new Vector2(PosX + Width - 1, PosY + Height - LabelHeight);
			TopLine = VectorLine.SetLine(ScaleColor, topStart, topEnd);

			// Scale (or mid) line
			Vector2 scaleStart = new Vector2(PosX + 1, PosY + Height / 2);
			Vector2 scaleEnd = new Vector2(PosX + Width - 1, PosY + Height / 2);
			ScaleLine = VectorLine.SetLine(ScaleColor, scaleStart, scaleEnd);

			// Bottom line
			Vector2 botStart = new Vector2(PosX + 1, PosY + LabelHeight);
			Vector2 botEnd = new Vector2(PosX + Width - 1, PosY + LabelHeight);
			BottomLine = VectorLine.SetLine(ScaleColor, botStart, botEnd);

			// This seems clunky
			Vector2 topCorner = new Vector2(PosX + 4, PosY + Height - 6);
			List<Vector2> tcList = new List<Vector2>();
			tcList.Add(topCorner);
			tcList.Add(topCorner);
			Title = new VectorLine("Title", tcList, 1, LineType.Discrete);
			Title.MakeText(VCache.GetName(), topCorner, 8);

			Border.Draw();
			Title.Draw();
			ScaleLine.Draw();
		}

		public void DrawValues()
		{
			float[] values = VCache.GetValues(StartPos, Width, Interval);

			if (Debugging) Debug.Log("VMeter " + GetHashCode() + " DrawValues(): cache = " + VCache.GetName() +
				", StartPos = " + StartPos + ", Width = " + Width + ", Interval = " + Interval + ", values.length = " + values.Length);

			// Scale sources that are not -1 to 1 (eg RangeValueSource)
			float max = (float) Math.Max(VCache.GetMax(), Math.Abs(VCache.GetMin()));

			if (max != 0)
			{
				Factor = 1 / max;
			}
			else
			{
				Factor = 1;
			}

			Points = new Vector2[values.Length];

			for (int i = 0; i < values.Length; i++)
			{
				Points[i] = GetScreenPoint(i, values[i]);
			}

			// Need at least 2 points, else don't try to draw
			if (values.Length > 1)
			{
				ValueLine = VectorLine.SetLine(ValueColor, Points);
				ValueLine.Draw();
			}

			if (!VCache.GetContentType().Equals("Frequency"))
			{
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
				string endPosTxt = (Math.Min(StartPos + Width * Interval, VCache.GetCount())).ToString();
				Vector2 brCorner = new Vector2(PosX + Width - (2 + 8 * endPosTxt.Length), PosY + 12);
				List<Vector2> brList = new List<Vector2>();
				brList.Add(brCorner);
				brList.Add(brCorner);
				EndPosLabel = new VectorLine("EndPos", brList, 1, LineType.Discrete);
				EndPosLabel.MakeText(endPosTxt, brCorner, 8);
				EndPosLabel.Draw();
			}

			// Factor label
			string factorTxt = Math.Round(1 / Factor, 2).ToString();
			Vector2 trCorner = new Vector2(PosX + Width - (2 + 8 * factorTxt.Length), PosY + Height - 6);
			List<Vector2> trList = new List<Vector2>();
			trList.Add(trCorner);
			trList.Add(trCorner);
			FactorLabel = new VectorLine("Factor", trList, 1, LineType.Discrete);
			FactorLabel.MakeText(factorTxt, trCorner, 8);
			FactorLabel.Draw();

			// Freq axis labels
			if (VCache.GetContentType().Equals("Frequency"))
			{
				DrawFrequencyAxis();
			}
		}

		private void DrawFrequencyAxis()
		{
			// Tick marks
			int tickSpacing = 1000 * MConfig.FREQUENCY_SCALING_FACTOR / Interval;

			int tickCount = Math.Min(Math.Max((Width / tickSpacing) - 1, 0), 10);

			if (tickCount > 0)
			{
				TickMarks = new VectorLine[tickCount];
				Vector2 tickTop, tickBot;

				int tickPosY = PosY + LabelHeight + TickSize / 2 + 2;

				for (int i = 0; i < tickCount; i++)
				{
					tickTop = new Vector2(PosX + (i + 1) * tickSpacing, tickPosY + TickSize / 2);
					tickBot = new Vector2(PosX + (i + 1) * tickSpacing, tickPosY - TickSize / 2 - 1);
					TickMarks[i] = VectorLine.SetLine(ScaleColor, tickTop, tickBot);
					TickMarks[i].Draw();
				}

				// Labels
				int labelStart = (int) Math.Truncate((double) StartPos / Interval / tickSpacing) + 1;

				Debug.Log(">>> DrawScale (freq): tickSpacing = " + tickSpacing + ", labelStart = " + labelStart + ", tickCount = " + tickCount);

				FreqLabels = new VectorLine[tickCount];

				for (int i = 0; i < tickCount; i++)
				{
					Debug.Log(">>> DFAL: label " + i + " = '" + (labelStart + i).ToString() + "k', position = " + (PosX + 4 + (i + 1) * tickSpacing - 6) + ", " + (PosY + 12));

					Vector2 falPos = new Vector2(PosX + (i + 1) * tickSpacing - 8, PosY + 12);

					List<Vector2> falList = new List<Vector2>();
					falList.Add(falPos);
					falList.Add(falPos);
					FreqLabels[i] = new VectorLine("Frequency", falList, 1, LineType.Discrete);
					FreqLabels[i].MakeText((labelStart + i).ToString() + "k", falPos, 8);
					FreqLabels[i].Draw();
				}
			}
		}


		private Vector2 GetScreenPoint(int index, float value)
		{
			float val;

			if (VCache.GetContentType().Equals("Audio"))
			{
				// Audio source, clip anything < -1 or > 1
				val = Math.Min(Math.Max(value, -1), 1);
			}
			else
			{
				// Control source, scale to fit
				val = value * Factor;
			}

			return new Vector2(PosX + index, PosY + Height / 2 + val * (Height - 2 * LabelHeight) / 2);
		}

		public void SetStartPos(int startPos)
		{
			StartPos = startPos;
		}

		public void ZoomIn()
		{
			if (Interval > 1)
			{
				Interval /= 2;
			}
			Clear();
			DrawValues();
		}

		public void ZoomOut()
		{
			Interval *= 2;
			Clear();
			DrawValues();
		}

		public void ScrollLeft()
		{
			if (StartPos > 0)
			{
				StartPos = StartPos > Width * Interval ? StartPos - Width * Interval : 0;
			}
			Clear();
			DrawValues();
		}

		public void ScrollRight()
		{
			StartPos = Math.Min(StartPos + Width * Interval, Math.Max(VCache.GetCount() - Width * Interval, 0));
			Clear();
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

		public void Clear()
		{
			VectorLine.Destroy(ref ValueLine);
			VectorLine.Destroy(ref StartPosLabel);
			VectorLine.Destroy(ref EndPosLabel);
			VectorLine.Destroy(ref FactorLabel);

			if (TickMarks != null)
			{
				for (int i = 0; i < TickMarks.Length; i++)
				{
					VectorLine.Destroy(ref TickMarks[i]);
				}
			}

			if (FreqLabels != null)
			{
				for (int i = 0; i < FreqLabels.Length; i++)
				{
					VectorLine.Destroy(ref FreqLabels[i]);
				}
			}
		}

		public void Destroy()
		{
			Border.Destroy();
			VectorLine.Destroy(ref TopLine);
			VectorLine.Destroy(ref ScaleLine);
			VectorLine.Destroy(ref BottomLine);

			VectorLine.Destroy(ref ValueLine);
			VectorLine.Destroy(ref Title);
			VectorLine.Destroy(ref StartPosLabel);
			VectorLine.Destroy(ref EndPosLabel);
			VectorLine.Destroy(ref FactorLabel);

			for (int i = 0; i < TickMarks.Length; i++)
			{
				VectorLine.Destroy(ref TickMarks[i]);
			}

			if (FreqLabels != null)
			{
				for (int i = 0; i < FreqLabels.Length; i++)
				{
					VectorLine.Destroy(ref FreqLabels[i]);
				}
			}
		}
	}
	}