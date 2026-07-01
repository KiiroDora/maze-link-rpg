using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 3f;
    public LayerMask interactableMask;

    public Camera playerCamera;

    private IInteractable currentInteractable;
    private MeshOutline currentOutline;  // variable for the outline of the interactable


    void Awake()
    {
        playerCamera = Camera.main;
    }

    void Update()
    {
        DetectInteractable();
    }

    void DetectInteractable()
        {
            // create a ray 
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

            // send out the ray and return true if it hits an Interactable within range
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableMask))
            {
                // unity is weird with Getting interfaces so we look through all mono behaviours in the object to find it
                MonoBehaviour[] behaviours = hit.collider.GetComponents<MonoBehaviour>();

                IInteractable foundInteractable = null;

                foreach (var behaviour in behaviours)
                {
                    if (behaviour is IInteractable interactable)
                    {
                        foundInteractable = interactable;
                        break;
                    }
                }

                // change target if the raycast hit is a different object
                if (foundInteractable != currentInteractable)
                {
                    ClearOutline();

                    currentInteractable = foundInteractable;

                    if (currentInteractable != null)
                    {
                        currentOutline = hit.collider.GetComponent<MeshOutline>();

                        if (currentOutline != null)
                        {
                            currentOutline.SetOutline(true);
                        }
                    }
                }
            }

            else
            {
                ClearOutline();
                currentInteractable = null;
            }
        }

        void ClearOutline()
        {
            if (currentOutline != null)
            {
                currentOutline.SetOutline(false);
                currentOutline = null;
            }
        }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (DialogueManager.instance != null && DialogueManager.instance.IsRunning)
        {
            return;
        }

        if (!context.performed) 
        {
            return;
        }

        if (currentInteractable != null)
        {
            // interact func changes depending on what kind of interactable it is thanks to the interface
            currentInteractable.Interact();
        }
    }
}