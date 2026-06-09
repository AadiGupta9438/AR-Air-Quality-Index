using UnityEngine;

public class AqiDisplayManager : MonoBehaviour
{
    // This variable will hold a reference to the last display we created
    private GameObject currentAqiDisplay;

    // This is the public function we will call from the Plane Finder
    public void OnDisplayPlaced(GameObject newDisplay)
    {
        // Check if we already have an old display in our memory
        if (currentAqiDisplay != null)
        {
            // If yes, destroy the old one
            Destroy(currentAqiDisplay);
        }

        // Store the new display as our current one
        currentAqiDisplay = newDisplay;
    }
}