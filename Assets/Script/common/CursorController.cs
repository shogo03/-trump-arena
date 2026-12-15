
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class CursorController : MonoBehaviour
{
    public int gamepadIndex;
    public float moveSpeed = 800f;

    [Header("BET変更")]
    public float firstRepeatDelay = 0.35f;
    public float repeatInterval = 0.12f;

    private RectTransform rectTransform;
    private RectTransform canvasRect;

    private BJdraw bjDraw;

    private float upTimer;
    private float downTimer;
    private float leftTimer;
    private float rightTimer;

    public int GamepadIndex => gamepadIndex;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        Canvas canvas = GetComponentInParent<Canvas>();

        if (canvas != null)
            canvasRect = canvas.transform as RectTransform;

        bjDraw = FindAnyObjectByType<BJdraw>();
    }

    public void SetGamepadIndex(int index)
    {
        gamepadIndex = index;
    }

    private void Update()
    {
        if (gamepadIndex < 0 || gamepadIndex >= Gamepad.all.Count)
            return;

        if (rectTransform == null || canvasRect == null)
            return;

        Gamepad pad = Gamepad.all[gamepadIndex];

        // 左スティックでカーソル移動
        Vector2 stick = pad.leftStick.ReadValue();

        rectTransform.anchoredPosition +=
            stick * moveSpeed * Time.unscaledDeltaTime;

        // Canvasの範囲内に制限
        Vector2 pos = rectTransform.anchoredPosition;
        Rect rect = canvasRect.rect;

        pos.x = Mathf.Clamp(pos.x, rect.xMin, rect.xMax);
        pos.y = Mathf.Clamp(pos.y, rect.yMin, rect.yMax);

        rectTransform.anchoredPosition = pos;

        // ブラックジャックのときだけ十字キーでBET変更
        if (bjDraw != null)
        {
            HandleDpad(pad.dpad.up, 10, ref upTimer);
            HandleDpad(pad.dpad.down, -10, ref downTimer);
            HandleDpad(pad.dpad.right, 100, ref rightTimer);
            HandleDpad(pad.dpad.left, -100, ref leftTimer);
        }
    }

    private void HandleDpad(
    ButtonControl button,
    int amount,
    ref float timer)
    {

        if (bjDraw == null)
            return;

        if (!button.isPressed)
        {
            timer = 0f;
            return;
        }

        // 押した瞬間だけ1回変更
        if (button.wasPressedThisFrame)
        {
            bjDraw.ChangeBetCurrentPlayer(amount);
            timer = firstRepeatDelay;
            return;
        }

        // 長押し中だけ繰り返す
        timer -= Time.unscaledDeltaTime;

        if (timer <= 0f)
        {
            bjDraw.ChangeBetCurrentPlayer(amount);
            timer = repeatInterval;
        }
    }
}
