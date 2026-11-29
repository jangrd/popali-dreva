using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSelect2 : MonoBehaviour
{
    public AudioSource source;
    public AudioClip selectSound;
    public AudioClip confirmSound;
    public GameObject nextPage;
    public TMP_Text[] options;
    public Color normalColor = Color.gray;
    public Color selectedColor = Color.white;
    public float selectedScale = 1.2f;
    public float smooth = 12f;

    int index = -1;

    void Update()
    {
        int previous = index;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (index == -1) index = 0;
            else if (Input.GetKeyDown(KeyCode.DownArrow)) index = (index + 1) % options.Length;
            else index = (index - 1 + options.Length) % options.Length;
        }
        if (index != previous) source.PlayOneShot(selectSound);
        if (index != -1 && Input.GetKeyDown(KeyCode.Return)) Confirm(index);

        float k = 1f - Mathf.Exp(-smooth * Time.unscaledDeltaTime);
        for (int i = 0; i < options.Length; i++)
        {
            bool sel = i == index;
            options[i].color = Color.Lerp(options[i].color, sel ? selectedColor : normalColor, k);
            options[i].transform.localScale = Vector3.Lerp(
                options[i].transform.localScale,
                Vector3.one * (sel ? selectedScale : 1f), k);
        }
    }

    IEnumerator LoadAfterSound(string sceneName)
    {
        yield return new WaitForSecondsRealtime(confirmSound.length);
        SceneManager.LoadScene(sceneName);
    }

    void Confirm(int i)
    {
        source.PlayOneShot(confirmSound);
        StartCoroutine(LoadAfterSound("SampleScene"));
    }
}
