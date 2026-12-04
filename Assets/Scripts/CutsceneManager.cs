using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class CutsceneManager : MonoBehaviour
{
    public PlayableDirector director;
    public MonoBehaviour playerMovementScript; 
    public GameObject cutsceneCamerasParent;  
    public GameObject panel;
    public GameObject instructionText;
    public float fadeOutDuration = 1.5f;
    public GameObject player;
    public GameObject speaker1;
    public GameObject speaker2;

    private CharacterController characterController;

    private void OnEnable()
    {
        if (speaker1 != null) speaker1.GetComponent<AudioSource>().enabled = false;
        if (speaker2 != null) speaker2.GetComponent<AudioSource>().enabled = false;

        if (instructionText != null) instructionText.SetActive(false);
        if (panel != null)
        {
            panel.SetActive(true);
            Image img = panel.GetComponent<Image>();
            if (img != null) img.color = new Color(img.color.r, img.color.g, img.color.b, 0f);
        }

        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = false;
            characterController = playerMovementScript.GetComponent<CharacterController>();
            if (characterController != null) characterController.enabled = false;
        }

        director.stopped += OnCutsceneFinished;
    }

    private void OnDisable()
    {
        director.stopped -= OnCutsceneFinished;
    }

    private void OnCutsceneFinished(PlayableDirector dir)
    {
        if (cutsceneCamerasParent != null) cutsceneCamerasParent.SetActive(false);
        
        if (speaker1 != null) speaker1.GetComponent<AudioSource>().enabled = true;
        if (speaker2 != null) speaker2.GetComponent<AudioSource>().enabled = true;

        if (characterController != null) characterController.enabled = true;
        if (playerMovementScript != null) playerMovementScript.enabled = true;

        if (panel != null) StartCoroutine(FadeOutAndFinish());
        if (instructionText != null) instructionText.SetActive(true);
        else director.gameObject.SetActive(false);

        if (player != null)
        {
            SkinnedMeshRenderer[] renderers = player.GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (SkinnedMeshRenderer renderer in renderers)
            {
                renderer.enabled = false;
            }
        }
    }

    private IEnumerator FadeOutAndFinish()
    {
        Image img = panel.GetComponent<Image>();
        Color color = img.color;

        for (float t = 0; t < fadeOutDuration; t += Time.deltaTime)
        {
            color.a = Mathf.Lerp(1f, 0f, t / fadeOutDuration);
            img.color = color;
            yield return null;
        }

        color.a = 0f;
        img.color = color;
        panel.SetActive(false);
        director.gameObject.SetActive(false);
    }
}