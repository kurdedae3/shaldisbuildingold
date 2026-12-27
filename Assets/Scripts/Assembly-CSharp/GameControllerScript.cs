using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.UIElements.UxmlAttributeDescription;

//WARNING THERE ARE MANY STUPID COMMENTS (//) 
public class GameControllerScript : MonoBehaviour
{
    public GameControllerScript()
    {
        float[] array = new float[3];
        array[0] = -80;
        array[1] = -40;
        this.itemSelectOffset = array;
    }

    private void Start()
    {
        this.finaleMode = false;
        this.cullingMask = this.camera.cullingMask;
        this.audioDevice = base.GetComponent<AudioSource>();
        this.mode = PlayerPrefs.GetString("CurrentMode");
        if (this.mode == "story" || this.mode == "fast" || this.mode == "hard" || this.mode == "endless")
        {
            this.timerup.SetActive(true);
        }
        else if (this.mode == "story")
        {
            this.baldiScrpt.endless = false;
        }
        else if (this.mode == "hard")
        {
            this.targetNotebooks = 26;
        }
        else if (this.mode == "random")
        {
            this.targetNotebooks = UnityEngine.Random.Range(4, 14);
        }
        else if (this.mode == "speedrun")
        {
            this.targetNotebooks = 14;
        }
        if (this.mode == "endless")
        {
            this.baldiScrpt.endless = true;
        }
        else if (this.mode == "fast")
        {
            player.walkSpeed *= 2;
            player.runSpeed *= 2;
            baldiScrpt.speed *= 2;
        }
        else if (this.mode == "hard")
        {
            baldiScrpt.speed *= 1.75f; 
            RenderSettings.ambientLight = new Color32(12, 12, 12, 255);  
            RenderSettings.skybox = TimeOutSkybox;
            this.playerFlashLight.SetActive(true);
        }
        else if (this.mode == "random" || this.mode == "storywithtime")
        {
            //idk
            this.Timer.SetActive(true);
        }
        else if (this.mode == "speedrun")
        {
            this.Timer.SetActive(true);
        }
        else if (this.mode == "ultrahard")
        {
            RenderSettings.skybox = TimeOutSkybox;
            RenderSettings.ambientLight = new Color32(12, 12, 12, 255);
            RenderSettings.fog = true;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        }
        else if (this.mode == "fasthard")
        {
            player.walkSpeed *= 0.99f;
            player.runSpeed *= 1.05f;
            baldiScrpt.speed *= 3;
            RenderSettings.ambientLight = new Color32(12, 12, 12, 255);
            RenderSettings.skybox = TimeOutSkybox;
            this.playerFlashLight.SetActive(true);
        }
        this.schoolMusic.Play(); //Play the school music
        this.LockMouse(); //Prevent the mouse from moving
        this.UpdateNotebookCount();
        this.itemSelected = 0;
        this.gameOverDelay = 0.5f;
    }

