using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Lovatto.MiniMap
{
    public sealed class MapPointerScript : bl_MapPointerBase
    {
        public string PlayerTag = "Player";
        public MeshRenderer m_Render;

        public UnityEvent onReached;

        /// <param name="c"></param>
        public override void SetColor(Color c)
        {
            if (m_Render == null) return;

            GetComponent<bl_MiniMapEntityBase>().SetIconColor(c);
            c.a = 0.25f;
            m_Render.material.SetColor("_TintColor", c);
        }
        
        /// <param name="c"></param>
        void OnTriggerEnter(Collider c)
        {
            if (c.CompareTag(PlayerTag))
            {
                Destroy(gameObject);
                onReached.Invoke();
            }
        }
    }
}