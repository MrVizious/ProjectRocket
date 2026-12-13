using UnityEngine;
using EventfulData;
using UnityEngine.InputSystem;
using UnityEngine.Assertions;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Rocket : MonoBehaviour
{
    public float maxLife = 100f;
    public Thruster leftThruster, rightThruster;

    [SerializeField]
    private float _currentLife;
    public float currentLife
    {
        get => _currentLife;
        set
        {
            _currentLife = Mathf.Max(0f, value);
            Assert.IsTrue(maxLife > 0f);
            currentLifePercentage.value = _currentLife / maxLife;
        }
    }
    private Rigidbody2D _rb;
    private Rigidbody2D rb
    {
        get
        {
            if (_rb == null) TryGetComponent<Rigidbody2D>(out _rb);
            return _rb;
        }
    }

    public EventfulData<float> currentLifePercentage = new();
    [SerializeField]
    private bool _acceptsInputs = true;
    public bool acceptsInputs
    {
        get => _acceptsInputs;
        set
        {
            _acceptsInputs = value;
            leftThruster.canThrust = value;
            rightThruster.canThrust = value;
        }
    }

    private void Awake()
    {
        currentLife = maxLife;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Coin collectedCoin = other.gameObject.GetComponent<Coin>();
        if (collectedCoin != null)
        {
            collectedCoin.Collect();
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        currentLife -= other.relativeVelocity.magnitude;
    }
    private void OnCollisionStay2D(Collision2D other)
    {
        currentLife -= other.relativeVelocity.magnitude;
    }

    public void ProcessLeftThrusterInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed || ctx.started) leftThruster?.TryToStartThrusting();
        else if (ctx.canceled) leftThruster?.TryToStopThrusting();
    }

    public void ProcessRightThrusterInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed || ctx.started) rightThruster?.TryToStartThrusting();
        else if (ctx.canceled) rightThruster?.TryToStopThrusting();
    }

    public void ResetLife()
    {
        currentLife = maxLife;
    }

    public void ResetPhysics()
    {
        leftThruster?.TryToStopThrusting();
        rightThruster?.TryToStopThrusting();
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
}
