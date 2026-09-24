using UnityEngine;
using TMPro;
using System.Collections.Generic;
using NUnit.Framework;
using System.Globalization;
using System;
using System.Reflection.Metadata.Ecma335;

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
                DestroyImmediate(labelPool[i].gameObject);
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

                    if(ExpressionEvaluator.Evaluate<float>(func.Replace("x", x.ToString(CultureInfo.InvariantCulture)), out float result))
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

            if(lineRenderer.positionCount == 0)
            {
                if(polyCollider != null) Destroy(polyCollider);
            }
            else
            {
                if (polyCollider == null) polyCollider = gameObject.AddComponent<PolygonCollider2D>();

                Mesh tmp = new Mesh();
                lineRenderer.BakeMesh(tmp,Camera.main,false);
                lineRenderer.Simplify(0.001f);

                Vector3[] vertices = tmp.vertices;
                Vector3 escala = new Vector3(1f/transform.localScale.x, 1f/transform.localScale.y, 1);

                for (int i = 0; i < vertices.Length; i++)
                {
                    vertices[i] = Vector3.Scale(vertices[i] - transform.position, escala);
                }


                //retira partes fora do plano
                polyCollider.pathCount = 0;
                List<int> triangles = new List<int>(tmp.triangles);
                for (int i = 0; i < triangles.Count; i += 3)
                {
                    for(int j = 0; j < 3; j++)
                    {
                        if(Mathf.Abs(vertices[triangles[j + i]].y) > 0.5+Mathf.Epsilon)
                        {
                            triangles.RemoveRange(i, 3);
                            i -= 3;
                            break;
                        }
                    }
                }
                if (triangles.Count == 0)
                {
                    Destroy(polyCollider);
                }
                else
                {
                    polyCollider.pathCount = triangles.Count;
                    for (int i = 0; i < triangles.Count; i += 3)
                    {
                        Vector2[] v = { vertices[triangles[i]], vertices[triangles[i+1]], vertices[triangles[i+2]] };
                        polyCollider.SetPath(i / 3, v);
                    }
                }
            }
        }
    }

}