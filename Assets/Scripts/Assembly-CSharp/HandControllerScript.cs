using UnityEngine;

public class HandControllerScript : MonoBehaviour
{
    private void Update()
    {
        if (this.player.cc.velocity.magnitude > 0.1f)
        {
            this.hands.SetTrigger("Walking");
            this.hands.ResetTrigger("Idle");
            this.hands.speed = this.player.currentSpeed / 15f;
            this.isWalking = true;
        }
        else
        {
            this.hands.ResetTrigger("Walking");
            this.hands.SetTrigger("Idle");
            this.hands.speed = 1f;
            this.isWalking = false;
        }
    }

    public Animator hands;
    public PlayerScript player;
    public bool isWalking;
}