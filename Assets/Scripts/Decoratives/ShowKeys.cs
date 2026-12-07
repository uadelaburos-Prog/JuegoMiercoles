using UnityEngine;

public class ShowKeys : MonoBehaviour
{
    [SerializeField] private GameObject text;
    private bool isActive;

    private void Start()
    {
        isActive = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            isActive = !isActive;
            text.SetActive(isActive);
        }
    }
}
