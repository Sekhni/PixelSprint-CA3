using System.Collections.Generic;
using UnityEngine;

// Week 2 Lab B: in menus, Android back goes up one level.
public static class MenuStack
{
    static readonly Stack<GameObject> stack = new Stack<GameObject>(8);

    public static int Count => stack.Count;

    public static void Push(GameObject panel)
    {
        if (panel == null) return;
        if (stack.Count > 0 && stack.Peek() == panel) return;
        panel.SetActive(true);
        stack.Push(panel);
    }

    public static bool Pop()
    {
        while (stack.Count > 0)
        {
            var top = stack.Pop();
            if (top != null && top.activeSelf) { top.SetActive(false); return true; }
        }
        return false;
    }

    public static void Clear()
    {
        while (stack.Count > 0)
        {
            var top = stack.Pop();
            if (top != null) top.SetActive(false);
        }
    }
}
