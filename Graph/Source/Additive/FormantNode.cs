namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Base;
	using MForce.Sound.Source.Additive;

	[Serializable]
	public abstract class FormantNode : MNode
	{
		protected IFormant Formant;

		public override object GetValue(NodePort port)
		{
			return Formant;
		}

		public IFormant GetFormant()
		{
			return Formant;
		}

		public void SetFormant(IFormant formant)
		{
			Debug.Log("FormantNode.SetFormant, formant = " + ((MComponent) formant).GetFullName());

			Formant = formant;

			((MComponent) formant).SetName(name);
		}
	}
}
