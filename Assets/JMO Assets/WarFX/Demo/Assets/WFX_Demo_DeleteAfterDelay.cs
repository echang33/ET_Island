/*
 * WFX_Demo_DeleteAfterDelay.cs
 * Purpose: Removes a demo object after a configured delay.
 * Source: Imported JMO particle-effect asset.
 */

using UnityEngine;
using System.Collections;

public class WFX_Demo_DeleteAfterDelay : MonoBehaviour
{
	public float delay = 1.0f;
	
	void Update ()
	{
		delay -= Time.deltaTime;
		if(delay < 0f)
			GameObject.Destroy(this.gameObject);
	}
}
