namespace MForce.Unity.UI
{
	using System.Collections;
	using System.Collections.Generic;
	using UnityEngine;

	public class ButtonPanel : MonoBehaviour
	{
		// Start is called before the first frame update
		void Start()
		{
			transform.position = new Vector2(8, Screen.height - 6);
			RectTransform rt = GetComponent<RectTransform>();

			/*
			rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 1600);
			rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 40);
			rt.ForceUpdateRectTransforms();
			*/
		}

	}
}