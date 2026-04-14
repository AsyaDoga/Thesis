using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public Canvas canvas;

    [SerializeField] private AView startingView;
    [SerializeField] private List<AView> views;
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button homeButton;
    private AView _currentView;
    private readonly Stack<AView> _history = new Stack<AView>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
           // DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }
    }
    public static int getHistCount()
    {
        return Instance._history.Count;
    }
    private void Start()
    {
        foreach (var view in views)
        {
            view.Set();
            view.Initialize();
            view.DoHide();
        }

        InitializeButtons();

        if (startingView == null) return;
        Show(startingView, true);
    }

    private void InitializeButtons()
    {
        if (backButton == null || nextButton == null)
            return;

        backButton.onClick.RemoveAllListeners();
        nextButton.onClick.RemoveAllListeners();
        homeButton.onClick.RemoveAllListeners();

        backButton.onClick.AddListener(ShowLast);
        nextButton.onClick.AddListener(ShowNext);
        homeButton.onClick.AddListener(() => SceneManager.LoadScene(0));

        ActivateBackButton(true);
        ActivateNextButton(true);
    }

    public static void OverrideNextButton(Action action)
    {
        Instance.nextButton.onClick.RemoveAllListeners();
        Instance.nextButton.onClick.AddListener(() => action());
    }

    public static T GetView<T>() where T : AView
    {
        foreach (var view in Instance.views)
        {
            if (view is not T tView) continue;
            return tView;
        }
        return null;
    }

    public static void Show<T>(object args = null, bool remember = true) where T : AView
    {
        foreach (var view in Instance.views)
        {
            if (view is T tView) 
            {
                if (Instance._currentView != null)
                {
                    if (remember)
                        Instance._history.Push(Instance._currentView);
                    Instance._currentView.DoHide();
                }

                view.DoShow(args);
                Instance._currentView = view;
            }
        }
    }

    public static void Show(AView view, object args = null, bool remember = true)
    {
        if (Instance._currentView != null)
        {
            if (remember)
            {
                Instance._history.Push(Instance._currentView);
            }
            Instance._currentView.DoHide();
        }

        Instance.InitializeButtons();
        view.DoShow(args);
        Instance._currentView = view;
    }
    public static void Push(AView view)
    {
        Instance._history.Push(view);
    }

    public static void ShowLast()
    {
        if (Instance._history.Count <= 0) { SceneManager.LoadScene(0); return; }
        ActivateNextBackButtons();
        AView view = Instance._history.Pop();
        Show(view, false, false);
    }

    public static void ShowNext()
    {
        if (Instance._history.Count == Instance.views.Count - 1) return;
        ActivateNextBackButtons();
        AView view = Instance.views[Instance._history.Count + 1];
        Show(view, false, true);
    }

    public static void ActivateNextBackButtons()
    {
        ActivateNextButton(true);
        ActivateBackButton(true);
    }
    public static void ActivateNextButton(bool activate)
    {
        Instance.nextButton.gameObject.SetActive(activate);
    }

    public static void ActivateBackButton(bool activate)
    {
        Instance.backButton.gameObject.SetActive(activate);
    }

    public static void CleanUpTill(AView view)
    {
        while (Instance._history.Count > 0 && GetPrevView() != view)
        {
            Instance._history.Pop();
        }
        Instance._history.Pop();

        if (Instance._history.Count > 0)
            Instance._history.Pop();
    }
    public static void CleanUp()
    {
        while (Instance._history.Count > 0)
        {
            Instance._history.Pop();
        }
    }

    public static AView GetPrevView()
    {
        return Instance._history.Peek();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoCreateManager()
    {
        if (UIManager.Instance != null) return;
        var uiManager = Resources.Load("UIManager") as GameObject;
        if (uiManager == null) return;
        var instance = Instantiate(uiManager);
    }

    public static void DestroyManager()
    {
        Destroy(Instance.gameObject);
    }

}