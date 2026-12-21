using UnityEngine;

public static class Vector3Extensions
{
// Suggestion de claude pour le mouvement de la toupie
    public static Vector3 Flat(this Vector3 vector)
    {
        return new Vector3(vector.x, 0f, vector.z);
    }


    public static float Yaw(this Vector3 vector)
    {
        return Mathf.Atan2(vector.x, vector.z) * Mathf.Rad2Deg;
    }
}
