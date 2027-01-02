using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class TransferMinigame : MonoBehaviour
{
    private enum GameState
    {
        Ready,
        Playing,
        Completed,
        Failed
    }

    [Header("Arm")]
    [FormerlySerializedAs("prefabBrazo")]
    [SerializeField] private ArmController armPrefab;
    [FormerlySerializedAs("radioAgarre")]
    [SerializeField] private float grabRadius = 0.4f;
    [FormerlySerializedAs("alturaAgarre")]
    [SerializeField] private float grabHeight = 0.3f;

    [Header("Scene")]
    [FormerlySerializedAs("pieza")]
    [SerializeField] private BoxCollider piece;
    [FormerlySerializedAs("mesa")]
    [SerializeField] private BoxCollider table;
    [FormerlySerializedAs("zonaDestino")]
    [SerializeField] private Renderer targetZone;
    [FormerlySerializedAs("piezaSujeta")]
    [SerializeField] private bool pieceHeld;

    private const float ConfirmTime = 0.5f;
    private const float HeightTolerance = 0.015f;

    private GameState state = GameState.Ready;
    private ArmController arm;
    private PinzaBasica tweezers;
    private Transform leftFinger;
    private Transform rightFinger;
    private float maxOpening;
    private float opening;
    private float placedTime;
    private float playTime;
    private float fallSpeed;
    private float previousAngle;
    private bool wasReady;
    private bool falling;
    private Vector3 offset;
    private Color zoneColor;

    private bool Closing =>
        tweezers.Estado == EstadoPinza.Cerrando || tweezers.Estado == EstadoPinza.Cerrada;

    public void SetPieceHeld(bool held)
    {
        pieceHeld = held;
    }

    private void Start()
    {
        zoneColor = targetZone.material.color;

        Rigidbody body = piece.attachedRigidbody;
        if (body != null) body.isKinematic = true;

        arm = Instantiate(armPrefab);
        tweezers = arm.GetComponentInChildren<PinzaBasica>();
        leftFinger = (Transform)ReadTweezersField("dedoIzquierdo");
        rightFinger = (Transform)ReadTweezersField("dedoDerecho");
        maxOpening = (float)ReadTweezersField("distanciaAbierta");
        opening = maxOpening;

        arm.PlaceTip(new Vector3(piece.bounds.center.x + 1.5f, 1.4f, piece.bounds.center.z));
    }

    private object ReadTweezersField(string fieldName)
    {
        return typeof(PinzaBasica)
            .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(tweezers);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (state != GameState.Playing || keyboard == null || !keyboard.fKey.wasPressedThisFrame) return;

        bool open = tweezers.Estado == EstadoPinza.Abierta || tweezers.Estado == EstadoPinza.Abriendo;

        if (open) tweezers.Cerrar();
        else tweezers.Abrir();
    }

    private void LateUpdate()
    {
        MoveFingers();

        if (falling)
        {
            fallSpeed += 9.8f * Time.deltaTime;
            piece.transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }

        if (state != GameState.Playing) return;

        playTime += Time.deltaTime;

        bool ready = Closing && arm.TipPosition.y <= grabHeight;

        if (ready && !wasReady && !pieceHeld) TryGrab();
        wasReady = ready;

        if (!pieceHeld) return;

        if (Closing) DragPiece();
        else Release();
    }

    private void MoveFingers()
    {
        float target = maxOpening;

        if (Closing)
        {
            target = 0.05f;

            if (pieceHeld)
            {
                Vector3 axis = tweezers.transform.right;
                Vector3 half = piece.bounds.extents;
                float width = Mathf.Abs(axis.x) * half.x + Mathf.Abs(axis.z) * half.z;
                float thickness = Mathf.Abs(leftFinger.lossyScale.x) * 0.5f;
                target = Mathf.Min(maxOpening, (width + thickness) / Mathf.Abs(tweezers.transform.lossyScale.x));
            }
        }

        opening = Mathf.MoveTowards(opening, target, 0.6f * Time.deltaTime);
        leftFinger.localPosition = new Vector3(-opening, 0f, 0f);
        rightFinger.localPosition = new Vector3(opening, 0f, 0f);
    }

    private void TryGrab()
    {
        Vector3 difference = piece.bounds.ClosestPoint(arm.TipPosition) - arm.TipPosition;
        difference.y = 0f;
        if (difference.magnitude > grabRadius) return;

        offset = piece.transform.position - arm.TipPosition;
        previousAngle = arm.transform.eulerAngles.y;
        SetPieceHeld(true);
    }

    private void DragPiece()
    {
        float turn = Mathf.DeltaAngle(previousAngle, arm.transform.eulerAngles.y);
        previousAngle = arm.transform.eulerAngles.y;
        offset = Quaternion.Euler(0f, turn, 0f) * offset;
        piece.transform.Rotate(0f, turn, 0f, Space.World);

        Vector3 target = arm.TipPosition + offset;
        target.y = piece.transform.position.y;
        piece.transform.position = target;
    }

    private void Release()
    {
        SetPieceHeld(false);

        Vector3 center = piece.transform.position;
        Bounds board = table.bounds;

        falling = center.x < board.min.x || center.x > board.max.x ||
                  center.z < board.min.z || center.z > board.max.z;
    }

    private void FixedUpdate()
    {
        if (state != GameState.Playing) return;

        Bounds cube = piece.bounds;
        Bounds board = table.bounds;
        Bounds target = targetZone.bounds;

        if (cube.max.y < board.min.y)
        {
            Finish(GameState.Failed);
            return;
        }

        bool insideTarget =
            cube.min.x >= target.min.x &&
            cube.max.x <= target.max.x &&
            cube.min.z >= target.min.z &&
            cube.max.z <= target.max.z;

        bool atTableHeight = Mathf.Abs(cube.min.y - board.max.y) <= HeightTolerance;

        targetZone.material.color = insideTarget && pieceHeld ? Color.yellow : zoneColor;

        if (pieceHeld || !insideTarget || !atTableHeight)
        {
            placedTime = 0f;
            return;
        }

        placedTime += Time.fixedDeltaTime;

        if (placedTime >= ConfirmTime) Finish(GameState.Completed);
    }

    private void Finish(GameState result)
    {
        state = result;
        arm.Source = null;
    }

    private void OnGUI()
    {
        float width = Mathf.Min(460f, Screen.width - 24f);
        GUILayout.BeginArea(new Rect(12f, 12f, width, 130f), GUI.skin.box);

        switch (state)
        {
            case GameState.Ready:
                GUILayout.Label("Training 1 · Precision");
                GUILayout.Label("WASD: move · Q/E: turn · Space or F: grab and release");

                if (GUILayout.Button("Start"))
                {
                    state = GameState.Playing;
                    arm.Source = new KeyboardArmSource();
                }
                break;

            case GameState.Playing:
                GUILayout.Label("Take the piece to the marked zone and release it.");
                GUILayout.Label($"Time: {playTime:F1} s");
                break;

            case GameState.Completed:
                GUILayout.Label($"Exercise completed in {playTime:F1} s!");
                ShowRetryButton();
                break;

            case GameState.Failed:
                GUILayout.Label("The piece fell off the table.");
                ShowRetryButton();
                break;
        }

        GUILayout.EndArea();
    }

    private void ShowRetryButton()
    {
        if (GUILayout.Button("Retry"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}