using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class Player : NetworkBehaviour
{
    [Header("Status")]
    [SerializeField] private float MoveSpeedRun = 5f;
    [SerializeField] private float MoveSpeedWalk = 2f;
    [SerializeField] private float MoveSpeedCurrent = 2f;
    [SerializeField] private readonly SyncVar<float> CheckSpeed = new SyncVar<float>();
    [SerializeField] private float JumpForce;

    private float Ver;
    private float Hor;
    private float _lastSentSpeed;

    [Header("Camera")]
    [SerializeField] private Vector2 Rotation;
    [SerializeField] private Transform Camera_1;
    [SerializeField] private Transform Camera_2;
    [SerializeField] private Transform Camera_3;
    [SerializeField] private Transform Main_Camera;

    public PlayerCanvas playerCanvas;
    public PlayerCombat playerCombat;
    private Rigidbody Rig;
    public Animator animator;

    public NetworkObject serverManager;
    private Vector3 moveDirection;
    private void Awake()
    {
        Rig = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }
    public override void OnStartServer()
    {
        base.OnStartServer();
        if (IsServerInitialized)
        {
            NetworkObject serverManager = Instantiate(this.serverManager, this.serverManager.transform.position, this.serverManager.transform.rotation);
            Spawn(serverManager);
        }
    }
    public override void OnStartClient()
    {
        if (!IsOwner) return;
        this.MoveSpeedCurrent = this.MoveSpeedWalk;
        this.Camera_1.SetParent(null);
        this.Main_Camera.gameObject.SetActive(true);
    }
    private void Update()
    {
        this.animator.SetFloat("Move", this.CheckSpeed.Value);
        if (!IsOwner) return;
        this._Input();
        this._Animation();
        this._CameraCtrl();
        this._LimitSpeed();
    }
    private void FixedUpdate()
    {
        if (!IsOwner) return;
        this._Movement();
    }
    private void _Input()
    {
        this.Ver = Input.GetAxisRaw("Vertical");
        this.Hor = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space)) this._Jump();
        if (Input.GetKeyDown(KeyCode.LeftShift)) this._Run(true);
        else if (Input.GetKeyUp(KeyCode.LeftShift)) this._Run(false);
    }
    private void _Movement()
    {
        moveDirection = this.Camera_1.forward * this.Ver + this.Camera_1.right * this.Hor;
        moveDirection.y = 0;
        if (moveDirection.magnitude > 1f)
            moveDirection.Normalize();

        this.Rig.AddForce(MoveSpeedCurrent * 10f * moveDirection * Time.fixedDeltaTime, ForceMode.Impulse);
        
    }
    private void _LimitSpeed()
    {
        //Limit
        if (this.CheckSpeed.Value > this.MoveSpeedCurrent)
        {
            Vector3 velocity = this.Rig.velocity;
            velocity.y = 0f;
            Vector3 limitSpeed = velocity.normalized * MoveSpeedCurrent;
            this.Rig.velocity = new Vector3(limitSpeed.x, this.Rig.velocity.y, limitSpeed.z);
        }
        // Rotate
        if (Ver != 0 || Hor != 0)
        {
            Vector3 flatDir = new Vector3(moveDirection.x, 0f, moveDirection.z);
            if (flatDir.sqrMagnitude > 0.0001f)
            {
                transform.forward = flatDir.normalized;
            }
        }
    }
    private void _Jump()
    {
        this.Rig.AddForce(new Vector3(0f, this.JumpForce, 0f), ForceMode.Impulse);
    }
    private void _Run(bool IsRun)
    {
        if (IsRun)
        {
            this.MoveSpeedCurrent = this.MoveSpeedRun;
        }
        else
        {
            this.MoveSpeedCurrent = this.MoveSpeedWalk;
        }
    }
    private void _Animation()
    {
        Vector3 velocity = this.Rig.velocity;
        velocity.y = 0f;
        float currentSpeed = velocity.magnitude;

        // Chỉ gửi RPC khi tốc độ thay đổi đáng kể để tiết kiệm băng thông
        if (Mathf.Abs(currentSpeed - _lastSentSpeed) > 0.05f)
        {
            _lastSentSpeed = currentSpeed;
            ServerSetMoveSpeed(currentSpeed);
        }
    }
    public void PlayAttackAnimation(string triggerName) { animator.SetTrigger(triggerName); }
    [ServerRpc]
    private void ServerSetMoveSpeed(float speed)
    {
        this.CheckSpeed.Value = speed;
    }

    private void _CameraCtrl()
    {
        this.Camera_1.position = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
        if (this.playerCanvas.BlockOpenPanel) return;
        Vector2 mouse = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        this.Rotation = new Vector2(mouse.x + this.Rotation.x, mouse.y + this.Rotation.y);
        this.Camera_1.localRotation = Quaternion.Euler(0f, this.Rotation.x, 0f);
        this.Camera_2.localRotation = Quaternion.Euler(this.Rotation.y, 0f, 0f);
    }
}
