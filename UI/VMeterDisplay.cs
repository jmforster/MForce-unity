namespace MForce.Unity.UI
{
	using System.Collections.Generic;
	using UnityEngine;
	using MForce.Utility;
	using MForce.Sound;

	public class VMeterDisplay : MUnityComponent
	{
		private int TopMargin = 42;

		[Header("Appearance")]
		public int Columns;
		public int Width;
		public int Height;
		public int Margin;
		public int Interval;

		[Header("Include")]
		public bool Nested;
		public bool Mixer;
		public bool Channels;
		public bool Ramps;
		public bool Simple;

		public List<VMeter> Displays;

		private int CalcWidth;

		private ValueCacheManager CacheMgr;

		public void Initialize(ValueCacheManager cacheMgr)
		{
			CacheMgr = cacheMgr;

			if (Debugging) Debug.Log("VMD.Init, CacheMgr = " + CacheMgr);

			CacheMgr.Initialize(Nested, Mixer, Channels, Ramps, Simple);

			ClearAll();

			Displays = new List<VMeter>();

			List<ValueCache> caches = CacheMgr.GetCaches();

			if (Debugging) Debug.Log("VGD: cache count = " + caches.Count);

			if (Width == 0)
			{
				CalcWidth = (Screen.width - (Columns + 1) * Margin) / Columns;
			}
			else
			{
				CalcWidth = Width;
			}

			int row = 0;
			int col = 0;

			for (int i = 0; i < caches.Count; i++)
			{
				if (Debugging) Debug.Log("cache " + i + ": " + caches[i].GetName() + " (row = " + row + ", col = " + col);

				VMeter meter = gameObject.AddComponent<VMeter>();
					
				meter.Initialize(caches[i], Color.cyan, Color.gray, Color.yellow,
					Margin + col * (CalcWidth + Margin), Screen.height - TopMargin - (row + 1) * (Height + Margin), CalcWidth, Height, 7);

				meter.SetInterval(Interval);

				Displays.Add(meter);

				col++;
				if (col > Columns - 1)
				{
					row++;
					col = 0;
				}

			}
		}

		public void DrawMeters()
		{
			for (int i = 0; i < Displays.Count; i++)
			{
				Displays[i].DrawMeter();
			}
		}

		public void DrawValues()
		{
			for (int i = 0; i < Displays.Count; i++)
			{
				if (Debugging) Debug.Log("display " + i + " - DrawValues");
				Displays[i].DrawValues();
			}
		}

		public void ClearAll()
		{
			if (Displays != null)
			{
				for (int i = 0; i < Displays.Count; i++)
				{
					Displays[i].Clear();
				}
			}
		}

		public void ZoomIn()
		{
			for (int i = 0; i < Displays.Count; i++)
			{
				Displays[i].ZoomIn();
			}
		}

		public void ZoomOut()
		{
			for (int i = 0; i < Displays.Count; i++)
			{
				Displays[i].ZoomOut();
			}
		}

		public void ScrollLeft()
		{
			for (int i = 0; i < Displays.Count; i++)
			{
				Displays[i].ScrollLeft();
			}
		}

		public void ScrollRight()
		{
			for (int i = 0; i < Displays.Count; i++)
			{
				Displays[i].ScrollRight();
			}
		}

		public void Roll()
		{
			//		for (int i = 0; i < Displays.Count; i++)
			//	{
			Displays[0].Roll();
			//}
		}

		public void Disable()
		{
			ClearAll();
			CacheMgr.Disable();
		}

		public void Enable()
		{
			CacheMgr.Enable();
		}
	}
}