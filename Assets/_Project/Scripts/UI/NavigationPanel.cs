using System;
using UnityEngine;
using UnityEngine.UI;

public class NavigationPanel : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button activeButton;
    [SerializeField] private Button inactiveButton;
    [SerializeField] private Button inactiveButton1;

    [Header("Screens")]
    [SerializeField] private GameObject activeScreen;
    [SerializeField] private GameObject inactiveScreen;
    [SerializeField] private GameObject inactiveScreen1;

    void Start()
    {
        activeScreen.SetActive(true);
        inactiveScreen.SetActive(false);
        inactiveScreen1.SetActive(false);

        activeButton.onClick.AddListener(ShowActiveScreen);
        inactiveButton.onClick.AddListener(ShowInactiveScreen);
        inactiveButton1.onClick.AddListener(ShowInactiveScreen1);
    }

    private void ShowScreen(GameObject screen)
    {
        activeScreen.SetActive(screen == activeScreen);
        inactiveScreen.SetActive(screen == inactiveScreen);
        inactiveScreen1.SetActive(screen == inactiveScreen1);
    }

    private void OnDestroy()
    {
        activeButton.onClick.RemoveListener(ShowActiveScreen);
        inactiveButton.onClick.RemoveListener(ShowInactiveScreen);
        inactiveButton1.onClick.RemoveListener(ShowInactiveScreen1);
    }

    private void ShowActiveScreen()
    {
        ShowScreen(activeScreen);
    }

    private void ShowInactiveScreen()
    {
        ShowScreen(inactiveScreen);
    }

    private void ShowInactiveScreen1()
    {
        ShowScreen(inactiveScreen1);
    }
}
