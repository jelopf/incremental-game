using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewRunButtonController : MonoBehaviour
{
    [SerializeField] private Button newRunButton;

    private void Awake()
    {
        newRunButton.onClick.AddListener(StartNewRun);
    }

    private void OnDestroy()
    {
        newRunButton.onClick.RemoveListener(StartNewRun);
    }

    private void StartNewRun()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
