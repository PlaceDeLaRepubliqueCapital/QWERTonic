using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class CapsLockToggle : MonoBehaviour
{
    public static bool Locked;

    SpriteRenderer indicator;
    Color originalColor = Color.white;
    Color lockedColor = new Color(0f, 0f, 0f, 0.5f);

#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
    // Carbon alphaLock bit is the latched Caps Lock / LED state, not a momentary key-down.
    const uint AlphaLock = 1024;

    [DllImport("/System/Library/Frameworks/Carbon.framework/Carbon")]
    static extern uint GetCurrentKeyModifiers();

    static bool macCallFailed;

    static bool TryReadMacCapsLock(out bool on)
    {
        on = false;
        if (macCallFailed)
        {
            return false;
        }
        try
        {
            on = (GetCurrentKeyModifiers() & AlphaLock) != 0;
            return true;
        }
        catch (Exception)
        {
            macCallFailed = true;
            return false;
        }
    }
#endif

    void Awake()
    {
        Transform key = transform.Find("Caps Lock");
        if (key != null)
        {
            indicator = key.GetComponent<SpriteRenderer>();
            if (indicator != null)
            {
                originalColor = indicator.color;
            }
        }
    }

    void OnEnable()
    {
        Locked = ReadCapsLock();
        ApplyIndicator();
    }

    void Update()
    {
        Locked = ReadCapsLock();
        ApplyIndicator();
    }

    void ApplyIndicator()
    {
        if (indicator == null)
        {
            return;
        }
        indicator.color = Locked ? lockedColor : originalColor;
    }

    static bool ReadCapsLock()
    {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        bool on;
        if (TryReadMacCapsLock(out on))
        {
            return on;
        }
#endif
        return Input.GetKey(KeyCode.CapsLock);
    }
}
