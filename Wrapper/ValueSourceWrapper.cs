namespace MForce.Unity.Wrapper
{
	using UnityEngine;

	using System.Collections.Generic;

	using MForce.Base;

	/*
	 * Unity wrapper for ISingleValueSource
	 */
	public abstract class ValueSourceWrapper : MUnityComponent
	{
		public List<ParameterMappingWrapper> Parameter_Mappings;

		private ISingleValueSource Source;

		protected void SetSource(ISingleValueSource source)
		{
			Source = source;

			for (int i = 0; i < Parameter_Mappings.Count; i++)
			{
				ParameterMappingWrapper wrapper = Parameter_Mappings[i];
				wrapper.InitMapping();
				((ValueSource) Source).AddParameterMapping(wrapper.GetMapping());
			}
		}

		public ISingleValueSource GetSource()
		{
			return Source;
		}

		void OnValidate()
		{
			if (Initialized)
			{
				UpdateSource();

				for (int i = 0; i < Parameter_Mappings.Count; i++)
				{
					Parameter_Mappings[i].UpdateMapping();
				}
			}
		}

		public virtual void InitSource()
		{
		}

		public virtual void UpdateSource()
		{
		}
	}
}