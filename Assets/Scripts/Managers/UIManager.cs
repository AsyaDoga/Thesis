using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private AView startingView;
    [SerializeField] private List<AView> views;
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

    private void Start()
    {
        foreach (var view in views)
        {
            view.Initialize();
            view.DoHide();
        }

        if (startingView == null) return;
        Show(startingView, true);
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

        view.DoShow(args);
        Instance._currentView = view;
    }

    public static void ShowLast()
    {
        if (Instance._history.Count <= 0) return;
        AView view = Instance._history.Pop();
        Show(view, false, false);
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