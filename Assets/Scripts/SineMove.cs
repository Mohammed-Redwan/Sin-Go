using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SineMove : MonoBehaviour
{
    public Action onChangeR;
    public Action onChangSpeed;
    private bool moveForward = true;
    private bool circleMove = true;
    [SerializeField] float forwardSpeed;
    public float ForwardSpeed
    {
        get => forwardSpeed;
        set
        {
            float prevSpeed = forwardSpeed;
            forwardSpeed = value;
            forwardSpeed = Mathf.Clamp(forwardSpeed, -8, 8);
            if (prevSpeed != forwardSpeed)
                onChangSpeed?.Invoke();
        }
    }
    private bool changeV;
    [SerializeField] float r;
    public float R
    {
        get => r;
        set
        {
            float prevR = r;
            r = value;
            r = Mathf.Clamp(r, 0.7f, 8);
            if (prevR != r)
                onChangeR?.Invoke();
        }
    }
    private bool changeR;
    [SerializeField] float rotateSpeed;
    public InputActionAsset actions;
    private InputAction linearC;
    private InputAction rC;
    private InputAction fastChange;
    private float changeFactor = 1;
    void Awake()
    {
        linearC = actions.FindAction("Linear Control");
        rC = actions.FindAction("R Control");
        fastChange = actions.FindAction("Fast Change");
    }
    void OnEnable()
    {
        linearC.performed += ChangeLinearVelocity;
        linearC.canceled += CanceleChangeLinearVelocity;
        rC.performed += ChangeR;
        rC.canceled += CancelChangeR;
        fastChange.started += ChangeSlower;
        fastChange.canceled += ChangeNormal;
    }
    void OnDisable()
    {
        linearC.performed -= ChangeLinearVelocity;
        linearC.canceled -= CanceleChangeLinearVelocity;
        rC.performed -= ChangeR;
        rC.canceled -= CancelChangeR;
        fastChange.started -= ChangeSlower;
        fastChange.canceled -= ChangeNormal;
    }
    void Start()
    {
        ForwardSpeed = 0;
        R = 0;
        StartCoroutine(MoveForward());
        StartCoroutine(CircleMove());
    }
    IEnumerator MoveForward()
    {
        while (moveForward)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * forwardSpeed);
            yield return null;
        }
    }
    IEnumerator CircleMove()
    {
        Vector3 center = transform.position;
        float angle = 0f;

        while (circleMove)
        {
            angle += rotateSpeed * Time.deltaTime;

            float xpox = center.x + r * Mathf.Cos(angle);
            float ypox = center.y + r * Mathf.Sin(angle);

            transform.position = new Vector3(xpox, ypox, transform.position.z);

            yield return null;
        }
    }
    void ChangeR(InputAction.CallbackContext context)
    {
        float value = context.ReadValue<float>();
        changeR = true;
        StartCoroutine(ChangeR(value));
    }
    void CancelChangeR(InputAction.CallbackContext context)
    {
        changeR = false;
    }
    IEnumerator ChangeR(float value)
    {
        while (changeR)
        {
            R += value * changeFactor * 3;
            yield return new WaitForSeconds(0.02f);
        }
    }
    void ChangeLinearVelocity(InputAction.CallbackContext context)
    {
        float value = context.ReadValue<float>();
        changeV = true;
        StartCoroutine(ChangeLinearVelocity(value));
    }
    void CanceleChangeLinearVelocity(InputAction.CallbackContext context)
    {
        changeV = false;
    }
    IEnumerator ChangeLinearVelocity(float value)
    {
        while (changeV)
        {
            ForwardSpeed += value * changeFactor * 3;
            yield return new WaitForSeconds(0.02f);
        }
    }

    void ChangeSlower(InputAction.CallbackContext context)
    {
        changeFactor = 1 / 3f;
    }
    void ChangeNormal(InputAction.CallbackContext context)
    {
        changeFactor = 1;
    }

}
