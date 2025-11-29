
// using UnityEngine;

// [ExecuteAlways]
// public class FunctionMover : MonoBehaviour
// {
//     public enum InputSource { Function, Curve }
//     public enum FuncType { Sine, Cosine, Tan }
//     public enum PlayMode { Loop, PingPong, Once }
//     public enum SpaceMode { World, Local }

//     [Header("Mode")]
//     public InputSource inputSource = InputSource.Function;

//     [Header("Targets")]
//     public Transform[] targets;

//     [Header("Function Settings")]
//     public FuncType function = FuncType.Sine;

//     [Header("Curve Settings")]
//     public AnimationCurve animCurve = AnimationCurve.Linear(0, 0, 1, 1);

//     [Header("Domain (x input)")]
//     public float domainMin = 0f;
//     public float domainMax = Mathf.PI * 2f;
//     public float speed = 1f;
//     public float phase = 0f;

//     [Header("Output Control")]
//     public float amplitude = 1f;
//     public float influence = 1f; // NEW: قوة التأثير
//     public float maxOutputAbs = 20f;

//     [Header("Movement")]
//     public SpaceMode spaceMode = SpaceMode.World;
//     public Vector3 moveAxis = Vector3.up;
//     public Vector3 positionOffset;

//     private Vector3[] startPos;
//     private float startTime;
//     private bool playing = true;

//     void Awake() { Initialize(); }

//     void Initialize()
//     {
//         if (targets == null || targets.Length == 0)
//             targets = new Transform[] { transform };

//         startPos = new Vector3[targets.Length];
//         for (int i = 0; i < targets.Length; i++)
//             startPos[i] = (spaceMode == SpaceMode.World) ? targets[i].position : targets[i].localPosition;

//         startTime = Time.time;
//     }

//     void Update()
//     {
//         float t = (Time.time - startTime) * speed + phase;
//         float range = domainMax - domainMin;

//         float x = domainMin + Mathf.Repeat(t, range);

//         float v = 0f;

//         if (inputSource == InputSource.Function)
//         {
//             v = EvalFunction(x);
//         }
//         else // Curve
//         {
//             float u = Mathf.InverseLerp(domainMin, domainMax, x);
//             v = animCurve.Evaluate(u);
//         }

//         if (maxOutputAbs > 0)
//             v = Mathf.Clamp(v, -maxOutputAbs, maxOutputAbs);

//         Vector3 displacement = moveAxis.normalized * (v * amplitude * influence);

//         for (int i = 0; i < targets.Length; i++)
//         {
//             if (spaceMode == SpaceMode.World)
//                 targets[i].position = startPos[i] + displacement + positionOffset;
//             else
//                 targets[i].localPosition = startPos[i] + displacement + positionOffset;
//         }
//     }

//     float EvalFunction(float x)
//     {
//         switch (function)
//         {
//             case FuncType.Sine: return Mathf.Sin(x);
//             case FuncType.Cosine: return Mathf.Cos(x);
//             case FuncType.Tan: return Mathf.Tan(x);
//         }
//         return 0f;
//     }
// }
