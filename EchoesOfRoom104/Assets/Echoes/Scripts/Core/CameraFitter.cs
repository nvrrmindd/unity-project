using UnityEngine;

namespace Echoes
{
    /// <summary>
    /// Подгоняет ортографическую камеру так, чтобы вся комната (19.2 x 10.8 юнитов)
    /// всегда помещалась на экран при любом соотношении сторон (16:9, 16:10, 4:3, телефон).
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : MonoBehaviour
    {
        [SerializeField] private Vector2 sceneSize = new Vector2(19.2f, 10.8f);

        private Camera targetCamera;

        private void Update()
        {
            if (targetCamera == null) targetCamera = GetComponent<Camera>();

            float sizeByHeight = sceneSize.y / 2f;
            float sizeByWidth = sceneSize.x / 2f / targetCamera.aspect;
            float size = Mathf.Max(sizeByHeight, sizeByWidth);

            if (!Mathf.Approximately(targetCamera.orthographicSize, size)) targetCamera.orthographicSize = size;
        }
    }
}
