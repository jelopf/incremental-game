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

        activeButton.onClick.AddListener(ActiveScreen);
        inactiveButton.onClick.AddListener(InactiveScreen);
        inactiveButton1.onClick.AddListener(InactiveScreen1);
    }

    private void InactiveScreen1()
    {
        inactiveScreen1.SetActive(!inactiveScreen1.activeSelf);
        activeScreen.SetActive(false);
        inactiveScreen.SetActive(false);
    }

    private void InactiveScreen()
    {
        inactiveScreen.SetActive(!inactiveScreen.activeSelf);
        activeScreen.SetActive(false);
        inactiveScreen1.SetActive(false);
    }

    private void ActiveScreen()
    {
        activeScreen.SetActive(!activeScreen.activeSelf);
        inactiveScreen.SetActive(false);
        inactiveScreen1.SetActive(false);
    }

    private void OnDestroy()
    {
        activeButton.onClick.RemoveListener(ActiveScreen);
        inactiveButton.onClick.RemoveListener(InactiveScreen);
        inactiveButton1.onClick.RemoveListener(InactiveScreen1);
    }
}
