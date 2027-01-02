
using UnityEngine;
using System.Collections.Generic;

public class PickupScript : MonoBehaviour
{
   private static Dictionary<int, Sprite> cachedSprites =
        new Dictionary<int, Sprite>();

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0) ||
            Time.timeScale == 0f ||
            lastPickupFrame == Time.frameCount)
            return;

        Ray ray = Camera.main.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        GameObject pickup = hit.transform.gameObject;

        if (Vector3.Distance(player.position, pickup.transform.position) >= 10f)
            return;

        // Currency pickups
        if (pickup.name == "Pickup_Quarter")
        {
            cs.AddCurrency();
            pickup.SetActive(false);
            lastPickupFrame = Time.frameCount;
            return;
        }

        if (pickup.name == "Dollar")
        {
            cs.AddCurrencyDollar();
            pickup.SetActive(false);
            lastPickupFrame = Time.frameCount;
            return;
        }

        int ID = GetItemID(pickup.name);

        if (ID <= 0 ||
            ID >= gc.itemTextures.Length ||
            ID >= gc.itemNames.Length ||
            gc.itemTextures[ID] == null)
            return;

        // If a slot is empty, collect normally.
        for (int i = 0; i < gc.item.Length; i++)
        {
            if (gc.item[i] == 0)
            {
                gc.CollectItem(ID);
                pickup.SetActive(false);
                lastPickupFrame = Time.frameCount;
                return;
            }
        }

        // Inventory is full, swap the selected item.
        int oldID = gc.item[gc.itemSelected];

        SpriteRenderer sr =
            pickup.GetComponentInChildren<SpriteRenderer>();

        if (sr == null ||
            oldID <= 0 ||
            oldID >= gc.itemTextures.Length)
            return;

        // Create and cache the dropped item's sprite.
        if (!cachedSprites.ContainsKey(oldID))
        {
            Texture2D tex = gc.itemTextures[oldID] as Texture2D;

            if (tex == null)
                return;

            cachedSprites[oldID] = Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f
            );
        }

        // Collect the new item and leave the old one on the ground.
        gc.CollectItem(ID);

        sr.sprite = cachedSprites[oldID];
        pickup.name = "DroppedItem_" + oldID;

        lastPickupFrame = Time.frameCount;
    }

    private int GetItemID(string itemName)
    {
        // Allow previously dropped items to be picked up again.
        if (itemName.StartsWith("DroppedItem_"))
        {
            if (int.TryParse(itemName.Substring(12), out int ID))
                return ID;
        }

        switch (itemName)
        {
            case "Pickup_EnergyFlavoredZestyBar": return 1;
            case "Pickup_YellowDoorLock": return 2;
            case "Pickup_Key": return 3;
            case "Pickup_BSODA": return 4;
            case "Pickup_Tape": return 6;
            case "Pickup_AlarmClock": return 7;
            case "Pickup_WD-3D": return 8;
            case "Pickup_SafetyScissors": return 9;
            case "Pickup_BigBoots": return 10;
            case "Pickup_MagicPowder": return 11;
			case "Pickup_M4A1-S": return 13;

            default: return 0;
        }
    }
	public GameControllerScript gc;
    public Transform player;
    public CurrencyScript cs;
    private static int lastPickupFrame = -1;
}
       
           

