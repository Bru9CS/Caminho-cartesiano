using UnityEngine;
using TMPro;
using System.Collections.Generic;
using NUnit.Framework;
using System.Globalization;
using System;
using System.Reflection.Metadata.Ecma335;
using Unity.Tutorials.Editor;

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

    [SerializeField] private int graphPoints;
    private LineRenderer lineRenderer;
    private PolygonCollider2D polyCollider;

    private void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        polyCollider = GetComponent<PolygonCollider2D>();
    }

    private void Update()
    {
        if (Application.isPlaying) return;

        if (transform.hasChanged)
        {
            RefreshLabels();
            transform.hasChanged = false;
            inputField.transform.localPosition = new Vector3(inputField.transform.localPosition.x, -transform.localScale.y/2-fieldOffset, inputField.transform.localPosition.z);
        }

        if (((TextMeshProUGUI)inputField.placeholder).havePropertiesChanged)
        {
            OnValueChange(((TextMeshProUGUI)inputField.placeholder).text);
        }
    }

    public void RefreshLabels()
    {
        labelPool = GetExistingChildLabels();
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
                DestroyImmediate(labelPool[i].gameObject);
        }
    }

    private List<TextMeshPro> GetExistingChildLabels()
    {
        List<TextMeshPro> children = new List<TextMeshPro>();
        foreach (Transform child in transform)
        {
            if (child.TryGetComponent<TextMeshPro>(out var tmp))
            {
                children.Add(tmp);
            }
        }
        return children;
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
        label.sortingLayerID = SortingLayer.NameToID("Numeros");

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

    public void OnValueChange(string func)
    {
        if (func.IsNullOrEmpty()) //Call placeholder if empty
        {
            OnValueChange(((TextMeshProUGUI)inputField.placeholder).text);
            return;
        }

        func = func.Replace(" ", string.Empty).ToLower();
        if(func.StartsWith("y="))
        {
            func = func.Remove(0, 2);

            int totalPoints = (int)transform.localScale.x * graphPoints;
            if(func != string.Empty)
            {
                lineRenderer.positionCount = totalPoints;
                for(int i = 0; i < totalPoints; i++)
                {
                    float x = -transform.localScale.x/2+i*transform.localScale.x/(totalPoints-1);

                    if(ExpressionEvaluator.Evaluate<float>(func.Replace("x", "("+x.ToString(CultureInfo.InvariantCulture)+")"), out float result))
                    {
                        lineRenderer.SetPosition(i, new Vector3(x, result) + transform.position);
                    }
                    else
                    {
                        lineRenderer.positionCount = 0;
                        return;
                    }
                }
            }
            else
            {
                lineRenderer.positionCount = 0;
            }

            //collider
            polyCollider.pathCount = 0;
            if (lineRenderer.positionCount != 0)
            {
                lineRenderer.Simplify(1f/graphPoints);
                Mesh tmp = new Mesh();
                lineRenderer.BakeMesh(tmp, Camera.main, false);
                Vector3[] vertices = tmp.vertices;
                Vector3 escala = new Vector3(1f / transform.localScale.x, 1f / transform.localScale.y, 1);

                for (int i = 0; i < vertices.Length; i++)
                {
                    vertices[i] = Vector3.Scale(vertices[i] - transform.position, escala);
                }

                List<int> triangles = new List<int>(tmp.triangles);
                bool[] verticeProcessado = new bool[vertices.Length];
                for (int i = triangles.Count - 3; i >= 0; i -= 3)
                {
                    int v0 = triangles[i];
                    int v1 = triangles[i + 1];
                    int v2 = triangles[i + 2];

                    int todosFora = 0;
                    if (Mathf.Abs(vertices[v0].y) > 0.5f + Mathf.Epsilon) todosFora += Math.Sign(vertices[v0].y);
                    if (Mathf.Abs(vertices[v1].y) > 0.5f + Mathf.Epsilon) todosFora += Math.Sign(vertices[v1].y);
                    if (Mathf.Abs(vertices[v2].y) > 0.5f + Mathf.Epsilon) todosFora += Math.Sign(vertices[v2].y);

                    if (Mathf.Abs(todosFora) == 3)
                    {
                        triangles.RemoveRange(i, 3);
                    }
                }
                for (int i = 0; i < triangles.Count; i += 3)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        int indexAtual = triangles[i + j];

                        if (!verticeProcessado[indexAtual] && Mathf.Abs(vertices[indexAtual].y) > 0.5f + Mathf.Epsilon)
                        {
                            Vector3 atual = vertices[indexAtual];
                            Vector3 alvo1 = vertices[triangles[i + ((j + 1) % 3)]];
                            Vector3 alvo2 = vertices[triangles[i + ((j + 2) % 3)]];

                            Vector3 alvo;
                            // A correção da ladeira que aplicamos antes continua aqui
                            if (atual.y > 0)
                                alvo = (alvo1.y < alvo2.y) ? alvo1 : alvo2;
                            else
                                alvo = (alvo1.y > alvo2.y) ? alvo1 : alvo2;

                            if (Mathf.Abs(alvo.y - atual.y) > 0.0001f)
                            {
                                float yDesejado = 0.5f * Mathf.Sign(atual.y);
                                float t = (yDesejado - atual.y) / (alvo.y - atual.y);
                                vertices[indexAtual] = Vector3.LerpUnclamped(atual, alvo, t);
                            }

                            verticeProcessado[indexAtual] = true;
                        }
                    }
                }
                if (triangles.Count != 0)
                {
                    polyCollider.pathCount = triangles.Count;
                    for (int i = 0; i < triangles.Count; i += 3)
                    {
                        Vector2[] v = { vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]] };
                        polyCollider.SetPath(i / 3, v);
                    }
                }
            }
        }
    }

}