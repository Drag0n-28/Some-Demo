using UnityEngine;

public class Hint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InputManager.inputs["DeleteHint"].performed += Hint_performed;
    }

    private void Hint_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        InputManager.inputs["DeleteHint"].performed -= Hint_performed;
    }
}
