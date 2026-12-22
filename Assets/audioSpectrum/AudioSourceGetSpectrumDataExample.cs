using UnityEngine;


[RequireComponent(typeof(AudioSource))]
public class AudioSourceGetSpectrumDataExample : MonoBehaviour
{
    public float[] spectrum;
    float value;
    [SerializeField] float threshold;
    [SerializeField] float difference;
    [SerializeField] Material material;
    Color currentColor;
    Color randomColor;
    bool up = false;
    private void Awake()
    {
        spectrum = new float[128];
        randomColor = Random.ColorHSV();
    }
    void Update()
    {


        AudioListener.GetSpectrumData(spectrum, 0, FFTWindow.Rectangular);

        currentColor = new Color(255 * spectrum[3], 255 * spectrum[1], 255 * spectrum[2], 255 * spectrum[0]) + randomColor;
        material.SetColor("_EmissionColor", currentColor);
        material.SetColor("_Color", currentColor);


        /*for (int i = 1; i < spectrum.Length - 1; i++)
        {
            Debug.DrawLine(new Vector3(i - 1, spectrum[i] + 10, 0), new Vector3(i, spectrum[i + 1] + 10, 0), Color.red);
            Debug.DrawLine(new Vector3(i - 1, Mathf.Log(spectrum[i - 1]) + 10, 2), new Vector3(i, Mathf.Log(spectrum[i]) + 10, 2), Color.cyan);
            Debug.DrawLine(new Vector3(Mathf.Log(i - 1), spectrum[i - 1] - 10, 1), new Vector3(Mathf.Log(i), spectrum[i] - 10, 1), Color.green);
            Debug.DrawLine(new Vector3(Mathf.Log(i - 1), Mathf.Log(spectrum[i - 1]), 3), new Vector3(Mathf.Log(i), Mathf.Log(spectrum[i]), 3), Color.blue);
        }*/
    }
}