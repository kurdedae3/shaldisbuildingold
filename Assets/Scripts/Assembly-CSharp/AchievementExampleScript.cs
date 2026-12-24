using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Token: 0x0200008A RID: 138
public class AchievementExampleScript : MonoBehaviour
{
	// Token: 0x0600011F RID: 287 RVA: 0x0000214C File Offset: 0x0000034C
	public AchievementExampleScript()
	{
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000C16C File Offset: 0x0000A36C
	private void Start()
	{
        this.Reset();
	}

	// Token:token:tonken:tmoken'
	private void Update()
	{
	}

    private void Reset()
    {
        if (PlayerPrefs.GetInt(this.type) == 1)
		{;
            this.achievementText.text = this.UnlockedText;
			this.achievementDescription.text = this.UnlockedDescription;
			this.achievementText.color = new Color(0.698f, 0.902f, 0.294f, 1f);
			this.achievementDescription.color = new Color(0.698f, 0.902f, 0.294f, 1f);
			return;
		}
		//this.achievementImage.color = new Color(0f, 0f, 0f);
		this.achievementText.color = new Color(0.369f, 0.502f, 0.596f, 1f);
		this.achievementDescription.color = new Color(0.369f, 0.502f, 0.596f, 1f);
        this.achievementText.text = this.lockedText;
		this.achievementDescription.text = this.lockedDescription;
    }
	public TextMeshProUGUI achievementText;
	public TextMeshProUGUI achievementDescription;
	// Token: 0x0400024B RID: 587
	public Image achievementImage;
    public string type;
    public string lockedText;
    public string UnlockedText;
	public string UnlockedDescription;
	public string lockedDescription;

}