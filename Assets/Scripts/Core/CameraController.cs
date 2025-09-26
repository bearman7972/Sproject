// Version: v93 - Camera Lock and Optimization
using UnityEngine;

namespace Sproject
{
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [Header("2D Camera Settings")]
        [SerializeField] bool lockCamera = true;
        [SerializeField] float orthoSize = 5f;
        [SerializeField] Vector3 fixedPosition = new Vector3(0, 0, -10);
        
        [Header("Optimization")]
        [SerializeField] int targetFrameRate = 60;
        [SerializeField] bool usePixelPerfect = true;
        [SerializeField] int pixelsPerUnit = 100;
        
        private Camera cam;
        
        void Awake()
        {
            cam = GetComponent<Camera>();
            SetupCamera();
            ApplyOptimizations();
        }
        
        void SetupCamera()
        {
            // Force 2D orthographic settings
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.nearClipPlane = -10f;
            cam.farClipPlane = 10f;
            
            // Lock position
            if (lockCamera)
            {
                transform.position = fixedPosition;
                transform.rotation = Quaternion.identity;
            }
            
            // Background color for dark theme
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
        }
        
        void ApplyOptimizations()
        {
            // Frame rate
            Application.targetFrameRate = targetFrameRate;
            
            // VSync off for mobile
            QualitySettings.vSyncCount = 0;
            
            // Pixel perfect rendering
            if (usePixelPerfect)
            {
                float screenHeight = Screen.height;
                float orthoHeight = screenHeight / (pixelsPerUnit * 2f);
                cam.orthographicSize = orthoHeight;
            }
            
            // Reduce quality for better performance
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.antiAliasing = 0;
            QualitySettings.realtimeReflectionProbes = false;
        }
        
        void LateUpdate()
        {
            // Keep camera locked
            if (lockCamera)
            {
                transform.position = fixedPosition;
                transform.rotation = Quaternion.identity;
            }
        }
        
        // Prevent camera movement in editor
        void OnValidate()
        {
            if (lockCamera && Application.isPlaying)
            {
                transform.position = fixedPosition;
                transform.rotation = Quaternion.identity;
            }
        }
    }
}