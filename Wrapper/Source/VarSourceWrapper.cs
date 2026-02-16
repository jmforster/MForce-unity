namespace MForce.Unity.Wrapper.Source
{
	using UnityEngine;

	using MForce.Base;
	using MForce.Sound.Source;

	public class VarSourceWrapper : ValueSourceWrapper
	{
		[Header("Sources")]
		public ValueSourceWrapper Value_Source;
		public ValueSourceWrapper Var_Source;
		public ValueSourceWrapper Var_Pct_Source;

		[Header("Settings")]
		public float Value;
		public float Var_Pct;
		public float Bias;

		public bool Static;

		private ISingleValueSource ValSrc, VarSrc, VarPctSrc;

		public override void InitSource()
		{
			if (Debugging) Debug.Log("VarSourceWrapper: Init");

			// Value
			if (Value_Source != null)
			{
				Value_Source.InitSource();
				ValSrc = Value_Source.GetSource();
			}
			else
			{
				ValSrc = new SimpleValueSource(Value);
			}

			// Var
			if (Var_Source != null)
			{
				Var_Source.InitSource();
				VarSrc = Var_Source.GetSource();
			}
			else
			{
				if (!Static)
				{
					throw new MissingReferenceException("Var Source is required for non-static VarSource.");
				}
			}

			// Var Pct
			if (Var_Pct_Source != null)
			{
				Var_Pct_Source.InitSource();
				VarPctSrc = Var_Pct_Source.GetSource();
			}
			else
			{
				VarPctSrc = new SimpleValueSource(Var_Pct);
			}

			SingleValueSource source;

			if (Static)
			{
				source = new StaticVarSource(Value, Var_Pct, Bias);
			}
			else
			{
				source = new VarSource(ValSrc, VarSrc, VarPctSrc);
			}

			source.SetName(name);

			SetSource(source);

			Initialized = true;
		}

		public override void UpdateSource()
		{
			if (Static)
			{
				((StaticVarSource) GetSource()).SetBaseValue(Value);
				((StaticVarSource) GetSource()).SetVarPct(Var_Pct);
				((StaticVarSource) GetSource()).SetBias(Bias);
			}
			else
			{
				// Value
				if (Value_Source == null)
				{
					((SimpleValueSource) ValSrc).SetValue(Value);
				}

				// Var Pct
				if (Var_Pct_Source == null)
				{
					((SimpleValueSource) VarPctSrc).SetValue(Var_Pct);
				}
			}
		}
	}
}