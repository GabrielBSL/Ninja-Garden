using NGarden.Audio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NGarden.Scenario.Props
{
    public class Fan : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player"))
            {
                return;
            }


            AudioManager.instance.PlaySFX("Fan");
        }
    }
}
