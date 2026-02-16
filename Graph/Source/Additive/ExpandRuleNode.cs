namespace MForce.Unity.Graph.Source.Additive
{
	using System;
	using UnityEngine;
	using XNode;

	using MForce.Sound.Source.Additive;

	[Serializable]
	public class ExpandRuleNode : MNode
	{
		public int Count;
		public int Recurse_Count;

		public float Spacing_1;
		public float Spacing_2;
		public float DT_1;
		public float DT_2;
		public float Lo_Pct_1;
		public float Lo_Pct_2;
		public float Power_1;
		public float Power_2;
		public float PO_1;
		public float PO_2;

		[Output] public MNode Output;

		private PartialsExpandRule Rule;

		public override object GetValue(NodePort port)
		{
			return Rule;
		}

		public override void InitNode()
		{
			Rule = new PartialsExpandRule();

			Debug.Log(")> ERN init, rule = " + Rule);
			UpdateNode();

			SetInitialized(true);
		}

		public override void UpdateNode()
		{
			Debug.Log(")> ERN update, rule = " + Rule);

			Rule.Count = Count;
			Rule.RecurseCount = Recurse_Count;

			Rule.Spacing1 = Spacing_1;
			Rule.Spacing2 = Spacing_2;
			Rule.LoPct1   = Lo_Pct_1;
			Rule.LoPct2   = Lo_Pct_2;
			Rule.Power1   = Power_1;
			Rule.Power2   = Power_2;
			Rule.PO1      = PO_1;
			Rule.PO2      = PO_2;
			Rule.DT1      = DT_1;
			Rule.DT2      = DT_2;
		}
	}
}