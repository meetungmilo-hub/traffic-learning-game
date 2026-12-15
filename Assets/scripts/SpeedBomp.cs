using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class SpeedBomb : MonoBehaviour

{
    [Header("--- GameOver ---")]
    public GameOverManaget gameOverManager;

    [Header("--- การตั้งค่าระเบิด ---")]
    public GameObject destroyedCarPrefab;
    public float explosionForce = 20000f;
    public float explosionRadius = 10f;
    public float upwardsModifier = 3.0f;

    [Header("--- เอฟเฟกต์และเสียง ---")]
    public GameObject explosionVFX;
    public AudioClip explosionSound;
    public AudioClip wastedSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    [Header("--- เงื่อนไขเกม ---")]
    public Rigidbody carRb;
    public float minSpeed = 30f;
    public float timeLimit = 3f;
    public float startGracePeriod = 5f;

    [Header("--- UI ---")]
    public TextMeshProUGUI bombText;   // อันนี้คือตัวนับถอยหลัง (ขวาล่าง)
    public TextMeshProUGUI wastedText; // <-- อันใหม่! (ตรงกลางจอ)
    public TextMeshProUGUI speedText;
    public Image blackScreenImage;

    private float timer = 0f;
    private bool isDead = false;
    private bool isFinished = false;
    private float gameTime = 0f;

    void Update()
    {
        if (isDead) return;
        if (isFinished) return;

        gameTime += Time.deltaTime;

        if (gameTime < startGracePeriod)
        {
            float timeLeft = startGracePeriod - gameTime;
            if (bombText != null)
            {
                bombText.text = "READY... " + timeLeft.ToString("F0");
                bombText.color = Color.yellow;
            }
            return;
        }

        float currentVelocity = 0f;
#if UNITY_6000_0_OR_NEWER
        currentVelocity = carRb.linearVelocity.magnitude;
#else
        currentVelocity = carRb.velocity.magnitude;
#endif
        float speed = currentVelocity * 3.6f;

        if (speed < minSpeed)
        {
            timer += Time.deltaTime;
            float timeLeft = timeLimit - timer;

            if (bombText != null)
            {
                bombText.text = "BOMB: " + timeLeft.ToString("F1");
                bombText.color = Color.red;
            }

            if (timer >= timeLimit) StartCoroutine(ExplodeSequence());
        }
        else
        {
            timer = 0;
            if (bombText != null)
            {
                bombText.text = "SAFE";
                bombText.color = Color.green;
            }
        }
    }

    IEnumerator ExplodeSequence()
    {
        isDead = true;

        // (ถ้าคุณมี GameManager ปิด UI อื่นๆ ก็ปล่อยไว้)
        if (GameManager.instance != null)
        {
            GameManager.instance.HideGameUI();
            // GameManager.instance.GameOver();  // <- แนะนำ "อย่าเพิ่ง" หยุดเวลาในนี้ ถ้ามันทำ Time.timeScale=0
        }

        if (bombText != null) bombText.gameObject.SetActive(false);
        if (speedText != null) speedText.gameObject.SetActive(false);

        Debug.Log("BOOM!");

        if (explosionSound != null)
            AudioSource.PlayClipAtPoint(explosionSound, transform.position, soundVolume);

        if (explosionVFX != null)
        {
            GameObject vfx = Instantiate(explosionVFX, transform.position, transform.rotation);
            Destroy(vfx, 3f);
        }

        if (Camera.main != null) Camera.main.transform.parent = null;

        if (destroyedCarPrefab != null)
        {
            GameObject destroyedCar = Instantiate(destroyedCarPrefab, transform.position, transform.rotation);
            Rigidbody[] rbs = destroyedCar.GetComponentsInChildren<Rigidbody>();
            foreach (Rigidbody rb in rbs)
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, upwardsModifier);

            Destroy(destroyedCar, 15f);
        }

        // ซ่อนรถเดิม
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        if (carRb != null) carRb.isKinematic = true;
        foreach (Transform child in transform) child.gameObject.SetActive(false);

        // รอแบบไม่โดน timeScale
        yield return new WaitForSecondsRealtime(1.0f);

        if (blackScreenImage != null) blackScreenImage.gameObject.SetActive(true);

        if (wastedText != null)
        {
            wastedText.gameObject.SetActive(true);
            wastedText.text = "WASTED";
        }

        if (wastedSound != null)
            AudioSource.PlayClipAtPoint(wastedSound, transform.position, soundVolume);

        // ✅ เรียก GameOver Panel ให้ขึ้น
        if (gameOverManager != null)
        {
            gameOverManager.GameOver(0f, 0); // ส่งค่าให้ fail แน่นอน
        }
        else
        {
            Debug.LogWarning("SpeedBomb: gameOverManager is NULL (ยังไม่ได้ลากใส่ใน Inspector)");
        }
    }


    public void WinGame()
    {
        isFinished = true;
        if (GameManager.instance != null) GameManager.instance.GameWin();

        // ตอนชนะ ก็ปิดตัวนับระเบิดเหมือนกัน จะได้สวยๆ
        if (bombText != null) bombText.gameObject.SetActive(false);

        // ถ้าอยากให้มีคำว่า MISSION COMPLETE กลางจอ ก็ทำ Text แยกอีกอันมาใส่แบบเดียวกันได้ครับ
    }
}