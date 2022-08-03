using UnityEngine;

namespace NGarden.Utils
{
    public class DrawingRaycast2D : MonoBehaviour
    {
        public static RaycastHit2D BoxCast(Vector2 origin, Vector2 size, Vector2 direction, float distance, LayerMask layer, Color noHitColor, Color hitColor, float duration = .02f)
        {
            //Instancia uma caixa dada as medidas fornecidas que serão usadas para verificar colisões com a layer passada pelo jogador
            var hit = Physics2D.BoxCast(
                origin,
                size,
                0,
                direction,
                distance,
                layer);

            //Seta a cor da caixa, dependendo de se a caixa registrou alguma colisão ou não
            Color boxColor = hit.collider ? hitColor : noHitColor;

            //Desenha a caixa no editor da Unity
            Debug.DrawRay(origin - (size / 2), Vector2.up * size.y, boxColor, duration);
            Debug.DrawRay(origin - (size / 2), Vector2.right * size.x, boxColor, duration);
            Debug.DrawRay(origin + (size / 2), Vector2.left * size.x, boxColor, duration);
            Debug.DrawRay(origin + (size / 2), Vector2.down * size.y, boxColor, duration);
            
            return hit;
        }

        public static RaycastHit2D[] BoxCastAll(Vector2 origin, Vector2 size, Vector2 direction, float distance, LayerMask layer, Color noHitColor, Color hitColor, float duration = .02f)
        {
            //Instancia uma caixa dada as medidas fornecidas que serão usadas para verificar colisões com a layer passada pelo jogador
            var hit = Physics2D.BoxCastAll(
                origin,
                size,
                0,
                direction,
                distance,
                layer);

            //Seta a cor da caixa, dependendo de se a caixa registrou alguma colisão ou não
            Color boxColor = hit.Length > 0 ? hitColor : noHitColor;

            //Desenha a caixa no editor da Unity
            Debug.DrawRay(origin - (size / 2), Vector2.up * size.y, boxColor, duration);
            Debug.DrawRay(origin - (size / 2), Vector2.right * size.x, boxColor, duration);
            Debug.DrawRay(origin + (size / 2), Vector2.left * size.x, boxColor, duration);
            Debug.DrawRay(origin + (size / 2), Vector2.down * size.y, boxColor, duration);

            return hit;
        }
    }
}

