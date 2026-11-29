using System;
using UnityEngine;
using UnityEngine.AI;

public class CameraScript : MonoBehaviour
{
    public float bobFrequency = 1.5f, bobIntensity = 0.04f, smoothSettle = 10f, tiltSpeed = 10f;
    private float timer, currentBobAmount, currentTilt, targetTilt;

    public GameObject player;
    public PlayerScript ps;
    public Transform baldi;
    public Vector3 offset;
    public float jumpHeight, velocity, gravity, initVelocity;
    public Vector3 jumpHeightV3;

    private void Start() { this.offset = base.transform.position - this.player.transform.position; }

    private void Update()
    {
        // Handle Tilt Lerping
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, Time.deltaTime * tiltSpeed);
        targetTilt = Mathf.Lerp(targetTilt, 0, Time.deltaTime * 5f);

        if (ps.jumpRope)
        {
            this.velocity -= this.gravity * Time.deltaTime;
            this.jumpHeight += this.velocity * Time.deltaTime;
            if (this.jumpHeight <= 0) { this.jumpHeight = 0; if (Input.GetKeyDown(KeyCode.Space)) this.velocity = initVelocity; }
            this.jumpHeightV3 = new Vector3(0, jumpHeight, 0);
        }

        float speed = new Vector3(ps.cc.velocity.x, 0, ps.cc.velocity.z).magnitude;
        if (speed > 0.1f && !ps.gameOver && !ps.jumpRope)
        {
            timer += Time.deltaTime * (speed * bobFrequency);
            currentBobAmount = Mathf.Sin(timer) * bobIntensity;
        }
        else { timer = 0; currentBobAmount = Mathf.Lerp(currentBobAmount, 0, Time.deltaTime * smoothSettle); }
    }

    private void LateUpdate()
    {
        if (!ps.gameOver)
        {
            base.transform.position = player.transform.position + offset + (ps.jumpRope ? jumpHeightV3 : new Vector3(0, currentBobAmount, 0));

            // Spacebar to look behind
            if (Input.GetKey(KeyCode.Space) && !ps.jumpRope)
            {
                base.transform.rotation = player.transform.rotation * Quaternion.Euler(0f, 180f, currentTilt);
            }
            else
            {
                base.transform.rotation = player.transform.rotation * Quaternion.Euler(0f, 0f, currentTilt);
            }
        }
        else
        {
            // Death Stare Camera Position
            base.transform.position = baldi.position + baldi.forward * 2.5f + Vector3.up * 5f;
            base.transform.LookAt(baldi.position + Vector3.up * 5f);
        }
    }

    public void Shake() { currentTilt = 30f; targetTilt = 0f; }
}