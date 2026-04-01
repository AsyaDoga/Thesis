using System;
using System.Collections;
using System.ComponentModel;
using UnityEngine;

public class Utility : MonoBehaviour
{
    public static Utility Instance { get; private set; }

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }
    }

    public GameObject CreateObject(GameObject prefab)
    {
        return Instantiate(prefab);
    }

    public GameObject CreateObject(GameObject prefab, Transform parent)
    {
        return Instantiate(prefab, parent);
    }
    public GameObject CreateObject(GameObject prefab, Transform parent, Vector3 position)
    {
        GameObject go = Instantiate(prefab, parent);
        go.transform.localPosition = position;
        return go;
    }

    public GameObject CreateObject(GameObject prefab, Vector3 position, Vector3 eulerAngle)
    {
        return Instantiate(prefab, position, Quaternion.Euler(eulerAngle));
    }

    public void DoActionAfter(float duration, Action action)
    {
        StartCoroutine(DoActionAfterCo(duration, action));
    }

    private IEnumerator DoActionAfterCo(float duration, Action action)
    {
        yield return new WaitForSeconds(duration);
        action();
    }

    public void DoActionWaitUntil(Func<bool> condition, Action action)
    {
        StartCoroutine(DoActionWaitUntilCo(condition, action));
    }

    private IEnumerator DoActionWaitUntilCo(Func<bool> condition, Action action)
    {
        while (condition() == false)
            yield return new WaitForSeconds(0.1f);
        action();
    }

    public Vector3 Multiply(Vector3 a, Vector3 b)
    {
        return new Vector3(
            a.x * b.x,
            a.y * b.y,
            a.z * b.z
        );
    }

    public void CleanUp(Transform container)
    {
        if (container == null) return;

        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
}
