using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class ChatManager : MonoBehaviour
{
    [SerializeField] private Sprite VivianIcon;
    [SerializeField] private Sprite MiloIcon;
    [SerializeField] private GameObject chatMessage;        // Milo / default / no speaker
    [SerializeField] private GameObject vivianChatMessage;  // Vivian

    [SerializeField] private string[] dialogueMessages;
    [SerializeField] private string[] dialogueSenders;      // leave empty for "no speaker"

    [SerializeField] private float offset = 10;     // gap between bubbles
    [SerializeField] private float destroyY = -130; // destroy when a bubble's top edge reaches this

    [Header("Vivian typing")]
    [SerializeField] private GameObject typingIndicator;   // enabled while she's "writing"
    [SerializeField] private float dotInterval = 0.4f;     // time between . / .. / ...
    [SerializeField] private float vivianMinDelay = 2f;
    [SerializeField] private float vivianMaxDelay = 5f;

    [Header("Milo writing")]
    [SerializeField] private TMP_Text miloInputText;       // the text box Milo "types" into (child of InputMask)
    [SerializeField] private float miloCharDelay = 0.04f;  // seconds per letter (0 = instant)

    [Header("Sounds")]
    [SerializeField] private AudioClip sendSound;     // Milo sends
    [SerializeField] private AudioClip receiveSound;  // Vivian / no speaker

    [Header("End of conversation")]
    [SerializeField] private bool doEventOnEnd = false;
    [SerializeField] private float endEventDelay = 1f;     // seconds after the last message is shown
    [SerializeField] private UnityEvent eventOnEnd;

    private AudioSource audioSource;
    private GameObject[] chatInstances = new GameObject[100];
    private int chatIndex = 0;
    private bool vivianTyping = false;
    private bool miloWriting = false;
    private Coroutine miloRoutine;
    private readonly Vector3[] corners = new Vector3[4];

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (typingIndicator != null) typingIndicator.SetActive(false);
        SetInputText("");
        Advance(); // conversation starts on its own
    }

    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame) DisplayMessage();
    }

    // Called by the player (button / F)
    public void DisplayMessage()
    {
        if (vivianTyping) return;

        if (chatIndex >= dialogueMessages.Length)
        {
            print("Finished messaging");
            return;
        }

        string sender = Sender(chatIndex);

        if (sender == "Vivian") return; // her messages come on their own

        // No speaker: press to show it, no typing
        if (sender == "")
        {
            SpawnMessage();
            Advance();
            return;
        }

        // Milo: first press finishes typing, next press sends
        if (miloWriting)
        {
            StopCoroutine(miloRoutine);
            SetInputText(dialogueMessages[chatIndex]);
            miloWriting = false;
            return;
        }

        SetInputText("");
        SpawnMessage();
        Advance();
    }

    // Decide what happens next
    private void Advance()
    {
        if (chatIndex >= dialogueMessages.Length) return;

        string sender = Sender(chatIndex);

        if (sender == "Vivian")
            StartCoroutine(VivianReply());
        else if (sender != "")
            miloRoutine = StartCoroutine(WriteMiloDraft(dialogueMessages[chatIndex]));
        // no speaker: do nothing, wait for the player to press
    }

    // Sender for a line, or "" if there's no speaker
    private string Sender(int index)
    {
        if (index >= dialogueSenders.Length || string.IsNullOrWhiteSpace(dialogueSenders[index]))
            return "";
        return dialogueSenders[index].Trim();
    }

    private IEnumerator WriteMiloDraft(string text)
    {
        miloWriting = true;
        SetInputText("");

        for (int i = 1; i <= text.Length; i++)
        {
            SetInputText(text.Substring(0, i));
            if (miloCharDelay > 0) yield return new WaitForSeconds(miloCharDelay);
        }

        miloWriting = false;
    }

    // Sets the input text and scrolls it so the newest letters stay visible
    private void SetInputText(string text)
    {
        if (miloInputText == null) return;

        miloInputText.text = text;

        RectTransform box = (RectTransform)miloInputText.transform.parent; // InputMask
        RectTransform rt = miloInputText.rectTransform;

        float textWidth = miloInputText.preferredWidth;
        float boxWidth = box.rect.width;

        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(textWidth, boxWidth));
        rt.anchoredPosition = new Vector2(Mathf.Min(0, boxWidth - textWidth), rt.anchoredPosition.y);
    }

    private IEnumerator VivianReply()
    {
        vivianTyping = true;

        TMP_Text dots = null;
        if (typingIndicator != null)
        {
            typingIndicator.SetActive(true);
            dots = typingIndicator.GetComponentInChildren<TMP_Text>();
        }

        float wait = Random.Range(vivianMinDelay, vivianMaxDelay);
        float t = 0;
        int step = 0;

        while (t < wait)
        {
            if (dots != null) dots.text = new string('.', step % 3 + 1);
            step++;
            yield return new WaitForSeconds(dotInterval);
            t += dotInterval;
        }

        if (typingIndicator != null) typingIndicator.SetActive(false);

        SpawnMessage();
        vivianTyping = false;

        Advance(); // more Vivian lines, Milo's turn, or wait for a press
    }

    private void SpawnMessage()
    {
        string sender = Sender(chatIndex);
        GameObject prefab = sender == "Vivian" ? vivianChatMessage : chatMessage;

        GameObject msg = Instantiate(prefab, this.transform.parent);
        chatInstances[chatIndex] = msg;

        msg.GetComponentInChildren<TMP_Text>().text = dialogueMessages[chatIndex];

        UnityEngine.UI.Image pfp = Pfp(msg);
        if (sender == "")
        {
            // No speaker: remove the icon completely
            if (pfp != null) Destroy(pfp.gameObject);
        }
        else
        {
            if (pfp != null) pfp.sprite = setProfilePic(sender);

            // Same person talking again right after? Hide the picture on their previous bubble
            if (chatIndex > 0
                && chatInstances[chatIndex - 1] != null
                && Sender(chatIndex - 1) == sender)
            {
                UnityEngine.UI.Image prevPfp = Pfp(chatInstances[chatIndex - 1]);
                if (prevPfp != null) prevPfp.enabled = false;
            }
        }

        // Notification sound: sending (Milo) or receiving (everyone else)
        PlaySound(sender == "Milo" ? sendSound : receiveSound);

        // Hide it for one frame while Unity sizes the bubble
        CanvasGroup cg = msg.AddComponent<CanvasGroup>();
        cg.alpha = 0;

        StartCoroutine(Restack(chatIndex, cg));
        chatIndex++;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
    }

    private IEnumerator Restack(int newest, CanvasGroup cg)
    {
        yield return null; // bubbles now have their real size

        for (int i = newest - 1; i >= 0; i--)
        {
            if (chatInstances[i] == null || chatInstances[i + 1] == null) break;

            RectTransform below = Bubble(chatInstances[i + 1]);
            RectTransform me = Bubble(chatInstances[i]);

            below.GetWorldCorners(corners);
            float belowTop = corners[1].y;

            me.GetWorldCorners(corners);
            float myBottom = corners[0].y;

            float gap = offset * me.lossyScale.y;
            float delta = (belowTop + gap) - myBottom;

            chatInstances[i].transform.position += Vector3.up * delta;
        }

        for (int i = newest; i >= 0; i--)
        {
            if (chatInstances[i] == null) break;

            if (BubbleTopY(chatInstances[i]) >= destroyY)
            {
                Destroy(chatInstances[i]);
                chatInstances[i] = null;
            }
        }

        if (cg != null) cg.alpha = 1;

        // Last message is now placed and visible: fire the end event
        bool isLast = newest == dialogueMessages.Length - 1;
        Debug.Log($"[Chat] shown msg {newest} of {dialogueMessages.Length}, isLast = {isLast}, doEventOnEnd = {doEventOnEnd}");

        if (isLast && doEventOnEnd)
        {
            if (endEventDelay > 0) yield return new WaitForSecondsRealtime(endEventDelay);
            Debug.Log($"[Chat] firing end event ({eventOnEnd.GetPersistentEventCount()} listener(s))");
            eventOnEnd?.Invoke();
        }
    }

    private float BubbleTopY(GameObject msg)
    {
        RectTransform root = (RectTransform)msg.transform;
        Bubble(msg).GetWorldCorners(corners);
        float topInRoot = root.InverseTransformPoint(corners[1]).y;
        return root.anchoredPosition.y + topInRoot * root.localScale.y;
    }

    private RectTransform Bubble(GameObject msg)
    {
        return (RectTransform)msg.transform.Find("BigChatMsg");
    }

    // Returns null if the icon was removed
    private UnityEngine.UI.Image Pfp(GameObject msg)
    {
        Transform t = msg.transform.GetChild(0).Find("pfp");
        return t != null ? t.GetComponent<UnityEngine.UI.Image>() : null;
    }

    private Sprite setProfilePic(string name)
    {
        return name switch
        {
            "Vivian" => VivianIcon,
            "Milo" => MiloIcon,
            _ => null
        };
    }
}