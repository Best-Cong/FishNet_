using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : NetworkBehaviour
{
    [Header("Status")]
    [SerializeField] private float MoveSpeedRun = 5f;
    [SerializeField] private float MoveSpeedWalk = 2f;
    [SerializeField] private float MoveSpeedCurrent = 0f;
    [SerializeField] private float CheckSpeed;

    private float Ver;
    private float Hor;

    [Header("Camera")]
    [SerializeField] private Vector2 Rotation;
    [SerializeField] private Transform Camera_1;
    [SerializeField] private Transform Camera_2;
    [SerializeField] private Transform Camera_3;
    [SerializeField] private Transform Main_Camera;

    private Rigidbody Rig;
    private Animator animator;
    private void Awake()
    {
        Rig = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

    }
    private void Start()
    {
        this.MoveSpeedCurrent = this.MoveSpeedWalk;
        this.Camera_1.SetParent(null);
    }
    private void Update()
    {
        if (!IsOwner) return;
        this._Input();
        this._Movement();
        this._Animation();
        this._CameraCtrl();
    }
    private void _Input()
    {
        this.Ver = Input.GetAxisRaw("Vertical");
        this.Hor = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.LeftShift)) this._Run(true);
        else if (Input.GetKeyUp(KeyCode.LeftShift)) this._Run(false);
    }
    private void _Movement()
    {
        Vector3 moveDirection = this.Camera_1.forward * this.Ver + this.Camera_1.right * this.Hor;
        if (moveDirection.magnitude > 1f)
            moveDirection.Normalize();

        this.Rig.AddForce(MoveSpeedCurrent * Time.deltaTime * 10f * moveDirection, ForceMode.Impulse);
        //Limit
        if (this.CheckSpeed > this.MoveSpeedCurrent)
        {
            Vector3 velocity = this.Rig.velocity;
            velocity.y = 0f;
            Vector3 limitSpeed = velocity.normalized * MoveSpeedCurrent;
            this.Rig.velocity = new Vector3(limitSpeed.x, this.Rig.velocity.y, limitSpeed.z);
        }
        //Rotate
        if (Ver != 0 || Hor != 0)
        {
            transform.forward = moveDirection;
        }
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
        this.CheckSpeed = velocity.magnitude;
        this.animator.SetFloat("Move", this.CheckSpeed);
    }
    private void _CameraCtrl()
    {
        this.Camera_1.position = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);

        Vector2 mouse = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        this.Rotation = new Vector2(mouse.x + this.Rotation.x, mouse.y + this.Rotation.y);
        this.Camera_1.localRotation = Quaternion.Euler(0f, this.Rotation.x, 0f);
        this.Camera_2.localRotation = Quaternion.Euler(this.Rotation.y, 0f, 0f);
    }
}
