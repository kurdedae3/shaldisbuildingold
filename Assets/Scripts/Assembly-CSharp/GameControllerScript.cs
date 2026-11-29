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
        int[] array = new int[3];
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
        if (this.mode == "endless") //If it is endless mode
        {
            this.baldiScrpt.endless = true;
        }
        if (this.mode == "fast")
        {
            player.walkSpeed *= 2;
            player.runSpeed *= 2;
            baldiScrpt.speed *= 2;
        }
        else if (this.mode == "casmode")
        {
            this.shaldinottoohappy.SetActive(true);
            RenderSettings.skybox = spookySkyboxMaterial;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.fog = true;
            RenderSettings.fogColor = Color.gray;
        }
        else if (this.mode == "hns")
        {
            //this.HideNSeekStuff.SetActive(true); too fucking lazy to add, early 1.5 Betas had this mode
        }
        else if (this.mode == "rush")
        {
            
        }
        /*if (this.mode == "dt") //nope, its gettin added in remade version but aint no way that here
        {
            this.cralditutor.SetActive(true);
            this.doubletroublethings.SetActive(true);
        }  ari will kill me if i add this mode, idk anymore man/wooman....... ari if u see this please tell me if u will kill me if i ever use beta 12 assets
        if (this.mode == "triplequestionmark  /j")
        {
            //nothing im not adding triple trouble lol
        }*/
        this.schoolMusic.Play(); //Play the school music
        this.LockMouse(); //Prevent the mouse from moving
        this.UpdateNotebookCount();
        this.itemSelected = 0;
        this.gameOverDelay = 0.5f;
    }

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
                else if (Input.GetKeyDown(KeyCode.Alpha6))
                {
                    this.itemSelected = 5;
                    this.UpdateItemSelection();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha7))
                {
                    this.itemSelected = 6;
                    this.UpdateItemSelection();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha8))
                {
                    this.itemSelected = 7;
                    this.UpdateItemSelection();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha9)) //minceraft
                {
                    this.itemSelected = 8;
                    this.UpdateItemSelection();
                }
            }
        }
        else
        {
            if (Time.timeScale != 0f)
            {
                Time.timeScale = 0f;
            }
        }
        if (this.player.stamina < 0f & !this.warning.activeSelf)
        {
            this.warning.SetActive(true); //Set the warning text to be visible
        }
        else if (this.player.stamina > 0f & this.warning.activeSelf)
        {
            this.warning.SetActive(false); //Set the warning text to be invisible
        }
        if (this.player.stamina < 0f)
        {
            this.warning.SetActive(true);
            this.warning.GetComponent<TMPro.TMP_Text>().text = "0%";
            this.warning.GetComponent<TMPro.TMP_Text>().fontSize = 35;
        }
        else if (this.player.stamina >= 0f)
        {
            int num = Mathf.RoundToInt(this.player.stamina);
            if (this.player.stamina < (float)num)
            {
                num--;
            }
            this.warning.SetActive(true);
            if (num >= 1)
            {
                this.warning.GetComponent<TMPro.TMP_Text>().text = num.ToString() + "%";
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
    }

    private void UpdateNotebookCount()
    {
        int targetNotebooks = 12;
        bool hasTarget = true;
        if (this.mode == "story" || this.mode == "fast" || this.mode == "dt" || this.mode == "casmode" || this.mode == "hns" || this.mode == "rush")//uhh aleast this works no
        {
            targetNotebooks = 12;
            this.notebookCount.text = this.notebooks.ToString() + "|12";
        }
        else if (this.mode == "endless")
        {
            hasTarget = false;
            this.notebookCount.text = this.notebooks.ToString() + "|inf";
        }
        if (hasTarget && this.notebooks >= targetNotebooks && !this.finaleMode)
        {
            this.ActivateFinaleMode();
        }
        /*if (this.notebooks == 69 & this.mode == "endless") //this shit was added here when i was making 1.1 but i deleted it and put it into .txt
        {
            this.baldi.SetActive(false);
            this.principal.SetActive(false);
            this.crafters.SetActive(false);
            this.playtime.SetActive(false);
            this.gottaSweep.SetActive(false);
            this.bully.SetActive(false);
            this.firstPrize.SetActive(false);
            this.whythefuckdidyoucollect69notebooks.SetActive(false);
            PlayerPrefs.SetInt("sixninenotebook", 1);
        }
        */
    }

    public void CollectNotebook()
    {
        this.notebooks++;
        this.UpdateNotebookCount();
    }

    public void LockMouse()
    {
        if (!this.learningActive)
        {
            this.cursorController.LockCursor(); //this literally explains itself
            this.mouseLocked = true;
            this.reticle.SetActive(true);
        }
    }

    public void UnlockMouse()
    {
        this.cursorController.UnlockCursor(); //Do i need to explain this one?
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
        if (this.mode == "hns")
        {
            //this.ActivateHideNSeekMode();
            this.spoopMode = true;
            this.entrance_0.Lower();
            this.entrance_1.Lower();
            this.entrance_2.Lower();
            this.entrance_3.Lower();
            this.baldiTutor.SetActive(false);
            this.baldi.SetActive(true);
        }
        if (this.mode == "story" || this.mode == "fast" || this.mode == "endless")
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
        if (this.mode == "rush") //totaly didnt stole this one from new cs2 udapte YEAH TOTALY NOT.
        {
            this.spoopMode = true;
            this.entrance_0.Lower();
            this.entrance_1.Lower();
            this.entrance_2.Lower();
            this.entrance_3.Lower();
            this.baldiTutor.SetActive(false);
            this.baldi.SetActive(true);
            this.learnMusic.Stop();
            this.schoolMusic.Stop();
        }
        /*if (this.mode == "dt")
        {
            this.cralditutor.SetActive(false);
            this.craldi.SetActive(true);
        }*/
    }
    /*public void ActivateHideNSeekMode()
    {
        this.spoopMode = true;
        this.entrance_0.Lower();
        this.entrance_1.Lower();
        this.entrance_2.Lower();
        this.entrance_3.Lower();
        this.baldiTutor.SetActive(false);
        this.baldi.SetActive(true);
        //if (this.finaleMode) return;
    }
    /*
     public void ActivateSpoopMode()
     {
         this.spoopMode = true; //Tells the game its time for spooky
         this.entrance_0.Lower(); //Lowers all the exits
         this.entrance_1.Lower();
         this.entrance_2.Lower();
         this.entrance_3.Lower();
         this.baldiTutor.SetActive(false);
         this.baldi.SetActive(true); //Turns on Baldi
         this.principal.SetActive(true); //Turns on Principal
         this.crafters.SetActive(true); //Turns on Crafters
         this.playtime.SetActive(true); //Turns on Playtime
         this.gottaSweep.SetActive(true); //Turns on Gotta Sweep
         this.bully.SetActive(true); //Turns on Bully
         this.firstPrize.SetActive(true); //Turns on First-Prize
         this.audioDevice.PlayOneShot(this.aud_Hang); //Plays the hang sound
         this.learnMusic.Stop(); //Stop all the music
         this.schoolMusic.Stop();
         //this.versusbar.SetActive(true); //Turns off the versus bar,
         //this.versusbarwiths.SetActive(false); //Turns on the versus bar with SHaldi and player on it
         //i deleted the vsbar because it was useless visual
         /*else if (this.notebooks == 2 & this.mode == "dt")
     }
     */

    private void ActivateFinaleMode()
    {
        this.entrance_0.Raise();
        this.entrance_1.Raise();
        this.entrance_2.Raise();
        this.entrance_3.Raise();
        this.spoopMode = true; 
        this.finaleMode = true;
        this.Timer.SetActive(true);
        this.audioDevice.PlayOneShot(this.aud_escapesomg);
        StartCoroutine(FlashLights());
        // RAISE THEM, fuck this bullshit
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

    IEnumerator FlashLights()
    {
        Color startColor = RenderSettings.ambientLight;
        Color targetColor = UnityEngine.Random.ColorHSV(0f, 1f, 1f, 1f, 1f, 1f);
        float duration = 0.5f; // this will make you throw up
        float elapsed = 0f;

        while (true)
        {
            elapsed = 0f;
            startColor = RenderSettings.ambientLight;
            targetColor = UnityEngine.Random.ColorHSV(0f, 1f, 1f, 1f, 1f, 1f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                RenderSettings.ambientLight = Color.Lerp(startColor, targetColor, elapsed / duration);
                yield return null;
            }
        }
    }


    private void IncreaseItemSelection()
    {
        this.itemSelected++;
        if (this.itemSelected > 8)
        {
            this.itemSelected = 0;
        }
        Vector3 targetPos = new Vector3((float)this.itemSelectOffset[this.itemSelected], -13f, 0f);
        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveItemSelector(targetPos));
        this.UpdateItemName();
    }

    private void DecreaseItemSelection()
    {
        this.itemSelected--;
        if (this.itemSelected < 0)
        {
            this.itemSelected = 8;
        }
        Vector3 targetPos = new Vector3((float)this.itemSelectOffset[this.itemSelected], -13f, 0f);
        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveItemSelector(targetPos));
        this.UpdateItemName();
    }
    private IEnumerator MoveItemSelector(Vector3 target)
    {
        Vector3 start = itemSelect.anchoredPosition;
        float duration = 0.3f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = 1f - Mathf.Pow(1f - t, 3);
            itemSelect.anchoredPosition = Vector3.Lerp(start, target, t);
            yield return null;

        }
        itemSelect.anchoredPosition = target; // fuh this it broke like 4 times this fucking week
    }

    private void UpdateItemSelection()
    {
        Vector3 targetPos = new Vector3((float)this.itemSelectOffset[this.itemSelected], -13f, 0f);
        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveItemSelector(targetPos));
        this.UpdateItemName();
    }

    public void CollectItem(int item_ID)
    {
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
        else if (this.item[5] == 0)
        {
            this.item[5] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[5].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
        }
        else if (this.item[6] == 0)
        {
            this.item[6] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[6].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
        }
        else if (this.item[7] == 0)
        {
            this.item[7] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[7].texture = this.itemTextures[item_ID]; //Set the item slot's texture to a texture in a list of textures based on the Item_ID
        }
        else if (this.item[8] == 0)
        {
            this.item[8] = item_ID; //Set the item slot to the Item_ID provided
            this.itemSlot[8].texture = this.itemTextures[item_ID];
        }
        else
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
                this.player.stamina = this.player.maxStamina * 2f;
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
            else if (this.item[this.itemSelected] == 11) //the powder you have been sniffing also makes you fast af
            {
                this.ResetItem();
                base.StartCoroutine(Speed());
                Player.walkSpeed *= 2;
                Player.runSpeed *= 2;
                this.audioDevice.PlayOneShot(this.aud_Snif);
                this.player.stamina = this.player.maxStamina * 4f;
                this.efect.SetActive(true);
                /*
                this.hands.SetTrigger("snif");
                this.hands.ResetTrigger("Walking"); // sets walking animation
                this.hands.ResetTrigger("Idle"); // resets idle
                this.hands.ResetTrigger("Use");
                */
            }
            else if (this.item[this.itemSelected] == 12) //i can take a picture wtih giannt samsung phone,giant samsung phone is also tiny kia car
            {
                this.Phone.SetActive(true);
                this.ResetItem();
            }
            else if (this.item[this.itemSelected] == 13) //deleted item (the sniper)
            {
                Ray ray6 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit6;
                if (this.player.jumpRope)
                {
                    this.player.DeactivateJumpRope();
                    this.playtimeScript.Disappoint();
                    this.ResetItem();
                    this.audioDevice.PlayOneShot(this.aud_Shot);
                }
            }
            else if (this.item[this.itemSelected] == 14) //Minecraft 2 real no virus free android 4.4 free robux no hack
            {
                Ray ray6 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
                RaycastHit raycastHit6;
                if (this.player.jumpRope)
                {
                    this.player.DeactivateJumpRope();
                    this.playtimeScript.Disappoint();
                    this.ResetItem();
                    this.audioDevice.PlayOneShot(this.aud_Shot);
                }
            }
            else if (this.item[this.itemSelected] == 15)//1 dolla dolla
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
                }
            }
            /*else if (this.item[this.itemSelected] == 16) //RIP One Polish Złoty, świętujmy to że jeden złoty został usunięty, w huj zbugowany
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
                }
            }*/ 
        }
    }
    //and yes ari, craldi scripts are stil in this mother fuckin mod
    public IEnumerator Speed()
    {
        yield return new WaitForSeconds(100); //from a random tutorial....
        Player.walkSpeed = 18;
        Player.runSpeed = 24;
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
            player.walkSpeed *= 2; //did i just stole thing from SBR 
            player.runSpeed *= 2;
            baldiScrpt.speed *= 2;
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

    public void RushStuff()
    {
        this.c4.SetActive(true);
    }

    public void afterRUSH()
    {
        this.c4soundOBJ.SetActive(true);
    }

	public void DespawnCrafters()
	{
		this.crafters.SetActive(false); // idi nahui stupid sock
	}

	/*public void Fliparoo()
	{
		this.player.height = 6f;
		this.player.fliparoo = 270f;
		this.player.flipaturn = 1f;
		Camera.main.GetComponent<CameraScript>().offset = new Vector3(0f, -1f, 0f);
	}*/

    public void tryingtofixthispieceoffuckingshit()
    {
        if (this.exitsReached==4)
        {
            this.entrance_0.Raise();
            this.entrance_1.Raise();
            this.entrance_2.Raise();
            this.entrance_3.Raise();
        }
    }

    [Header("Main Shit")]

    // Token: 0x040005F7 RID: 1527
    public CursorControllerScript cursorController;

	// Token: 0x040005F8 RID: 1528
	public PlayerScript player;

	//yeah GJ achievements are too hard for me
	//public AchievementManager maneager;

	// Token: 0x040005F9 RID: 1529
	public Transform playerTransform;

	// Token: 0x040005FA RID: 1530
	public Transform cameraTransform;

	// Token: 0x040005FB RID: 1531
	public Camera camera;

	// Token: 0x040005FC RID: 1532
	private int cullingMask;

	// Token: 0x040005FD RID: 1533
	public EntranceScript entrance_0;

	// Token: 0x040005FE RID: 1534
	public EntranceScript entrance_1;

	// Token: 0x040005FF RID: 1535
	public EntranceScript entrance_2;

	// Token: 0x04000600 RID: 1536
	public EntranceScript entrance_3;

	// Token: 0x04000601 RID: 1537
	public GameObject baldiTutor; //fuck you

	// Token: 0x04000602 RID: 1538
	public GameObject baldi;

    // Token: 0x04000603 RID: 1539
    public BaldiScript baldiScrpt;

	// Token: 0x04000604 RID: 1540
	public AudioClip aud_Prize;

	// Token: 0x04000605 RID: 1541
	public AudioClip aud_PrizeMobile;

	// Token: 0x04000606 RID: 1542
	public AudioClip aud_AllNotebooks;           
	//I HATE THE HUD,I HATE IT

	// Token: 0x04000607 RID: 1543
	public GameObject principal;

	// Token: 0x04000608 RID: 1544
	public GameObject crafters;

	// Token: 0x04000609 RID: 1545
	public GameObject playtime;

	// Token: 0x0400060A RID: 1546
	public PlaytimeScript playtimeScript;

	// Token: 0x0400060B RID: 1547
	public GameObject gottaSweep;

	// Token: 0x0400060C RID: 1548
	public GameObject bully;

	// Token: 0x0400060D RID: 1549
	public GameObject firstPrize;

	// Token: 0x0400060D RID: 1549
	public GameObject TestEnemy;

	// Token: 0x0400060E RID: 1550
	public FirstPrizeScript firstPrizeScript;

	// Token: 0x0400060F RID: 1551
	public GameObject quarter;

	// Token: 0x04000610 RID: 1552
	public AudioSource tutorBaldi;

	// Token: 0x04000611 RID: 1553
	public RectTransform boots;

	// Token: 0x04000612 RID: 1554
	public string mode;

	// Token: 0x04000613 RID: 1555 
	public int notebooks;

	// Token: 0x04000614 RID: 1556
	public GameObject[] notebookPickups;

	// Token: 0x04000615 RID: 1557
	public int failedNotebooks;

	// Token: 0x04000616 RID: 1558
	public bool spoopMode;

	// Token: 0x04000617 RID: 1559
	public bool finaleMode;

	// Token: 0x04000618 RID: 1560
	public bool debugMode;

	// Token: 0x04000619 RID: 1561
	public bool mouseLocked;

	// Token: 0x0400061A RID: 1562
	public int exitsReached;

	// Token: 0x0400061B RID: 1563
	public int itemSelected;

	// Token: 0x0400061C RID: 1564
	public int[] item = new int[9];

	// Token: 0x0400061D RID: 1565
	public RawImage[] itemSlot = new RawImage[9];

	// Token: 0x0400061E RID: 1566
	public string[] itemNames = new string[] //AAAAAAAAHHHHHHHHHHHHHHH, this havent been updated since Beta 0.2.2, 
    //hello dear thing, its 1.4.7 already, 25.09.2026
	//why would i even update it, like really, i can just edit it in unity
	{
		"Nothing",
		"Energy flavored Zesty Bar",
		"Yellow Door Lock",
		"Principal's Keys",
		"BSODA",
		"Quarter",
		"Reset",
		"Alarm Clock",
		"WD-NoSquee (Door Type)",
		"Safety Scissors",
		"Big Ol' Boots",
		"Magic Powder"
	};

    public int exitsToCollect = 4;
    public TMP_Text itemText;

    // Token: 0x04000620 RID: 1568
    public UnityEngine.Object[] items = new UnityEngine.Object[12];

	// Token: 0x04000621 RID: 1569
	public Texture[] itemTextures = new Texture[12];

	// Token: 0x04000622 RID: 1570
	public GameObject bsodaSpray;

	// Token: 0x04000623 RID: 1571
	public GameObject alarmClock;

	// Token: 0x04000624 RID: 1572
	public TMP_Text notebookCount;

	// Token: 0x04000625 RID: 1573
	public GameObject pauseMenu;

	// Token: 0x04000626 RID: 1574
	public GameObject highScoreText;

	// Token: 0x04000627 RID: 1575
	public GameObject warning;

	// Token: 0x04000628 RID: 1576
	public GameObject reticle;

	// Token: 0x04000629 RID: 1577
	public RectTransform itemSelect;

	// Token: 0x0400062A RID: 1578
	public int[] itemSelectOffset;

	// Token: 0x0400062B RID: 1579
	public bool gamePaused;

	// Token: 0x0400062C RID: 1580
	private bool learningActive;

	// Token: 0x0400062D RID: 1581
	private float gameOverDelay;

	// Token: 0x0400062E RID: 1582
	public AudioSource audioDevice;

	// Token: 0x0400062F RID: 1583
	public AudioClip aud_Soda;

	// Token: 0x04000630 RID: 1584
	public AudioClip aud_Spray;

	// Token: 0x04000631 RID: 1585
	public AudioClip aud_buzz;

	// Token: 0x04000632 RID: 1586
	public AudioClip aud_Hang;

	// Token: 0x04000633 RID: 1587
	public AudioClip aud_MachineQuiet;

	// Token: 0x04000634 RID: 1588
	public AudioClip aud_MachineStart;

	// Token: 0x04000635 RID: 1589
	public AudioClip aud_MachineRev;

	// Token: 0x04000636 RID: 1590
	public AudioClip aud_MachineLoop;

	// Token: 0x04000637 RID: 1591
	public AudioClip aud_Switch;

	// Token: 0x04000638 RID: 1592
	public AudioSource schoolMusic;

	// Token: 0x04000639 RID: 1593
	public AudioSource learnMusic;

    // Token: 0x04000640 RID: 1594
    public PlayerScript Player;
	
    // Token: 0x04000641 RID: 1595
	public AudioClip aud_Snif;

    // Token: 0x04000642 RID: 1596
    public AudioClip SchoolhouseEscape; //it broke like 14 times in a row
	public AudioClip aud_escapesomg;
	// i want to kms
    public AudioClip aud_Shot;
    // Token: 0x04000639 RID: 1597
    public AudioClip aud_bobnothappy;
	// Token: 0x0400063B RID: 1598
	public GameObject versusbarwiths;
    public GameObject versusbar;
	// Token: 0x0400063C RID: 1599
	public GameObject ExitText;
	public GameObject nottbok;
	// Token: 0x0400063D RID: 1600
	public GameObject Phone;
	// Token: 0x0400063E RID: 1601 
	public GameObject Timer;
	// Token: 0x0400063F RID: 1602
    public int bsodaAmount;
    public Coroutine moveCoroutine;
	public GameObject shaldinottoohappy;
    public GameObject efect;
    //public Animator hands; //hands got obliterated anyways
    /*public GameObject equippingHand;
	public GameObject handHolder;
	public GameObject itemHolder;
	public GameObject equippingHandpick;
	*/
    //KILL MEEEEEEEEEEEEEEEEEEEEEEEEEE
    public Material spookySkyboxMaterial;
	public GameObject whythefuckdidyoucollect69notebooks;
    //public GameObject HideNSeekStuff; //just hide n seek among us refrence stuff
    /*[Header("Double Trouble")]
    public GameObject cralditutor;
    public GameObject craldi;
    public GameObject doubletroublethings;
    public NormalBaldiMove NormalBaldiMove;*/
    //rip this mod. 1.4.7 might not even come out. i have no idea to what add man, please some ideas, I NEED IDEAS PLEASE
    [Header("RUSH thingies")]
    public GameObject c4;
    public GameObject c4soundOBJ;
}