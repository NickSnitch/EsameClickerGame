using UnityEngine;

namespace DefaultNamespace
{
    public class CannonsManager : MonoBehaviour
    {
        public LayerMask cannonLayerMask;

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Camera cam = Camera.main;
                if (cam == null) return;

                Vector3 mousePos = Input.mousePosition;
                mousePos.z = -cam.transform.position.z;
                Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mousePos);
                RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 100, cannonLayerMask);
                if (hit.collider != null)
                {
                    Cannon cannon = hit.collider.GetComponent<Cannon>();
                    if (cannon != null)
                    {
                        cannon.OnClick();
                    }

                }
            }
        }
    }
}