    // im so evil i posted on gamebanana a beta build of 2.0 called 1.10 beta 3.2 but in reality im on beta 5/6 of 2.0, IM SO EVIL 25th of dec 2026
    private void Update()
    {
        if (!this.learningActive)
        {
            if (Input.GetButtonDown("Pause"))
            {
                if (!this.gamePaused)
                {
                    this.PauseGame();
                }
                else
                {
                    this.UnpauseGame();
                }
            }
            if (Input.GetKeyDown(KeyCode.Y) & this.gamePaused)
            {
                this.ExitGame();
            }
            else if (Input.GetKeyDown(KeyCode.N) & this.gamePaused)
            {
                this.UnpauseGame();
            }
            if (!this.gamePaused & Time.timeScale != 1f)
            {
                Time.timeScale = 1f;
            }
            if (Input.GetMouseButtonDown(1) && Time.timeScale != 0f)
            {
                this.UseItem();
            }
            if ((Input.GetAxis("Mouse ScrollWheel") > 0f && Time.timeScale != 0f))
            {
                this.DecreaseItemSelection();
            }
            else if ((Input.GetAxis("Mouse ScrollWheel") < 0f && Time.timeScale != 0f))
            {
                this.IncreaseItemSelection();
            }
            if (Time.timeScale != 0f)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1))
                {
                    this.itemSelected = 0;
                    this.UpdateItemSelection();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha2))
                {
                    this.itemSelected = 1;
                    this.UpdateItemSelection();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha3))
                {
                    this.itemSelected = 2;
                    this.UpdateItemSelection();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha4))
                {
                    this.itemSelected = 3;
                    this.UpdateItemSelection();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha5))
                {
                    this.itemSelected = 4;
                    this.UpdateItemSelection();
                }
            }
        }
        else
        {
            if (Time.timeScale != 0f)
                Time.timeScale = 0f;
        }
        if (this.player.stamina < 0f & !this.warning.activeSelf)
        {
            this.warning.SetActive(true);
        }
        else if (this.player.stamina > 0f & this.warning.activeSelf)
        {
            this.warning.SetActive(false);
        }
        if (this.player.stamina < 10f) //poorly made, like my health irl
        {
            this.warning.SetActive(true);
			this.sliderfill.GetComponent<Image>().color = new Color(172f / 255f, 44f / 255f, 9f / 255f, 1f);
			this.sprintBar.GetComponent<RawImage>().color = Color.red;
			this.warning.GetComponent<TMP_Text>().color = Color.red;
            this.jebaneST.SetActive(true);
        }
        else if (this.player.stamina >= 0f)
        {
            int num = Mathf.RoundToInt(this.player.stamina);
            if (this.player.stamina < (float)num)
            {
                num--;
            }
            this.warning.SetActive(true);
            if (num >= 11)
            {
                this.sliderfill.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.822f);
                this.sprintBar.GetComponent<RawImage>().color = new Color(1f, 1f, 1f, 0.822f);
                this.warning.GetComponent<TMP_Text>().color = new Color(1f, 1f, 1f, 1f);
                this.warning.GetComponent<TMPro.TMP_Text>().text = num.ToString();
                this.jebaneST.SetActive(false);
            }
        }
        if (this.player.gameOver)
        {
            if (this.mode == "endless" && this.notebooks > PlayerPrefs.GetInt("HighBooks") && !this.highScoreText.activeSelf)
            {   
                this.highScoreText.SetActive(true);
            }
            Time.timeScale = 0f;
            this.gameOverDelay -= Time.unscaledDeltaTime * 0.5f;
            this.camera.farClipPlane = this.gameOverDelay * 400f; //Set camera farClip 
            this.audioDevice.PlayOneShot(this.aud_buzz);
            if (PlayerPrefs.GetInt("Rumble") == 1)
            {
                //i forgor
            }
            if (this.gameOverDelay <= 0f)
            {
                if (this.mode == "endless")
                {
                    if (this.notebooks > PlayerPrefs.GetInt("HighBooks"))
                    {
                        PlayerPrefs.SetInt("HighBooks", this.notebooks);
                    }
                    PlayerPrefs.SetInt("CurrentBooks", this.notebooks);
                }
                Time.timeScale = 1f;
                SceneManager.LoadScene("GameOver");
            }
        }
        if (this.finaleMode && !this.audioDevice.isPlaying && this.exitsReached == 3)
        {
            this.audioDevice.clip = this.aud_MachineLoop;
            this.audioDevice.loop = true;
            this.audioDevice.Play();
        }
        this.fuckyou();
        this.checkforallnotebookhuj();
        this.checkspeedshit();
        if (timeout || finaleMode)
        {
            RenderSettings.skybox.SetFloat("_Rotation", Time.time * 10f);
        }
        this.targetNotebooksText.text = this.targetNotebooks.ToString();
    }

    private void fuckyou()
    {
        if ((this.mode == "hard" || this.mode == "fasthard" || this.mode == "ultrahard") && this.notebooks == 14 && !this.finaleMode)
        {
            this.notebooks2ndround.SetActive(true);
        }
        else if (this.mode == "random" && this.notebooks >= this.targetNotebooks && !this.finaleMode)
        {
            this.ActivateFinaleMode();
        }
    } // yes i was too lazy to fix it normaly, pak you bradar
     //huj was w dupe 

    private void checkforallnotebookhuj() //this checks norebooks, WHY, cuz i have enough of fucking with this code, KURWAAAAAAAAAAAAAAAAAAAAA
    {
        if ((this.mode == "hard" || this.mode == "fasthard" || this.mode == "ultrahard") && this.notebooks == 26 && !this.finaleMode) //zobaczymy jak bardzo wlasnie spierdolilem cala gre
        {
            this.ActivateFinaleMode();
        }
        else if ((this.mode == "story" || this.mode == "fast" || this.mode == "speedrun") && this.notebooks >= 14 && !this.finaleMode)
        {
            this.ActivateFinaleMode();
        }
    }

    public void checkspeedshit()
    {
        if (this.mode == "speedrun" && this.notebooks >= 14 && !finaleMode)
        {
            this.ActivateFinaleMode();
        }
    }

    public void UpdateNotebookCount()
    {
        bool hasTarget = true;
        if (this.mode == "story" || this.mode == "fast" || this.mode == "storywithtime" || this.mode == "speedrun")//uhh aleast this works no
        {
            targetNotebooks = 14;
            this.notebookCount.text = this.notebooks.ToString();
        }
        else if (this.mode == "hard" || this.mode == "fasthard" || this.mode == "ultrahard") 
        {
            this.targetNotebooks = 26;
            this.notebookCount.text = this.notebooks.ToString();
            if (this.mode == "ultrahard")
            {
                if (UnityEngine.Random.Range(0, 10000) == 0)
                {
                    targetNotebooks = 31;
                }
            }
        }
        else if (this.mode == "endless")
        {
            hasTarget = false;
            this.notebookCount.text = this.notebooks.ToString();
        }
        else if (this.mode == "random")
        {
            if (!this.rolledRandom)
            {
                this.targetNotebooks = UnityEngine.Random.Range(4, 14);
                this.rolledRandom = true;
            }
            this.notebookCount.text = this.notebooks.ToString();
            return;
        }
        else if (hasTarget && this.notebooks >= targetNotebooks && !this.finaleMode && (this.mode == "story" || this.mode == "fast"))
        {
            this.ActivateFinaleMode();
            this.escapeMusic.Play();
        }
        else if (this.notebooks == 14 && this.mode == "hard")
        {
            //this.REEEEEEEEEEEPEAtHardMode();
            this.notebooks2ndround.SetActive(true);
        }
        else if (this.notebooks == 26 && (this.mode == "hard" || this.mode == "hardlazy"))
        {
            this.ActivateFinaleMode();
            this.escapeMusic.Play();
        }
    }

    public void CollectNotebook()
    {
        this.notebooks++;
        this.UpdateNotebookCount();
        if (this.mode == "story" || this.mode == "endless")
        {
            baldiScrpt.speed += 0.5f;
        }
        else if (this.mode == "hard" || this.mode == "ultrahard" || this.mode == "fasthard")
        {
            baldiScrpt.speed += 1f;
        }
        else if (this.mode == "random" || this.mode == "speedrun")
        {
            baldiScrpt.speed += UnityEngine.Random.Range(0.2f, 1f);
        }
        scorescript.AddScore(notebookamount);
    }

    //an actual debug menu, zajebiscie
    public void infiniteitems()
    {
        infiniteit = true;
    }

    public void LockMouse()
    {
        if (!this.learningActive)
        {
            this.cursorController.LockCursor(); 
            this.mouseLocked = true;
            this.reticle.SetActive(true);
        }
    }

    public void UnlockMouse()
    {
        this.cursorController.UnlockCursor();
        this.mouseLocked = false;
        this.reticle.SetActive(false);
    }

    public void PauseGame()
    {
        if (!this.learningActive)
        {
            {
                this.UnlockMouse();
            }
            Time.timeScale = 0f;
            this.gamePaused = true;
            this.pauseMenu.SetActive(true);
        }
    }

    public void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void RestartGame()
    {
        SceneManager.LoadScene("School");
    }

    public void UnpauseGame()
    {
        Time.timeScale = 1f;
        this.gamePaused = false;
        this.pauseMenu.SetActive(false);
        this.LockMouse();
    }

    public void ActivateSpoopMode()
    {
        if (this.mode == "story" || this.mode == "fast" || this.mode == "endless" || this.mode == "random" || this.mode == "speedrun")
        {
            this.spoopMode = true;
            this.entrance_0.Lower();
            this.entrance_1.Lower();
            this.entrance_2.Lower();
            this.entrance_3.Lower();
            this.baldiTutor.SetActive(false);
            this.baldi.SetActive(true);
            this.principal.SetActive(true);
            this.crafters.SetActive(true);
            this.playtime.SetActive(true);
            this.gottaSweep.SetActive(true);
            this.bully.SetActive(true);
            this.firstPrize.SetActive(true);
            this.audioDevice.PlayOneShot(this.aud_Hang);
            this.learnMusic.Stop();
            this.schoolMusic.Stop();
            if (this.finaleMode) return;
        }
        if (this.mode == "hard" || this.mode == "hardlazy")
        {
            this.spoopMode = true;
            this.entrance_0.Lower();
            this.entrance_1.Lower();
            this.entrance_2.Lower();
            this.entrance_3.Lower();
            this.baldiTutor.SetActive(false);
            this.baldi.SetActive(true);
            //this.principal.SetActive(true);
            this.principalH.SetActive(true);
            this.crafters.SetActive(true);
            //this.playtime.SetActive(true);
            this.playtimeH.SetActive(true);
            this.gottaSweep.SetActive(true);
            this.bully.SetActive(true);
            //this.firstPrize.SetActive(true);
            this.firstPrizeH.SetActive(true);
            this.audioDevice.PlayOneShot(this.aud_Hang);
            this.learnMusic.Stop();
            this.schoolMusic.Stop();
        }
        else if (this.mode == "freerun" || this.mode == "explorer")
        {
            this.baldi.SetActive(false);
        }
        else if (this.mode == "explorer")
        {
            this.characters.SetActive(false);
        }
    }

    private void ActivateFinaleMode()
    {   
        this.entrance_0.Raise();
        this.entrance_1.Raise();
        this.entrance_2.Raise();
        this.entrance_3.Raise();
        this.spoopMode = true; 
        this.finaleMode = true;
        if (!timeout)
        {
            if (PlayerPrefs.GetInt("Rumble") == 1)
            {
                this.audioDevice.PlayOneShot(this.aud_escapesomg);
            }
        }
    }

    public void ActivateTimeOut()
    {
        timeout = true;
        this.timeouttimer.SetActive(true);
        this.timeoutesc.SetActive(true);
        RenderSettings.ambientLight = new Color(0.03f, 0.03f, 0.04f);
        this.playerFlashLight.SetActive(true);
        this.Timer.SetActive(false);
        this.audioDevice.Stop();
        RenderSettings.skybox = TimeOutSkybox;
    }

    public void GetAngry(float value)
    {
        if (!this.spoopMode && !this.finaleMode)
        {
            this.ActivateSpoopMode();
        }
        this.baldiScrpt.GetAngry(value);
    }

    public void ActivateLearningGame()
    {
        this.learningActive = true;
        this.UnlockMouse();
        this.tutorBaldi.Stop();
        if (!this.spoopMode)
        {
            this.schoolMusic.Stop();
            this.learnMusic.Play();
        }
    }

    public void DeactivateLearningGame(GameObject subject)
    {
        this.camera.cullingMask = this.cullingMask;
        this.learningActive = false;
        UnityEngine.Object.Destroy(subject);
        this.LockMouse();
        if (this.player.stamina < 100f)
        {
            this.player.stamina = 100f;
        }
        if (!this.spoopMode)
        {
            this.schoolMusic.Play();
            this.learnMusic.Stop();
        }
        if (this.notebooks == 1 & !this.spoopMode) //did u eve play the fucking original
        {
            this.quarter.SetActive(true);
            this.tutorBaldi.PlayOneShot(this.aud_Prize);
        }
    }


    private void IncreaseItemSelection()
	{
		this.itemSelected++;
		if (this.itemSelected > 4)
        {
			this.itemSelected = 0;
		}
        this.itemSelect.anchoredPosition = new Vector3((float)this.itemSelectOffset[this.itemSelected], 23f, 0f); //Moves the item selector background(the red rectangle)
		this.UpdateItemName();
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x000223C4 File Offset: 0x000207C4
	private void DecreaseItemSelection()
	{
		this.itemSelected--;
		if (this.itemSelected < 0)
        {
			this.itemSelected = 4;
		}
        this.itemSelect.anchoredPosition = new Vector3((float)this.itemSelectOffset[this.itemSelected], 23f, 0f); //Moves the item selector background(the red rectangle)
		this.UpdateItemName();
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x00022425 File Offset: 0x00020825
	private void UpdateItemSelection()
	{
		this.itemSelect.anchoredPosition = new Vector3((float)this.itemSelectOffset[this.itemSelected],23f, 0f); //Moves the item selector background(the red rectangle)
		this.UpdateItemName();
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x0002245C File Offset: 0x0002085C
	public void CollectItem(int item_ID)
	{
		//this.audioDevice.PlayOneShot(this.aud_ItemPickup);
		if (this.item[0] == 0)
		{
			this.item[0] = item_ID; //Set the item slot to the Item_ID provided
			this.itemSlot[0].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
		}
		else if (this.item[1] == 0)
		{
			this.item[1] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[1].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
        }
		else if (this.item[2] == 0)
		{
			this.item[2] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[2].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
        }
		else if (this.item[3] == 0)
		{
			this.item[3] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[3].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
        }
		else if (this.item[4] == 0)
		{
			this.item[4] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[4].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
        }
		else //This one overwrites the currently selected slot when your inventory is full
		{
			this.item[this.itemSelected] = item_ID;
			this.itemSlot[this.itemSelected].texture = this.itemTextures[item_ID];
		}
		this.UpdateItemName();
	}

    public void UseItem()
    {
        if (this.item[this.itemSelected] != 0)
        {
            if (this.item[this.itemSelected] == 1)
            {
                this.player.health+=UnityEngine.Random.Range(11, 30); //im dumb, im really fucking dumb
                this.player.stamina = this.player.maxStamina * 4f;
                this.ResetItem();
            }
            else if (this.item[this.itemSelected] == 2)
            {
                Ray ray = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit;
                if (Physics.Raycast(ray, out raycastHit) && (raycastHit.collider.tag == "SwingingDoor" & Vector3.Distance(this.playerTransform.position, raycastHit.transform.position) <= 10f))
                {
                    raycastHit.collider.gameObject.GetComponent<SwingingDoorScript>().LockDoor(15f);
                    this.ResetItem();
                }
            }
            else if (this.item[this.itemSelected] == 3)
            {
                Ray ray2 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit2;
                if (Physics.Raycast(ray2, out raycastHit2) && (raycastHit2.collider.tag == "Door" & Vector3.Distance(this.playerTransform.position, raycastHit2.transform.position) <= 10f))
                {
                    DoorScript component = raycastHit2.collider.gameObject.GetComponent<DoorScript>();
                    if (component.DoorLocked)
                    {
                        component.UnlockDoor();
                        component.OpenDoor();
                        this.ResetItem();
                    }
                }
            }
            else if (this.item[this.itemSelected] == 4)
            {
                scorescript.AddScore(bsodaAmount);
                UnityEngine.Object.Instantiate<GameObject>(this.bsodaSpray, this.playerTransform.position, this.cameraTransform.rotation);
                this.ResetItem();
                this.player.ResetGuilt("drink", 1f);
                this.audioDevice.PlayOneShot(this.aud_Soda);
            }
            else if (this.item[this.itemSelected] == 5)
            {
                Ray ray3 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit3;
                if (Physics.Raycast(ray3, out raycastHit3))
                {
                    if (raycastHit3.collider.name == "BSODAMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        this.ResetItem();
                        this.CollectItem(4);
                    }
                    else if (raycastHit3.collider.name == "ZestyMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        this.ResetItem();
                        this.CollectItem(1);
                    }
                    else if (raycastHit3.collider.name == "PowderMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        this.ResetItem();
                        this.CollectItem(11);
                    }
                    else if (raycastHit3.collider.name == "RandomItemMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
					{
						this.ResetItem();
						this.CollectItem(UnityEngine.Random.Range(1, 12));
					}
                    else if (raycastHit3.collider.name == "PayPhone" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        raycastHit3.collider.gameObject.GetComponent<TapePlayerScript>().Play();
                        this.ResetItem();
                    }
                }
            }
            else if (this.item[this.itemSelected] == 6)
            {
                Ray ray4 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit4;
                if (Physics.Raycast(ray4, out raycastHit4) && (raycastHit4.collider.name == "TapePlayer" & Vector3.Distance(this.playerTransform.position, raycastHit4.transform.position) <= 10f))
                {
                    raycastHit4.collider.gameObject.GetComponent<TapePlayerScript>().Play();
                    this.ResetItem();
                }
            }
            else if (this.item[this.itemSelected] == 7)
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.alarmClock, this.playerTransform.position, this.cameraTransform.rotation);
                gameObject.GetComponent<AlarmClockScript>().baldi = this.baldiScrpt;
                this.ResetItem();
            }
            else if (this.item[this.itemSelected] == 8)
            {
                Ray ray5 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit5;
                if (Physics.Raycast(ray5, out raycastHit5) && (raycastHit5.collider.tag == "Door" & Vector3.Distance(this.playerTransform.position, raycastHit5.transform.position) <= 10f))
                {
                    raycastHit5.collider.gameObject.GetComponent<DoorScript>().SilenceDoor();
                    this.ResetItem();
                    this.audioDevice.PlayOneShot(this.aud_Spray);
                }
            }
            else if (this.item[this.itemSelected] == 9)
            {
                Ray ray6 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit6;
                if (Physics.Raycast(ray6, out raycastHit6) && raycastHit6.collider.name == "1st Prize")
                {
                    this.firstPrizeScript.GoCrazy();
                    this.ResetItem();
                    this.audioDevice.PlayOneShot(this.aud_bobnothappy);
                }
            }//po co ja to daje tu
            else if (this.item[this.itemSelected] == 10)
            {
                this.player.ActivateBoots();
                base.StartCoroutine(this.BootAnimation());
                this.ResetItem();
            }
            else if (this.item[this.itemSelected] == 11) //the "magic" powder you have been sniffing also makes you fast af
            {
                this.ResetItem();
                base.StartCoroutine(Speed());
                Player.walkSpeed *= 1.6f;
                Player.runSpeed *= 1.58f;
                this.audioDevice.PlayOneShot(this.aud_Snif);
                this.player.stamina = this.player.maxStamina * 4f;
                this.efect.SetActive(true);
                this.player.health+=UnityEngine.Random.Range(5, 9); //im dumb, im really fucking dumb
            }
            else if (this.item[this.itemSelected] == 12)//1 dolla dolla
            {
                Ray ray3 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit3;
                if (Physics.Raycast(ray3, out raycastHit3))
                {
                    if (raycastHit3.collider.name == "BSODAMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        this.ResetItem();
                        this.CollectItem(4);
                    }
                    else if (raycastHit3.collider.name == "ZestyMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        this.ResetItem();
                        this.CollectItem(1);
                    }
                    else if (raycastHit3.collider.name == "PowderMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        this.ResetItem();
                        this.CollectItem(11);
                    }
                    else if (raycastHit3.collider.name == "PayPhone" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        raycastHit3.collider.gameObject.GetComponent<TapePlayerScript>().Play();
                        this.ResetItem();
                    }
                    else if (raycastHit3.collider.name == "RandomItemMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
					{
						this.ResetItem();
						this.CollectItem(UnityEngine.Random.Range(1, 12));
					}
                }
            }
        }
    }
    //and yes ari, craldi scripts are stil in this mother fuckin mod, update, they arent
    public IEnumerator Speed()
    {
        yield return new WaitForSeconds(UnityEngine.Random.Range(90, 121)); //from a random tutorial....
        Player.walkSpeed = 16.8f;
        Player.runSpeed = 20.69f;
    }

    private IEnumerator BootAnimation()
    {
        float time = 15f;
        float height = 375f;
        Vector3 position = default(Vector3);
        this.boots.gameObject.SetActive(true);
        while (height > -375f)
        {
            height -= 375f * Time.deltaTime;
            time -= Time.deltaTime;
            position = this.boots.localPosition;
            position.y = height;
            this.boots.localPosition = position;
            yield return null;
        }
        position = this.boots.localPosition;
        position.y = -375f;
        this.boots.localPosition = position;
        this.boots.gameObject.SetActive(false);
        while (time > 0f)
        {
            time -= Time.deltaTime;
            yield return null;
        }
        this.boots.gameObject.SetActive(true);
        while (height < 375f)
        { //not all code pasted in
            height += 375f * Time.deltaTime;
            position = this.boots.localPosition;
            position.y = height;
            this.boots.localPosition = position;
            yield return null;
        }
        position = this.boots.localPosition;
    }


    public void ResetItem()
	{
		this.item[this.itemSelected] = 0;
		this.itemSlot[this.itemSelected].texture = this.itemTextures[0];
		this.UpdateItemName();
	}

	public void LoseItem(int id)
	{
		this.item[id] = 0;
		this.itemSlot[id].texture = this.itemTextures[0];
		this.UpdateItemName();
	}

	private void UpdateItemName()
	{
		this.itemText.text = this.itemNames[this.item[this.itemSelected]];
    }

	public void ExitReached()
	{
		notebookCount.text = (exitsReached + 1).ToString() + "/" + exitsToCollect.ToString();
		this.exitsReached++;
		if (this.exitsReached == 1)
		{
			this.audioDevice.PlayOneShot(this.aud_Switch, 0.8f);
			this.ExitText.SetActive(true);
			this.nottbok.SetActive(false);
        }
		if (this.exitsReached == 2) //Play a sound
		{
			this.principal.SetActive(false); //Turns off Principal
            this.firstPrize.SetActive(false); //Turns off First Prize
			this.versusbar.SetActive(false); //Turns off the versus bar
            this.playtime.SetActive(false); //Turns off Playtime
			this.gottaSweep.SetActive(false); //Turns off Gotta Sweep
			this.bully.SetActive(false); //Turns off Bully
            this.audioDevice.PlayOneShot(this.aud_Switch, 0.8f);
        }
		if (this.exitsReached == 3) //Bro why
		{
            this.audioDevice.PlayOneShot(this.aud_Switch, 0.8f);
        }
        if (this.exitsReached == 4) //im useless
        {
			this.UnlockMouse();
        }
    }

	public void DespawnCrafters()
	{
		this.crafters.SetActive(false); // idi nahui stupid sock
	}

    [Header("Main Shit")]
    public CursorControllerScript cursorController;
	public PlayerScript player;
	public Transform playerTransform;
	public Transform cameraTransform;
	public new Camera camera;
	private int cullingMask;
	public EntranceScript entrance_0;
	public EntranceScript entrance_1;
	public EntranceScript entrance_2;
	public EntranceScript entrance_3;
	public GameObject baldiTutor;
	public GameObject baldi;
    public BaldiScript baldiScrpt;
	public AudioClip aud_Prize;
	public AudioClip aud_PrizeMobile;
	public AudioClip aud_AllNotebooks;
	public GameObject principal;
	public GameObject crafters;
	public GameObject playtime;
	public PlaytimeScript playtimeScript;
	public GameObject gottaSweep;
	public GameObject bully;
	public GameObject firstPrize;
	public GameObject TestEnemy;
	public FirstPrizeScript firstPrizeScript;
	public GameObject quarter;
	public AudioSource tutorBaldi;
	public RectTransform boots;
	public string mode;
	public int notebooks;
	public GameObject[] notebookPickups;
	public int failedNotebooks;
	public bool spoopMode;
	public bool finaleMode;
	public bool debugMode;
	public bool mouseLocked;
	public int exitsReached;
	public int itemSelected;
	public int[] item = new int[9];
	public RawImage[] itemSlot = new RawImage[9];
	public string[] itemNames = new string[]
	{
		"Nothing",
		"Zesty Bar",
		"Lock",
		"Keys",
		"BSODEA",
		"Quarter",
		"Reset",
		"Alarm Clock",
		"WD-39",
		"Scissors",
		"BBoots",
		"Magic Powder",
        "1$",
	};

    public int exitsToCollect = 4;
    public TMP_Text itemText;
    public UnityEngine.Object[] items = new UnityEngine.Object[12];
	public Texture[] itemTextures = new Texture[12];
    public bool infiniteit;
	public GameObject bsodaSpray;
	public GameObject alarmClock;
	public TMP_Text notebookCount;
	public GameObject pauseMenu;
	public GameObject highScoreText;
	public GameObject warning;
	public GameObject reticle;
	public RectTransform itemSelect;
	public float[] itemSelectOffset;
	public bool gamePaused;
	private bool learningActive;
	private float gameOverDelay;
	public AudioSource audioDevice;
	public AudioClip aud_Soda;
	public AudioClip aud_Spray;
	public AudioClip aud_buzz;
	public AudioClip aud_Hang;
	public AudioClip aud_MachineQuiet;
	public AudioClip aud_MachineStart;
	public AudioClip aud_MachineRev;
	public AudioClip aud_MachineLoop;
	public AudioClip aud_Switch;
	public AudioSource schoolMusic;
	public AudioSource learnMusic;
    public AudioSource escapeMusic;
    public PlayerScript Player;
	public AudioClip aud_Snif;
    public AudioClip SchoolhouseEscape; //it broke like 14 times in a row
	public AudioClip aud_escapesomg;// i want to kms
    public AudioClip aud_Shot;
    public AudioClip aud_bobnothappy;
	public GameObject versusbarwiths;
    public GameObject versusbar;
	public GameObject ExitText;
	public GameObject nottbok;
	public GameObject Phone;
    //public int bsodaAmount;
    public Coroutine moveCoroutine;
	public GameObject shaldinottoohappy;
    public GameObject efect;
    public Material spookySkyboxMaterial;
	//public GameObject whythefuckdidyoucollect69notebooks;
    /*[Header("Double Trouble")]
    public GameObject cralditutor;
    public GameObject craldi;
    public GameObject doubletroublethings;
    public NormalBaldiMove NormalBaldiMove;*/
    //public GameObject c4;                     // i might be kinda stupid for that but alteast it doesnt looks like a 2004 game anymore
    //public GameObject c4soundOBJ;             // i mean like csgo itself is like 14 years old BUT STILL
    //public AudioClip aud_Scroll;              // i love its hud so since im a litle stealer, and a thief ITS MINE NOW MUHAHAHAHAHAHAHAHHA
    public GameObject REEEEEEEEEEEPEAtHardModeText;
    public GameObject notebooks2ndround;
    public GameObject another12books;
    public GameObject playtimeH;
    public GameObject principalH;
    public GameObject firstPrizeH;
    public int targetNotebooks = 14;
    private bool rolledRandom = false;
	public RawImage sprintBar;
	public Image sliderfill;
    public GameObject jebaneST;
	public AudioClip aud_ItemPickup;
	public GameObject detailtext;
	public GameObject detailtextnoteboos;
    public GameObject Timer;
    public GameObject timeouttimer;
    ///public AudioClip aud_timeout;
    public GameObject playerFlashLight;
    public GameObject timeoutesc;
    public GameObject timerup;
    public bool timeout;
    public Material TimeOutSkybox;
    public ScoringScript scorescript;  
    public int bsodaAmount;
    public int notebookamount;
    public GameObject characters; 
    public TMP_Text targetNotebooksText;
   // public TMP_Text texttargetNotebooks;
}