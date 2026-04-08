using UnityEngine;

public class SimpleBuilder : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public GameObject cubePrefab;

    [Header("Ghost")]
    public Material ghostMaterial;
    public Material blockedMaterial;

    [Header("Settings")]
    public float buildDistance = 6f;
    public LayerMask buildMask;
    public float gridSize = 1f;

    private GameObject ghost;

    private void Start()
    {
        CreateGhost();
    }

    private void Update()
    {
        UpdateGhost();

        if (Input.GetMouseButtonDown(1))
        {
            TryPlaceCube();
        }
    }

    void CreateGhost()
    {
        ghost = Instantiate(cubePrefab);
        ghost.name = "Ghost";

        // Disable colliders
        foreach (var col in ghost.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        SetGhostMaterial(ghostMaterial);
    }

    void UpdateGhost()
    {
        Vector3 targetPosition = GetBuildPosition();
        ghost.transform.position = targetPosition;

        if (IsOccupied(targetPosition))
            SetGhostMaterial(blockedMaterial);
        else
            SetGhostMaterial(ghostMaterial);
    }

    void TryPlaceCube()
    {
        Vector3 placePosition = GetBuildPosition();

        if (!IsOccupied(placePosition))
        {
            Instantiate(cubePrefab, placePosition, Quaternion.identity);
        }
    }

    Vector3 GetBuildPosition()
    {
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, buildDistance))
        {
            return GetSnappedPosition(hit.point + hit.normal * 0.5f);
        }
        else
        {
            Vector3 forwardPos = playerCamera.transform.position + playerCamera.transform.forward * buildDistance;
            return GetSnappedPosition(forwardPos);
        }
    }

    Vector3 GetSnappedPosition(Vector3 position)
    {
        return new Vector3(
            Mathf.Round(position.x / gridSize) * gridSize,
            Mathf.Round(position.y / gridSize) * gridSize,
            Mathf.Round(position.z / gridSize) * gridSize
        );
    }

    bool IsOccupied(Vector3 position)
    {
        Collider[] colliders = Physics.OverlapBox(position, Vector3.one * 0.45f, Quaternion.identity, buildMask);
        return colliders.Length > 0;
    }

    void SetGhostMaterial(Material mat)
    {
        foreach (var renderer in ghost.GetComponentsInChildren<Renderer>())
        {
            renderer.material = mat;
        }
    }
}