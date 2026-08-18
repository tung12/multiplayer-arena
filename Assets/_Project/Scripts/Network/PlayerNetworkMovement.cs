using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerNetworkMovement : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody _rigidbody;

    private Vector2 _serverInput;
    private Vector2 _lastSentInput;

    private bool _serverMovementEnabled = true;
    private PlayerNetworkState _state;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _state = GetComponent<PlayerNetworkState>();
    }

    private void Update()
    {
        ReadLocalInput();
    }

    private void FixedUpdate()
    {
        SimulateServerMovement();
    }

    private void ReadLocalInput()
    {
        if (!IsOwner)
            return;

        if (Keyboard.current == null)
            return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            input.y += 1f;

        if (Keyboard.current.sKey.isPressed)
            input.y -= 1f;

        if (Keyboard.current.aKey.isPressed)
            input.x -= 1f;

        if (Keyboard.current.dKey.isPressed)
            input.x += 1f;

        input = Vector2.ClampMagnitude(input, 1f);

        if (input == _lastSentInput)
            return;

        _lastSentInput = input;

        SubmitMoveInputRpc(input);
    }

    [Rpc(
        SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner
    )]
    private void SubmitMoveInputRpc(
        Vector2 input,
        RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
        {
            return;
        }

        if (_state.IsDead || !_serverMovementEnabled)
        {
            _serverInput = Vector2.zero;
            return;
        }

        _serverInput =
            Vector2.ClampMagnitude(input, 1f);
    }

    private void SimulateServerMovement()
    {
        if (!IsServer)
        {
            return;
        }

        if (!_serverMovementEnabled)
        {
            return;
        }

        if (_state.IsDead)
        {
            return;
        }

        Vector3 direction =
            new(
                _serverInput.x,
                0f,
                _serverInput.y
            );

        Vector3 targetPosition =
            _rigidbody.position +
            direction *
            moveSpeed *
            Time.fixedDeltaTime;

        _rigidbody.MovePosition(targetPosition);
    }

    public void SetServerMovementEnabled(
        bool enabled)
    {
        if (!IsServer)
            return;

        _serverMovementEnabled = enabled;

        if (!enabled)
        {
            _serverInput = Vector2.zero;
        }
    }
}