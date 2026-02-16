namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using System.Collections.Generic;

	using UnityEngine;

	using Sirenix.OdinInspector;

	using MForce.Sound.Source;
	using MForce.Sound.Source.Additive;

	using MForce.Unity.Graph.Envelope;

	[Serializable]
	[NodeWidth(440)]
	[NodeTint("#B08080")]
	public class FormantSpectrumNode : FormantNode
	{
		[TableList]
		public List<FormantSettings> Settings = new List<FormantSettings>()
		{
			new FormantSettings(221, 0.7f, 400, 1),
			new FormantSettings(852, 1, 900, 2),
			new FormantSettings(1843,0.6f, 1200, 1),
			new FormantSettings(3104,0.65f,1000,1.5f),
			new FormantSettings(4146, 0.7f, 1000, 2),
			new FormantSettings(5120, 0.5f, 1200, 1)
		};

		[PropertySpace(SpaceBefore = 128)]
		[Output] public FormantNode Output;

		protected FormantSpectrum Spectrum;

		public override void InitNode()
		{
			Spectrum = new FormantSpectrum();

			SetFormant(new FixedSpectrum(new float[] { 0 }));

			UpdateNode();

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			FormantSettings s;

			Spectrum.RemoveAllFormants();

			for (int i = 0; i < Settings.Count; i++)
			{
				s = Settings[i];

				Spectrum.AddFormant(new FixedFormant(s.Frequency, s.Gain, s.Width, s.Power));
			}

			FixedSpectrum fs = (FixedSpectrum) GetFormant();

			fs.SetGainValues(Spectrum.GetFixedSpectrum().GetGainValues());

			//DrawData();
		}

		/*
		public override void DrawData()
		{
			if (!IsInitialized()) return;

			FixedSpectrum spectrum = (FixedSpectrum) GetFormant();

			if (spectrum is null) return;

			float[] vals = spectrum.GetGainValues();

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

			float x = 17;
			float y = 84 + 24 * Settings.Count;

			// Draw panel
			/ *
			GL.Begin(GL.LINES);

			GL.Color(new Color(0.4f, 0.4f, 0.4f));

			GL.Vertex3(x, y, 0);
			GL.Vertex3(x + 406, y, 0);

			GL.Vertex3(x + 406, y, 0);
			GL.Vertex3(x + 406, y + 110, 0);

			GL.Vertex3(x + 406, y + 110, 0);
			GL.Vertex3(x, y + 110, 0);

			GL.Vertex3(x, y + 110, 0);
			GL.Vertex3(x, y, 0);

			GL.End();

			x += 1;
			y += 1;
			* /

			GL.Begin(GL.QUADS);

			GL.Color(new Color(1, 1, 1));

			GL.Vertex3(x, y, 0);
			GL.Vertex3(x + 406, y, 0);
			GL.Vertex3(x + 406, y + 110, 0);
			GL.Vertex3(x, y + 110, 0);

			GL.End();

			GL.Begin(GL.LINES);

			GL.Color(new Color(0.66f, 0.5f, 0.5f));

			x += 5;
			y += 105;

			GL.Vertex3(x, y, 0);

			for (int i = 0; i < 8000; i += 20)
			{
				GL.Vertex3(x, y - vals[i] * 100, 0);
				GL.Vertex3(x, y - vals[i] * 100, 0);
				x++;
			}
			GL.End();

			GL.PopMatrix();
		}
		*/
	}

	[Serializable]
	public class FormantSettings
	{
		public FormantSettings(float frequency, float gain, float width, float power)
		{
			Frequency = frequency;
			Gain = gain;
			Width = width;
			Power = power;
		}

		[TableColumnWidth(25)]
		public float Frequency, Gain, Width, Power;
	}
}

