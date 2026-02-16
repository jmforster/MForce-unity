namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;
	using MForce.Sound.Source.Additive;

	[Serializable]
	[NodeWidth(240), NodeTint("#A0C0F0")]
	public abstract class PartialsNode : MNode
	{
		[Input] public float Multiplier_Env;
		[Input] public float Amplitude_Env;
		[Input] public float Phase_Offset_Env;
		[Input] public float Rolloff_Env;
		[Input] public float Detune_Env;

		[Input] public ExpandRuleNode Expand_Rule;

		// ------------------------------------------------------------

		protected IPartials Partials;

		protected ISingleValueSource AmplSrc, MultSrc, POSrc, ROSrc, DTSrc;

		protected PartialsExpandRule ExpRule;

		public override void InitNode()
		{
			if (GetPort("Multiplier_Env").IsConnected)
			{
				((MNode) GetPort("Multiplier_Env").Connection.node).InitNode();
			}

			if (GetPort("Amplitude_Env").IsConnected)
			{
				((MNode) GetPort("Amplitude_Env").Connection.node).InitNode();
			}

			if (GetPort("Phase_Offset_Env").IsConnected)
			{
				((MNode) GetPort("Phase_Offset_Env").Connection.node).InitNode();
			}

			if (GetPort("Rolloff_Env").IsConnected)
			{
				((MNode) GetPort("Rolloff_Env").Connection.node).InitNode();
			}

			if (GetPort("Detune_Env").IsConnected)
			{
				((MNode) GetPort("Detune_Env").Connection.node).InitNode();
			}

			if (GetPort("Expand_Rule").IsConnected)
			{
				((MNode) GetPort("Expand_Rule").Connection.node).InitNode();
			}

			UpdateChildSources();
		}

		public override void UpdateNode()
		{
			base.UpdateNode();

			UpdateChildSources();
		}

		protected virtual void UpdateChildSources()
		{
			if (GetPort("Multiplier_Env").IsConnected)
			{
				MultSrc = (ISingleValueSource) GetPort("Multiplier_Env").GetConnection(0).GetOutputValue();
			}
			else
			{
				MultSrc = new SimpleValueSource(Multiplier_Env);
			}

			if (GetPort("Amplitude_Env").IsConnected)
			{
				AmplSrc = (ISingleValueSource) GetPort("Amplitude_Env").GetConnection(0).GetOutputValue();
			}
			else
			{
				AmplSrc = new SimpleValueSource(Amplitude_Env);
			}

			if (GetPort("Phase_Offset_Env").IsConnected)
			{
				POSrc = (ISingleValueSource) GetPort("Phase_Offset_Env").GetConnection(0).GetOutputValue();
			}
			else
			{
				POSrc = new SimpleValueSource(Phase_Offset_Env);
			}

			if (GetPort("Rolloff_Env").IsConnected)
			{
				ROSrc = (ISingleValueSource) GetPort("Rolloff_Env").GetConnection(0).GetOutputValue();
			}
			else
			{
				ROSrc = new SimpleValueSource(Rolloff_Env);
			}

			if (GetPort("Detune_Env").IsConnected)
			{
				DTSrc = (ISingleValueSource) GetPort("Detune_Env").GetConnection(0).GetOutputValue();
			}
			else
			{
				DTSrc = new SimpleValueSource(Detune_Env);
			}

			if (GetPort("Expand_Rule").IsConnected)
			{
				ExpRule = (PartialsExpandRule) GetPort("Expand_Rule").GetConnection(0).GetOutputValue();
			}
		}

		public override object GetValue(NodePort port)
		{
			return Partials;
		}

		public IPartials GetPartials()
		{
			return Partials;
		}

		public void SetPartials(IPartials partials)
		{
			Partials = partials;
		}
	}
}
