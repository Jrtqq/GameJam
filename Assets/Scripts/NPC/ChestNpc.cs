using BlueBeard.DialogSystem;
using BlueBeard.Items;
using BlueBeard.Management.Contexts;
using System.Collections;
using UnityEngine;

namespace BlueBeard.NPC
{
    public class ChestNpc : MonoBehaviour
    {
        [SerializeField] private Transform testPos;

        private void OnEnable()
        {
            Debug.Log("Chest enable");

            StartCoroutine(Talk());
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out LoreItem item))
            {
                TextVisuilizer.Instance.Send(item.NpcText, testPos);
                PlayerContext.Instance.ScaleController.Add(Player.Scales.Scales.Compassion, item.Compassion);
                PlayerContext.Instance.ScaleController.Add(Player.Scales.Scales.Determination, item.Determination);

                if (item.GivesKey)
                {
                    Keys.Instance.Increment();
                }

                Destroy(item.gameObject);
            }
        }

        private IEnumerator Talk()
        {
            TextVisuilizer.Instance.Send("Милая девица! Подойди поближе, не бойся!", testPos);
            yield return new WaitForSeconds(4);
            TextVisuilizer.Instance.Send("Ты боишься, что он придет по твою душу? Хочешь выбраться из этого замка?", testPos);
            yield return new WaitForSeconds(5.6f);
            TextVisuilizer.Instance.Send("Знаешь, мы могли бы заключить взаимовыгодную сделку! Видишь ли, я проголодался.", testPos);
            yield return new WaitForSeconds(5.95f);
            TextVisuilizer.Instance.Send("Не могла бы ты принести мне местные диковинки? Ты мне - предметы, я тебе - ключ от выхода. Договорились?", testPos);
            yield return new WaitForSeconds(7.2f);
            TextVisuilizer.Instance.Send("Чудесно! Буду ждать твоего возвращения! Но поторопись...", testPos);
            yield return new WaitForSeconds(4.8f);
            TextVisuilizer.Instance.Send("...Иначе станешь пятой.", testPos);
            yield return new WaitForSeconds(3.15f);
        }
    }
}