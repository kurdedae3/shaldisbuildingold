using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CurrencyScript : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        textMesh.text = Money + "$".ToString();
        if (Money >= 0.25)
        {
            Ray ray3 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
            RaycastHit raycastHit3;
            if (Physics.Raycast(ray3, out raycastHit3))
            {
                if (raycastHit3.collider.name == "BSODAMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        Money = Money - 0.25;
                        this.gc.CollectItem(4);
                    }
                }
                else if (raycastHit3.collider.name == "ZestyMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        Money = Money - 0.25;
                        this.gc.CollectItem(1);
                    }
                }
                else if (raycastHit3.collider.name == "PayPhone" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        this.Money -= 0.25;
                        this.gc.ResetItem();

                    }
                }
                else if (raycastHit3.collider.name == "PowderMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        this.Money -= 0.25;
                        this.gc.CollectItem(11);
                    }
                }
                else if (raycastHit3.collider.name == "RandomItemMachine" & Vector3.Distance(this.playerTransform.position, raycastHit3.transform.position) <= 10f)
				{
                    if (Input.GetMouseButtonDown(0))
                    {
                        this.Money -= 0.25;
						this.gc.CollectItem(UnityEngine.Random.Range(0, 16));
                    }
						
				}
            }
        }
    }

    public void AddCurrency()
    {
        Money = Money + 0.25;
    }
    public void AddCurrencyDollar()
    {
        Money = Money + 1.00;
    }

    public GameControllerScript gc;
    public TextMeshProUGUI textMesh;
    public Transform playerTransform;
    double Money = 0.00;
}
