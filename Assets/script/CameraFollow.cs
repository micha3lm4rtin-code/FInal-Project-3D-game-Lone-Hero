using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform targetPlayer; // Tarik objek Capsule/Player kamu ke sini di Inspector
    public float mouseSensitivity = 200f;

    private float xRotation = 0f;

    void Start()
    {
        // Menyembunyikan kursor mouse dan menguncinya di tengah layar
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. Ambil input pergerakan mouse
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 2. Hitung rotasi untuk melihat ke atas/bawah (Kamera menggeleng naik-turun)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Batasi biar gak bisa kayang/pusing 360 derajat

        // 3. Terapkan rotasi ke kamera (lokal) dan player (horizontal)
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        targetPlayer.Rotate(Vector3.up * mouseX);
    }

    void LateUpdate()
    {
        // 4. Pastikan posisi kamera selalu nempel di posisi player (di bagian "kepala" capsule)
        transform.position = targetPlayer.position + new Vector3(0f, 0.8f, 0f);
    }
}