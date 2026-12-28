using System;
using UnityEngine;

/// <summary>
/// Keeps an orthographic camera framed correctly on any screen size, aspect ratio,
/// orientation or notch. Exposes world-space helper points for positioning objects.
/// </summary>
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ViewportHandler : MonoBehaviour
{
    // NOTE: existing values keep their order so already-serialized scenes don't break.
    public enum Constraint
    {
        Landscape, // width is fixed to UnitsSize, height varies with the device
        Portrait,  // height is fixed to UnitsSize, width varies with the device
        Contain    // the whole DesignWidth x DesignHeight area is always visible (safest for all devices)
    }

    #region FIELDS
    public Color wireColor = Color.white;

    [Tooltip("Size of your scene in Unity units (used by Landscape / Portrait).")]
    public float UnitsSize = 1;

    [Tooltip("Design area used by the Contain mode.")]
    public float DesignWidth = 9f;
    public float DesignHeight = 16f;

    public Constraint constraint = Constraint.Contain;

    [Tooltip("Also compute the safe-area (notch / rounded corners) rectangle.")]
    public bool useSafeArea = true;

    public static ViewportHandler Instance;
    public new Camera camera;

    /// <summary>Raised whenever the framing is recalculated (rotation, resize, etc.).</summary>
    public event Action OnResolutionChanged;

    private float _width;
    private float _height;

    // bottom
    private Vector3 _bl, _bc, _br;
    // middle
    private Vector3 _ml, _mc, _mr;
    // top
    private Vector3 _tl, _tc, _tr;

    // safe area in world units
    private float _safeLeft, _safeRight, _safeTop, _safeBottom;

    // cached state used to detect changes
    private float _lastAspect;
    private int _lastScreenWidth;
    private int _lastScreenHeight;
    private Rect _lastSafeArea;
    private Constraint _lastConstraint;
    private float _lastUnits, _lastDesignW, _lastDesignH;
    private Vector3 _lastCamPos;
    #endregion

    #region PROPERTIES
    public float Width => _width;
    public float Height => _height;

    public Vector3 BottomLeft => _bl;
    public Vector3 BottomCenter => _bc;
    public Vector3 BottomRight => _br;
    public Vector3 MiddleLeft => _ml;
    public Vector3 MiddleCenter => _mc;
    public Vector3 MiddleRight => _mr;
    public Vector3 TopLeft => _tl;
    public Vector3 TopCenter => _tc;
    public Vector3 TopRight => _tr;

    // World-space edges of the safe area (equal to the full screen when no notch exists).
    public float SafeLeft => _safeLeft;
    public float SafeRight => _safeRight;
    public float SafeTop => _safeTop;
    public float SafeBottom => _safeBottom;
    #endregion

    #region METHODS
    private void Awake()
    {
        Init();
    }

    private void OnEnable()
    {
        Init();
    }

    private void Init()
    {
        if (camera == null) camera = GetComponent<Camera>();
        Instance = this;
        camera.orthographic = true; // this handler only works with an orthographic camera
        ComputeResolution();
    }

    private void Update()
    {
        // Runs on device too, so rotation / split-screen / foldables are handled.
        if (Screen.width > 0 && Screen.height > 0
            && (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight))
        {
            camera.ResetAspect();
        }

        if (HasChanged())
            ComputeResolution();
    }

    private bool HasChanged()
    {
        return Screen.width != _lastScreenWidth
            || Screen.height != _lastScreenHeight
            || !Mathf.Approximately(_lastAspect, camera.aspect)
            || _lastSafeArea != Screen.safeArea
            || _lastConstraint != constraint
            || !Mathf.Approximately(_lastUnits, UnitsSize)
            || !Mathf.Approximately(_lastDesignW, DesignWidth)
            || !Mathf.Approximately(_lastDesignH, DesignHeight)
            || _lastCamPos != camera.transform.position;
    }

    private void ComputeResolution()
    {
        if (camera == null) return;

        float aspect = camera.aspect;
        if (float.IsNaN(aspect) || float.IsInfinity(aspect) || aspect <= 0f)
            return; // screen not ready yet

        float units = Mathf.Max(0.0001f, UnitsSize);
        float designW = Mathf.Max(0.0001f, DesignWidth);
        float designH = Mathf.Max(0.0001f, DesignHeight);

        switch (constraint)
        {
            case Constraint.Landscape:
                camera.orthographicSize = (1f / aspect) * units / 2f;
                break;

            case Constraint.Contain:
                // Pick the larger size so BOTH width and height of the design area fit.
                camera.orthographicSize = Mathf.Max(designH / 2f, (designW / aspect) / 2f);
                break;

            default: // Portrait
                camera.orthographicSize = units / 2f;
                break;
        }

        _height = 2f * camera.orthographicSize;
        _width = _height * aspect;

        float cameraX = camera.transform.position.x;
        float cameraY = camera.transform.position.y;

        float leftX = cameraX - _width / 2f;
        float rightX = cameraX + _width / 2f;
        float topY = cameraY + _height / 2f;
        float bottomY = cameraY - _height / 2f;

        // bottom
        _bl = new Vector3(leftX, bottomY, 0);
        _bc = new Vector3(cameraX, bottomY, 0);
        _br = new Vector3(rightX, bottomY, 0);
        // middle
        _ml = new Vector3(leftX, cameraY, 0);
        _mc = new Vector3(cameraX, cameraY, 0);
        _mr = new Vector3(rightX, cameraY, 0);
        // top
        _tl = new Vector3(leftX, topY, 0);
        _tc = new Vector3(cameraX, topY, 0);
        _tr = new Vector3(rightX, topY, 0);

        ComputeSafeArea(leftX, bottomY);

        // cache state
        _lastAspect = aspect;
        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;
        _lastSafeArea = Screen.safeArea;
        _lastConstraint = constraint;
        _lastUnits = UnitsSize;
        _lastDesignW = DesignWidth;
        _lastDesignH = DesignHeight;
        _lastCamPos = camera.transform.position;

        OnResolutionChanged?.Invoke();
    }

    private void ComputeSafeArea(float leftX, float bottomY)
    {
        // Default: the whole screen
        _safeLeft = leftX;
        _safeRight = leftX + _width;
        _safeBottom = bottomY;
        _safeTop = bottomY + _height;

        if (!useSafeArea || Screen.width <= 0 || Screen.height <= 0)
            return;

        Rect sa = Screen.safeArea;
        float xMin = sa.xMin / Screen.width;
        float xMax = sa.xMax / Screen.width;
        float yMin = sa.yMin / Screen.height;
        float yMax = sa.yMax / Screen.height;

        _safeLeft = leftX + xMin * _width;
        _safeRight = leftX + xMax * _width;
        _safeBottom = bottomY + yMin * _height;
        _safeTop = bottomY + yMax * _height;
    }

    private void OnDrawGizmos()
    {
        if (camera == null) camera = GetComponent<Camera>();
        if (camera == null) return;

        Gizmos.color = wireColor;

        Matrix4x4 temp = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);

        if (camera.orthographic)
        {
            float spread = camera.farClipPlane - camera.nearClipPlane;
            float center = (camera.farClipPlane + camera.nearClipPlane) * 0.5f;
            Gizmos.DrawWireCube(
                new Vector3(0, 0, center),
                new Vector3(camera.orthographicSize * 2 * camera.aspect, camera.orthographicSize * 2, spread));
        }
        else
        {
            Gizmos.DrawFrustum(Vector3.zero, camera.fieldOfView, camera.farClipPlane, camera.nearClipPlane, camera.aspect);
        }

        Gizmos.matrix = temp;
    }
    #endregion
}
