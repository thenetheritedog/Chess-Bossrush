using System.Collections;

using UnityEngine;

public class AudioClipTemp : MonoBehaviour
{

    public IEnumerator DestroyClip(float length)
    {
        yield return new WaitForSeconds(length);
        Destroy(this.gameObject);
    }
    public static void PlayAudio(AudioClip audio, Vector3 playAtPoint)
    {
        GameObject audioPlayerOneShot = new GameObject($"TempAudio-{audio.name}-{System.Guid.NewGuid().ToString()}");
        AudioClipTemp audioClipTemp = audioPlayerOneShot.AddComponent<AudioClipTemp>();
        AudioSource audioSourceTemp = audioPlayerOneShot.AddComponent<AudioSource>();

        audioPlayerOneShot.transform.position = playAtPoint;
        audioSourceTemp.pitch = Random.Range(0.9f, 1f);
        audioSourceTemp.volume = Random.Range(0.9f, 1f);
        audioSourceTemp.PlayOneShot(audio);
        audioClipTemp.StartCoroutine(audioClipTemp.DestroyClip(audio.length));
    }
}

