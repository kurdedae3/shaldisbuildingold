using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000BF RID: 191
public class ExitTriggerScript : MonoBehaviour
{
	// Token: 0x06000962 RID: 2402 RVA: 0x000219A0 File Offset: 0x0001FDA0
	public void OnTriggerEnter(Collider other)
	{
		if (this.gc.notebooks >= this.gc.targetNotebooks && other.tag == "Player")
		{
			SceneManager.LoadScene("Results"); //Go to the win screen
		}
	}

	// Token: 0x040005F6 RID: 1526
	public GameControllerScript gc;
}
