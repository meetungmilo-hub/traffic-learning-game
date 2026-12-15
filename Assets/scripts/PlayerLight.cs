using UnityEngine;
using System.Collections;

public class PlayerLights : MonoBehaviour
{
    [Header("Debug Mode (โหมดตรวจสอบ)")]
    public GameObject leftLightObj;
    public GameObject rightLightObj;
    public float steeringThreshold = 0.1f;

    [Header("การตั้งค่าไฟกระพริบ")]
    public float blinkSpeed = 0.2f; // ความเร็วกระพริบ

    // ตัวแปรจับเวลา
    private float turnTimer = 0f;
    private float timeToConfirm = 0.5f;

    // สถานะ
    public bool isLeftOn = false;
    public bool isRightOn = false;
    private Coroutine currentBlinker; // ตัวเก็บสถานะการกระพริบ

    void Update()
    {
        // 1. เช็คปุ่มกดไฟเลี้ยว
        if (Input.GetKeyDown(KeyCode.Q)) { Debug.Log("กด Q แล้ว"); ToggleLeft(); }
        if (Input.GetKeyDown(KeyCode.E)) { Debug.Log("กด E แล้ว"); ToggleRight(); }

        // 2. เช็คการหักพวงมาลัย
        CheckTurnSignal();
    }

    void CheckTurnSignal()
    {
        float steer = Input.GetAxis("Horizontal");

        // ถ้ามีการหักพวงมาลัย
        if (Mathf.Abs(steer) > steeringThreshold)
        {
            turnTimer += Time.deltaTime;

            // ถ้าหักค้างไว้นานพอ
            if (turnTimer > timeToConfirm)
            {
                // กรณีเลี้ยวซ้าย
                if (steer < -steeringThreshold)
                {
                    if (!isLeftOn) TriggerPenalty("เลี้ยวซ้ายไม่เปิดไฟ");
                }
                // กรณีเลี้ยวขวา
                else if (steer > steeringThreshold)
                {
                    if (!isRightOn) TriggerPenalty("เลี้ยวขวาไม่เปิดไฟ");
                }
            }
        }
        else
        {
            turnTimer = 0; // รีเซ็ตเวลาเมื่อคืนพวงมาลัย
        }
    }

    void TriggerPenalty(string reason)
    {
        if (GameManager.instance == null)
        {
            Debug.LogError("!!! หา GameManager ไม่เจอ !!!");
        }
        else
        {
            Debug.Log(">>> จับกุมสำเร็จ: " + reason);
            // แก้ชื่อฟังก์ชันให้ตรงกับ GameManager (DeductScore)
            GameManager.instance.Debugscore(5);
        }

        turnTimer = 0; // รีเซ็ตเวลาไม่ให้หักรัวๆ
    }

    // --- ส่วนควบคุมไฟกระพริบ (ที่หายไป ผมเติมให้แล้วครับ) ---

    void ToggleLeft()
    {
        // ถ้าขวาเปิดอยู่ ให้ปิดขวาก่อน
        if (isRightOn) StopLights();

        isLeftOn = !isLeftOn;

        if (isLeftOn)
        {
            // สั่งเริ่มกระพริบ
            if (currentBlinker != null) StopCoroutine(currentBlinker);
            currentBlinker = StartCoroutine(Blink(leftLightObj));
        }
        else
        {
            StopLights();
        }
    }

    void ToggleRight()
    {
        // ถ้าซ้ายเปิดอยู่ ให้ปิดซ้ายก่อน
        if (isLeftOn) StopLights();

        isRightOn = !isRightOn;

        if (isRightOn)
        {
            // สั่งเริ่มกระพริบ
            if (currentBlinker != null) StopCoroutine(currentBlinker);
            currentBlinker = StartCoroutine(Blink(rightLightObj));
        }
        else
        {
            StopLights();
        }
    }

    void StopLights()
    {
        if (currentBlinker != null) StopCoroutine(currentBlinker);

        // ปิดไฟทั้งสองข้าง
        if (leftLightObj) leftLightObj.SetActive(false);
        if (rightLightObj) rightLightObj.SetActive(false);

        isLeftOn = false;
        isRightOn = false;
    }

    // ฟังก์ชันทำให้ไฟกระพริบ (Coroutine)
    IEnumerator Blink(GameObject obj)
    {
        // ตรวจสอบกัน Error ว่ามีไฟให้กระพริบไหม
        if (obj == null) yield break;

        while (true)
        {
            obj.SetActive(true);
            yield return new WaitForSeconds(blinkSpeed);
            obj.SetActive(false);
            yield return new WaitForSeconds(blinkSpeed);
        }
    }
}