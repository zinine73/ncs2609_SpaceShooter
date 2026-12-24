using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // 버튼을 연결할 변수
    public Button startButton;
    public Button optionButton;
    public Button shopButton;
    UnityAction action;

    void Start()
    {
        // UnityAction을 사용한 이벤트 연결 방식
        //action = () => OnButtonClick(startButton.name);
        action = () => OnStartClick();
        startButton.onClick.AddListener(action);
        //startButton.onClick.AddListener(() => OnStartClick());
        // 무명메서드를 활용한 이벤트 연결 방식
        optionButton.onClick.AddListener(delegate {OnButtonClick(optionButton.name);});
        // 람다식을 활용한 이벤트 연결 방식 
        shopButton.onClick.AddListener(() => OnButtonClick(shopButton.name));
    }

    public void OnButtonClick(string msg)
    {
        Debug.Log($"Click button : {msg}");
    }

    public void OnStartClick()
    {
        //SceneManager.LoadScene("Level_01");
        //SceneManager.LoadScene("Play", LoadSceneMode.Additive);
        SceneManager.LoadScene("Play_backup");
    }
}
