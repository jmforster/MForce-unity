namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Sound.Source.Additive;

	[Serializable]
	[NodeTint("#9090C0")]
	public class FormantSpectrum2Node : FormantNode
	{
		[Input(backingValue = ShowBackingValue.Never, connectionType = ConnectionType.Multiple, typeConstraint = TypeConstraint.Strict)] public FormantNode Formants;

		[Output] public FormantNode Output;

		public override void InitNode()
		{
			base.InitNode();

			FormantSpectrum spectrum = new FormantSpectrum();

			Debug.Log("FSNode, FS = " + spectrum);

			SetFormant(spectrum);

			UpdateFormants();

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			base.UpdateNode();
			UpdateFormants();
		}

		private void UpdateFormants()
		{
			FormantSpectrum spectrum = (FormantSpectrum) GetFormant();

			spectrum.RemoveAllFormants();

			NodePort formantPort = GetPort("Formants");

			FormantNode formantNode;

			IFormant formant;

			if (formantPort.IsConnected)
			{
				for (int i = 0; i < formantPort.ConnectionCount; i++)
				{
					formantNode = ((FormantNode) formantPort.GetConnection(i).node);

					if (! formantNode.IsInitialized())
					{
						formantNode.InitNode();
					}

					formant = (IFormant) formantPort.GetConnection(i).GetOutputValue();

					Debug.Log("Add formant " + ((Formant) formant).GetFullName() + " to spectrum " + spectrum);
					spectrum.AddFormant(formant);
				}
			}
		}
	}
}