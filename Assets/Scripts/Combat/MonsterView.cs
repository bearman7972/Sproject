// Version: v208 - MonsterView UI Component
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Sproject
{
    public class MonsterView : MonoBehaviour
    {
        [Header("UI References")]
        public TextMeshProUGUI nameText;
        public Slider hpBar;
        public TextMeshProUGUI hpText;
        public Image monsterImage;
        public Image intentIcon;
        public Transform buffContainer;
        
        private MonsterConfig currentMonster;
        private int currentHP;
        
        public void SetMonster(MonsterConfig config)
        {
            currentMonster = config;
            currentHP = config.maxHP;
            
            UpdateDisplay();
        }
        
        public void SetMonster(Monster monster)
        {
            // Legacy Monster 클래스 지원
            var config = ScriptableObject.CreateInstance<MonsterConfig>();
            config.monsterName = monster.name;
            config.monsterId = monster.id;
            config.maxHP = monster.hp;
            config.attack = monster.attack;
            config.defense = monster.defense;
            config.cp = monster.cp;
            config.exp = monster.exp;
            config.gold = monster.gold;
            
            SetMonster(config);
            currentHP = monster.currentHP;
            UpdateDisplay();
        }
        
        void UpdateDisplay()
        {
            if (currentMonster == null) return;
            
            if (nameText != null)
                nameText.text = currentMonster.monsterName;
            
            if (hpBar != null)
            {
                hpBar.maxValue = currentMonster.maxHP;
                hpBar.value = currentHP;
            }
            
            if (hpText != null)
                hpText.text = $"{currentHP}/{currentMonster.maxHP}";
            
            if (monsterImage != null && currentMonster.sprite != null)
            {
                monsterImage.sprite = currentMonster.sprite;
                monsterImage.color = currentMonster.tintColor;
            }
        }
        
        public void TakeDamage(int damage)
        {
            currentHP = Mathf.Max(0, currentHP - damage);
            UpdateDisplay();
            
            // 피격 애니메이션
            if (monsterImage != null)
            {
                StartCoroutine(FlashRed());
            }
        }
        
        System.Collections.IEnumerator FlashRed()
        {
            var originalColor = monsterImage.color;
            monsterImage.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            monsterImage.color = originalColor;
        }
        
        public bool IsAlive()
        {
            return currentHP > 0;
        }
        
        public void ShowIntent(string intentType)
        {
            if (intentIcon == null) return;
            
            // 의도 아이콘 표시 (공격, 방어 등)
            switch (intentType)
            {
                case "attack":
                    intentIcon.color = Color.red;
                    break;
                case "defend":
                    intentIcon.color = Color.blue;
                    break;
                default:
                    intentIcon.color = Color.gray;
                    break;
            }
        }
    }
}