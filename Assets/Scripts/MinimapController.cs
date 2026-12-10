using UnityEngine;

public class MinimapController : MonoBehaviour
{
    [Header("World References")]
    [SerializeField] private Terrain terrain;
    [SerializeField] private Transform player;

    [Header("UI References")]
    [SerializeField] private RectTransform mapRect;
    [SerializeField] private RectTransform playerIcon;

    [Header("Settings")]
    [SerializeField] private bool rotatePlayerIcon = true;
    [SerializeField] private float rotationOffset = 0f;

    private void LateUpdate()
    {
        if (terrain == null || player == null ||
            mapRect == null || playerIcon == null)
            return;

        UpdatePlayerPosition();

        if (rotatePlayerIcon)
            UpdatePlayerRotation();
    }

    private void UpdatePlayerPosition()
    {
        Vector3 terrainPosition = terrain.transform.position;
        Vector3 terrainSize = terrain.terrainData.size;

        float x = Mathf.Clamp01(
            (player.position.x - terrainPosition.x) / terrainSize.x
        );

        float y = Mathf.Clamp01(
            (player.position.z - terrainPosition.z) / terrainSize.z
        );

        Vector2 normalizedPosition = new Vector2(x, y);

        playerIcon.anchorMin = normalizedPosition;
        playerIcon.anchorMax = normalizedPosition;
        playerIcon.anchoredPosition = Vector2.zero;
    }

    private void UpdatePlayerRotation()
    {
        playerIcon.localRotation = Quaternion.Euler(
            0f,
            0f,
            -player.eulerAngles.y + rotationOffset
        );
    }
}