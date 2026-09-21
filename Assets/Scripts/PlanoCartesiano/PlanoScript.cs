using UnityEngine;
using TMPro;
using System.Collections.Generic;

[ExecuteAlways]
public class PlanoScript : MonoBehaviour
{
    [Header("Settings (Match Shader)")]
    [Min(0.1f)] public float gridSpacing = 1f;

    [Header("Label Visuals")]
    public float fontSize = 2.5f;
    public Color textColor = Color.white;
    public Vector2 xLabelOffset = new Vector2(0f, -0.3f);
    public Vector2 yLabelOffset = new Vector2(-0.3f, 0f);

    [HideInInspector, SerializeField]
    private List<TextMeshPro> labelPool = new List<TextMeshPro>();

    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private float fieldOffset;

    private void Update()
    {
        if (Application.isPlaying) return;

        if (transform.hasChanged)
        {
            RefreshLabels();
            transform.hasChanged = false;
            inputField.transform.localPosition = new Vector3(inputField.transform.localPosition.x, -transform.localScale.y/2-fieldOffset, inputField.transform.localPosition.z);
        }
    }

    public void RefreshLabels()
    {
        labelPool.RemoveAll(item => item == null);

        int activeCount = 0;
        float width = transform.localScale.x;
        float height = transform.localScale.y;
        float halfWidth = width / 2f;
        float halfHeight = height / 2f;

        Vector3 inverseScale = new Vector3(1f / width, 1f / height, 1f);

        // X
        for (float x = gridSpacing; x <= halfWidth; x += gridSpacing)
        {
            SetupLabel(ref activeCount, x, new Vector3(x / width, xLabelOffset.y / height, 0), inverseScale);
            SetupLabel(ref activeCount, -x, new Vector3(-x / width, xLabelOffset.y / height, 0), inverseScale);
        }

        // Y
        for (float y = gridSpacing; y <= halfHeight; y += gridSpacing)
        {
            SetupLabel(ref activeCount, y, new Vector3(yLabelOffset.x / width, y / height, 0), inverseScale);
            SetupLabel(ref activeCount, -y, new Vector3(yLabelOffset.x / width, -y / height, 0), inverseScale);
        }

        for (int i = activeCount; i < labelPool.Count; i++)
        {
            if (labelPool[i] != null)
                labelPool[i].gameObject.SetActive(false);
        }
    }

    private void SetupLabel(ref int index, float value, Vector3 localPos, Vector3 invScale)
    {
        TextMeshPro label = GetOrCreateLabel(index);

        label.text = value.ToString("0.##");
        label.transform.localPosition = localPos;
        label.transform.localScale = invScale;
        label.fontSize = fontSize;
        label.color = textColor;
        label.gameObject.SetActive(true);

        index++;
    }

    private TextMeshPro GetOrCreateLabel(int index)
    {
        if (index >= labelPool.Count || labelPool[index] == null)
        {
            GameObject go = new GameObject($"AxisLabel_{index}");
            go.transform.SetParent(transform);
            go.transform.localRotation = Quaternion.identity;

            TextMeshPro tmp = go.AddComponent<TextMeshPro>();
            tmp.alignment = TextAlignmentOptions.CenterGeoAligned;

            if (index < labelPool.Count)
                labelPool[index] = tmp;
            else
                labelPool.Add(tmp);
        }
        return labelPool[index];
    }

    public void OnValueChange(string text)
    {
        Debug.Log(text);
    }
}