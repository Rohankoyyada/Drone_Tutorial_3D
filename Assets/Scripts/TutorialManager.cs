using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public DroneController drone;   // Assign your drone here
    public TextMeshProUGUI tutorialText;

    // === ADD THESE FIELDS ===
    [Header("Voiceover (one clip per step)")]
    public AudioSource voiceSource;       // assign in inspector (AudioSource component)
    public AudioClip[] stepVoiceOvers;    // array length >= number of steps (0..6), optional final clip at index 7

    private int stepIndex = 0;
    private bool tutorialActive = true;

    void Start()
    {
        drone.enabled = false;     // Disable controls at start
        // if voiceSource not assigned, try to get one from same GameObject
        if (voiceSource == null)
        {
            voiceSource = GetComponent<AudioSource>();
        }
        ShowStep();
    }

    void Update()
    {
        if (!tutorialActive) return;

        switch (stepIndex)
        {
            case 0:
                if (Input.GetKeyDown(KeyCode.W)) NextStep();
                break;

            case 1:
                if (Input.GetKeyDown(KeyCode.S)) NextStep();
                break;

            case 2:
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
                    NextStep();
                break;

            case 3:
                if (Input.GetKeyDown(KeyCode.Q)) NextStep();
                break;

            case 4:
                if (Input.GetKeyDown(KeyCode.E)) NextStep();
                break;

            case 5:
                if (Input.GetKeyDown(KeyCode.Space)) NextStep();
                break;
            case 6:
                if (Input.GetKeyDown(KeyCode.C)) NextStep();
                break;
        }
    }

    void ShowStep()
    {
        switch (stepIndex)
        {
            case 0: tutorialText.text = "Press W to Move Forward"; break;
            case 1: tutorialText.text = "Press S to Move Backward"; break;
            case 2: tutorialText.text = "Press A or D to Rotate"; break;
            case 3: tutorialText.text = "Press Q to Ascend"; break;
            case 4: tutorialText.text = "Press E to Descend"; break;
            case 5: tutorialText.text = "Press SPACE to Shoot"; break;
            case 6: tutorialText.text = "Press C to Switch Camera"; break;
        }

        // === NEW: play voiceover for this step if available ===
        if (voiceSource != null && stepVoiceOvers != null)
        {
            if (stepIndex >= 0 && stepIndex < stepVoiceOvers.Length)
            {
                AudioClip clip = stepVoiceOvers[stepIndex];
                if (clip != null)
                {
                    voiceSource.PlayOneShot(clip);
                }
            }
        }
    }

    void NextStep()
    {
        stepIndex++;

        if (stepIndex > 6)
        {
            FinishTutorial();
            return;
        }

        ShowStep();
    }

    void FinishTutorial()
    {
        tutorialActive = false;
        tutorialText.text = "Follow Check Points for a Drone Operation";

        // Play optional completion voice clip if you added it at index 7 (or same index as you prefer)
        if (voiceSource != null && stepVoiceOvers != null)
        {
            int completionIndex = 7; // if you placed complete clip at index 7
            if (completionIndex < stepVoiceOvers.Length && stepVoiceOvers[completionIndex] != null)
            {
                voiceSource.PlayOneShot(stepVoiceOvers[completionIndex]);
            }
        }

        drone.enabled = true;   // Unlock full control
        Invoke(nameof(ClearMessage), 2f);
    }

    void ClearMessage()
    {
        tutorialText.text = "";
    }
}
