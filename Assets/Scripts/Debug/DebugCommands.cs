using UnityEngine;
using UnityEngine.InputSystem;
public class DebugCommands : MonoBehaviour
{

    [Tooltip("Assign spawnpoint for goober to respawn at")]
    [SerializeField] private Transform teleportTarget;

    [Tooltip("Assign the goober player character")]
    [SerializeField] private Transform goober;

    [Tooltip("Assign at what height the goober should respawn")]
    [SerializeField] private float boundsThreshold;

    [Header("Debug Inputs")]
    [SerializeField] private InputActionReference resetPositionInput;
    [SerializeField] private InputActionReference collectNearestInput;
    [SerializeField] private InputActionReference completeGameInput;



    private void Update()
    {
        // If button is pressed or player is below a certain Y level, reset character position to spawnpoint
        if (resetPositionInput.action.WasPressedThisFrame() || goober.transform.position.y < boundsThreshold)
        {
            ResetPosition();
        }

        // If button is pressed, collect nearest collectible
        if (collectNearestInput.action.WasPressedThisFrame())
        {
            CollectNearest();
        }

        // If button is pressed, hard complete game
        if (completeGameInput.action.WasPressedThisFrame())
        {
            CompleteGame();
        }
    }

    private void ResetPosition()
    {
        var characterController = goober.GetComponent<CharacterController>();

        // Temporarily disables and enables CharacterController to bypass interpolation
        characterController.enabled = false;
        goober.position = teleportTarget.position;
        characterController.enabled = true;
    }

    private void CollectNearest()
    {
        GameObject closest = null;
        float bestDistance = Mathf.Infinity;

        // Goes through each InteractObject and calculates their distance to the player
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("InteractObject"))
        {
            // Checks if object is missing Collider or Collider is disabled
            var col = go.GetComponent<SphereCollider>();
            if (col == null || !col.enabled)
            {
                continue;
            }

            float d = (go.transform.position - goober.position).sqrMagnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                closest = go;
            }
        }

        // Forcefully scan the closest InteractObject
        closest.GetComponent<Interactable>().IsScanned();
    }

    private void CompleteGame()
    {
        // Forcefully complete the game
        GooberCollectManager.instance.EndOfGame();
    }
}