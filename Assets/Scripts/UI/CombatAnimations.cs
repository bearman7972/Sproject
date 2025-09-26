// Version: v82 - RESTORED COMBAT ANIMATIONS
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Sproject
{
    public static class CombatAnimations
    {
        // v79 - Full animation system restored
        
        // Battle intro with VS screen
        public static IEnumerator ShowBattleIntro(string monsterName, int playerCP, int monsterCP, GameObject parent)
        {
            GameObject introObj = new GameObject("BattleIntro");
            introObj.transform.SetParent(parent.transform, false);
            
            var rect = introObj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Black background
            var bg = introObj.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.9f);
            
            // VS Text
            GameObject vsObj = new GameObject("VS");
            vsObj.transform.SetParent(introObj.transform, false);
            
            var vsRect = vsObj.AddComponent<RectTransform>();
            vsRect.anchorMin = new Vector2(0.4f, 0.4f);
            vsRect.anchorMax = new Vector2(0.6f, 0.6f);
            vsRect.offsetMin = Vector2.zero;
            vsRect.offsetMax = Vector2.zero;
            
            var vsText = vsObj.AddComponent<Text>();
            vsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            vsText.text = "VS";
            vsText.fontSize = 72;
            vsText.color = Color.red;
            vsText.alignment = TextAnchor.MiddleCenter;
            vsText.fontStyle = FontStyle.Bold;
            
            var vsOutline = vsObj.AddComponent<Outline>();
            vsOutline.effectColor = Color.white;
            vsOutline.effectDistance = new Vector2(3, 3);
            
            // Player info
            GameObject playerInfo = new GameObject("PlayerInfo");
            playerInfo.transform.SetParent(introObj.transform, false);
            
            var playerRect = playerInfo.AddComponent<RectTransform>();
            playerRect.anchorMin = new Vector2(0.05f, 0.4f);
            playerRect.anchorMax = new Vector2(0.35f, 0.6f);
            playerRect.offsetMin = Vector2.zero;
            playerRect.offsetMax = Vector2.zero;
            
            var playerText = playerInfo.AddComponent<Text>();
            playerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            playerText.text = $"플레이어\nCP: {playerCP}";
            playerText.fontSize = 24;
            playerText.color = Color.cyan;
            playerText.alignment = TextAnchor.MiddleCenter;
            
            // Monster info
            GameObject monsterInfo = new GameObject("MonsterInfo");
            monsterInfo.transform.SetParent(introObj.transform, false);
            
            var monsterRect = monsterInfo.AddComponent<RectTransform>();
            monsterRect.anchorMin = new Vector2(0.65f, 0.4f);
            monsterRect.anchorMax = new Vector2(0.95f, 0.6f);
            monsterRect.offsetMin = Vector2.zero;
            monsterRect.offsetMax = Vector2.zero;
            
            var monsterText = monsterInfo.AddComponent<Text>();
            monsterText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            monsterText.text = $"{monsterName}\nCP: {monsterCP}";
            monsterText.fontSize = 24;
            monsterText.color = Color.red;
            monsterText.alignment = TextAnchor.MiddleCenter;
            
            // Win rate prediction
            float winRate = (float)playerCP / (playerCP + monsterCP) * 100f;
            GameObject winRateObj = new GameObject("WinRate");
            winRateObj.transform.SetParent(introObj.transform, false);
            
            var winRateRect = winRateObj.AddComponent<RectTransform>();
            winRateRect.anchorMin = new Vector2(0.3f, 0.25f);
            winRateRect.anchorMax = new Vector2(0.7f, 0.35f);
            winRateRect.offsetMin = Vector2.zero;
            winRateRect.offsetMax = Vector2.zero;
            
            var winRateText = winRateObj.AddComponent<Text>();
            winRateText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            winRateText.text = $"예상 승률: {winRate:F1}%";
            winRateText.fontSize = 20;
            winRateText.color = Color.yellow;
            winRateText.alignment = TextAnchor.MiddleCenter;
            
            // Animate
            yield return AnimateFadeIn(introObj, 0.5f);
            yield return new WaitForSeconds(1.5f);
            
            // FIGHT! text
            GameObject fightObj = new GameObject("Fight");
            fightObj.transform.SetParent(introObj.transform, false);
            
            var fightRect = fightObj.AddComponent<RectTransform>();
            fightRect.anchorMin = new Vector2(0.3f, 0.45f);
            fightRect.anchorMax = new Vector2(0.7f, 0.55f);
            fightRect.offsetMin = Vector2.zero;
            fightRect.offsetMax = Vector2.zero;
            
            var fightText = fightObj.AddComponent<Text>();
            fightText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            fightText.text = "FIGHT!";
            fightText.fontSize = 64;
            fightText.color = Color.yellow;
            fightText.alignment = TextAnchor.MiddleCenter;
            fightText.fontStyle = FontStyle.Bold;
            
            // Flash effect
            yield return AnimateFlash(fightObj, 3);
            yield return new WaitForSeconds(0.5f);
            
            // Fade out
            yield return AnimateFadeOut(introObj, 0.5f);
            Object.Destroy(introObj);
        }
        
        // Card placement animation
        public static IEnumerator AnimateCardPlacement(GameObject card, Transform targetSlot)
        {
            if (card == null || targetSlot == null) yield break;
            
            Vector3 startPos = card.transform.position;
            Vector3 endPos = targetSlot.position;
            float startScale = 1.2f;
            
            card.transform.localScale = Vector3.one * startScale;
            
            float duration = 0.4f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Smooth curve
                t = t * t * (3f - 2f * t);
                
                card.transform.position = Vector3.Lerp(startPos, endPos, t);
                card.transform.localScale = Vector3.Lerp(Vector3.one * startScale, Vector3.one, t);
                
                yield return null;
            }
            
            card.transform.SetParent(targetSlot, false);
            card.transform.localPosition = Vector3.zero;
            card.transform.localScale = Vector3.one;
            
            // Impact effect
            yield return AnimateImpact(card);
        }
        
        // Card collision animations based on type
        public static IEnumerator AnimateCardCollision(GameObject playerCard, GameObject monsterCard, string interactionType)
        {
            if (playerCard == null || monsterCard == null) yield break;
            
            switch (interactionType)
            {
                case "attack_vs_attack":
                    // Cards clash in the middle - damage reduced by 50%
                    yield return AnimateClash(playerCard, monsterCard);
                    break;
                    
                case "attack_vs_defense":
                    // Attack bounces off defense
                    yield return AnimateBounce(playerCard, monsterCard);
                    break;
                    
                case "attack_vs_evade":
                    // Attack misses or hits evade card
                    bool evadeSuccess = Random.Range(0f, 1f) < 0.6f; // 60% evade chance
                    if (evadeSuccess)
                        yield return AnimateEvadeSuccess(playerCard, monsterCard);
                    else
                        yield return AnimateEvadeFail(playerCard, monsterCard);
                    break;
                    
                case "defense_vs_evade":
                    // Both defensive cards - minimal interaction
                    yield return AnimateDefensiveStance(playerCard, monsterCard);
                    break;
                    
                case "evade_vs_evade":
                    // Both evading - dance around each other
                    yield return AnimateDoubleDodge(playerCard, monsterCard);
                    break;
                    
                case "special":
                    // Special effect
                    yield return AnimateSpecial(playerCard, monsterCard);
                    break;
                    
                default:
                    // Default pulse
                    yield return AnimatePulse(playerCard);
                    yield return AnimatePulse(monsterCard);
                    break;
            }
        }
        
        static IEnumerator AnimateClash(GameObject card1, GameObject card2)
        {
            // Move cards toward center
            Vector3 pos1 = card1.transform.position;
            Vector3 pos2 = card2.transform.position;
            Vector3 center = (pos1 + pos2) / 2;
            
            float duration = 0.3f;
            float elapsed = 0;
            
            // Rush toward each other
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = t * t; // Accelerate
                
                card1.transform.position = Vector3.Lerp(pos1, center, t);
                card2.transform.position = Vector3.Lerp(pos2, center, t);
                
                // Rotate cards
                card1.transform.Rotate(0, 0, 360 * Time.deltaTime);
                card2.transform.Rotate(0, 0, -360 * Time.deltaTime);
                
                yield return null;
            }
            
            // Impact effect - both cards damaged
            CreateImpactEffect(center);
            
            // Flash red to show damage
            var img1 = card1.GetComponent<Image>();
            var img2 = card2.GetComponent<Image>();
            Color orig1 = img1 ? img1.color : Color.white;
            Color orig2 = img2 ? img2.color : Color.white;
            
            if (img1) img1.color = Color.red;
            if (img2) img2.color = Color.red;
            
            // Shake on impact
            yield return AnimateShake(card1, 0.2f, 15f);
            
            // Show damage reduction text
            ShowDamageReductionText(center, "데미지 50% 감소!");
            
            // Bounce back damaged
            elapsed = 0;
            while (elapsed < duration * 1.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration * 1.5f);
                
                // Elastic bounce with wobble
                float wobble = Mathf.Sin(t * Mathf.PI * 3) * (1 - t) * 0.1f;
                
                card1.transform.position = Vector3.Lerp(center, pos1, t) + Vector3.up * wobble * 50;
                card2.transform.position = Vector3.Lerp(center, pos2, t) - Vector3.up * wobble * 50;
                
                // Restore color gradually
                if (img1) img1.color = Color.Lerp(Color.red, orig1, t);
                if (img2) img2.color = Color.Lerp(Color.red, orig2, t);
                
                yield return null;
            }
            
            // Reset rotation
            card1.transform.rotation = Quaternion.identity;
            card2.transform.rotation = Quaternion.identity;
        }
        
        static IEnumerator AnimateBounce(GameObject attacker, GameObject defender)
        {
            Vector3 startPos = attacker.transform.position;
            Vector3 targetPos = defender.transform.position;
            
            // Move attacker toward defender
            float duration = 0.2f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                attacker.transform.position = Vector3.Lerp(startPos, targetPos, t * 0.8f);
                yield return null;
            }
            
            // Defender blocks (scales up)
            defender.transform.localScale = Vector3.one * 1.3f;
            
            // Flash defense color
            var defenderImage = defender.GetComponent<Image>();
            if (defenderImage != null)
            {
                Color original = defenderImage.color;
                defenderImage.color = Color.blue;
                yield return new WaitForSeconds(0.1f);
                defenderImage.color = original;
            }
            
            // Attacker bounces back
            elapsed = 0;
            while (elapsed < duration * 1.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration * 1.5f);
                
                // Elastic bounce
                float bounce = Mathf.Sin(t * Mathf.PI * 2) * 0.2f * (1 - t);
                Vector3 bouncePos = Vector3.Lerp(targetPos, startPos, t);
                bouncePos.x += bounce * 50;
                
                attacker.transform.position = bouncePos;
                yield return null;
            }
            
            // Reset scales
            defender.transform.localScale = Vector3.one;
            attacker.transform.position = startPos;
        }
        
        static IEnumerator AnimateEvadeSuccess(GameObject attacker, GameObject evader)
        {
            Vector3 startPos = attacker.transform.position;
            Vector3 targetPos = evader.transform.position;
            
            // Evader dodges
            Vector3 dodgePos = evader.transform.position + Vector3.right * 50;
            
            float duration = 0.3f;
            float elapsed = 0;
            
            // Evader moves aside
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                evader.transform.position = Vector3.Lerp(targetPos, dodgePos, t);
                yield return null;
            }
            
            // Attacker swooshes past
            elapsed = 0;
            Vector3 overshoot = targetPos + (targetPos - startPos).normalized * 100;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                attacker.transform.position = Vector3.Lerp(startPos, overshoot, t);
                
                // Rotate while missing
                attacker.transform.Rotate(0, 0, 720 * Time.deltaTime);
                yield return null;
            }
            
            // Return to positions
            elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                evader.transform.position = Vector3.Lerp(dodgePos, targetPos, t);
                attacker.transform.position = Vector3.Lerp(overshoot, startPos, t);
                yield return null;
            }
            
            // Reset rotation
            attacker.transform.rotation = Quaternion.identity;
        }
        
        static IEnumerator AnimateSpecial(GameObject card1, GameObject card2)
        {
            // Rainbow effect
            float duration = 1f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Rotate both cards
                card1.transform.Rotate(0, 0, 360 * Time.deltaTime);
                card2.transform.Rotate(0, 0, -360 * Time.deltaTime);
                
                // Scale pulse
                float scale = 1 + Mathf.Sin(t * Mathf.PI * 4) * 0.2f;
                card1.transform.localScale = Vector3.one * scale;
                card2.transform.localScale = Vector3.one * scale;
                
                // Color cycle
                var image1 = card1.GetComponent<Image>();
                var image2 = card2.GetComponent<Image>();
                
                if (image1 != null)
                {
                    image1.color = Color.HSVToRGB(t, 0.8f, 1f);
                }
                if (image2 != null)
                {
                    image2.color = Color.HSVToRGB(1 - t, 0.8f, 1f);
                }
                
                yield return null;
            }
            
            // Reset
            card1.transform.rotation = Quaternion.identity;
            card2.transform.rotation = Quaternion.identity;
            card1.transform.localScale = Vector3.one;
            card2.transform.localScale = Vector3.one;
            
            var img1 = card1.GetComponent<Image>();
            var img2 = card2.GetComponent<Image>();
            if (img1 != null) img1.color = Color.white;
            if (img2 != null) img2.color = Color.white;
        }
        
        // Victory animation
        public static IEnumerator ShowVictoryAnimation(GameObject parent)
        {
            GameObject victoryObj = new GameObject("Victory");
            victoryObj.transform.SetParent(parent.transform, false);
            
            var rect = victoryObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.2f, 0.3f);
            rect.anchorMax = new Vector2(0.8f, 0.7f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Background panel
            var bg = victoryObj.AddComponent<Image>();
            bg.color = new Color(0, 0.5f, 0, 0.9f);
            
            var outline = victoryObj.AddComponent<Outline>();
            outline.effectColor = Color.yellow;
            outline.effectDistance = new Vector2(3, 3);
            
            // Victory text
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(victoryObj.transform, false);
            
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "🎉 VICTORY! 🎉\n\n승리했습니다!";
            text.fontSize = 48;
            text.color = Color.yellow;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            
            // Animate entrance
            victoryObj.transform.localScale = Vector3.zero;
            yield return AnimateScale(victoryObj, 0, 1.2f, 0.3f);
            yield return AnimateScale(victoryObj, 1.2f, 1f, 0.1f);
            
            // Particle effects (simplified)
            for (int i = 0; i < 5; i++)
            {
                CreateParticle(parent, Color.yellow);
                yield return new WaitForSeconds(0.1f);
            }
            
            yield return new WaitForSeconds(1f);
            
            // Fade out
            yield return AnimateFadeOut(victoryObj, 0.5f);
            Object.Destroy(victoryObj);
        }
        
        // Defeat animation
        public static IEnumerator ShowDefeatAnimation(GameObject parent)
        {
            GameObject defeatObj = new GameObject("Defeat");
            defeatObj.transform.SetParent(parent.transform, false);
            
            var rect = defeatObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.2f, 0.3f);
            rect.anchorMax = new Vector2(0.8f, 0.7f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Background panel
            var bg = defeatObj.AddComponent<Image>();
            bg.color = new Color(0.5f, 0, 0, 0.9f);
            
            var outline = defeatObj.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(3, 3);
            
            // Defeat text
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(defeatObj.transform, false);
            
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "💀 DEFEAT... 💀\n\n패배했습니다...";
            text.fontSize = 48;
            text.color = Color.red;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            
            // Animate entrance (drop down)
            Vector3 startPos = defeatObj.transform.localPosition + Vector3.up * 500;
            Vector3 endPos = defeatObj.transform.localPosition;
            
            defeatObj.transform.localPosition = startPos;
            
            float duration = 0.5f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Bounce effect
                t = 1 - Mathf.Pow(1 - t, 3);
                
                defeatObj.transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }
            
            // Shake effect
            yield return AnimateShake(defeatObj, 0.5f, 10f);
            
            yield return new WaitForSeconds(1f);
            
            // Fade out
            yield return AnimateFadeOut(defeatObj, 0.5f);
            Object.Destroy(defeatObj);
        }
        
        // Helper animations
        static IEnumerator AnimatePulse(GameObject obj)
        {
            if (obj == null) yield break;
            
            Vector3 originalScale = obj.transform.localScale;
            Vector3 targetScale = originalScale * 1.3f;
            
            // Scale up
            yield return AnimateScale(obj, originalScale.x, targetScale.x, 0.2f);
            
            // Scale down
            yield return AnimateScale(obj, targetScale.x, originalScale.x, 0.2f);
        }
        
        static IEnumerator AnimateScale(GameObject obj, float from, float to, float duration)
        {
            if (obj == null) yield break;
            
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = Mathf.Lerp(from, to, t);
                obj.transform.localScale = Vector3.one * scale;
                yield return null;
            }
            obj.transform.localScale = Vector3.one * to;
        }
        
        static IEnumerator AnimateFlash(GameObject obj, int flashes)
        {
            if (obj == null) yield break;
            
            var image = obj.GetComponent<Image>();
            var text = obj.GetComponent<Text>();
            
            for (int i = 0; i < flashes; i++)
            {
                if (image != null) image.enabled = false;
                if (text != null) text.enabled = false;
                yield return new WaitForSeconds(0.1f);
                
                if (image != null) image.enabled = true;
                if (text != null) text.enabled = true;
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        static IEnumerator AnimateFadeIn(GameObject obj, float duration)
        {
            if (obj == null) yield break;
            
            var canvasGroup = obj.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = obj.AddComponent<CanvasGroup>();
            
            canvasGroup.alpha = 0;
            
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = elapsed / duration;
                yield return null;
            }
            canvasGroup.alpha = 1;
        }
        
        static IEnumerator AnimateFadeOut(GameObject obj, float duration)
        {
            if (obj == null) yield break;
            
            var canvasGroup = obj.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = obj.AddComponent<CanvasGroup>();
            
            canvasGroup.alpha = 1;
            
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = 1 - (elapsed / duration);
                yield return null;
            }
            canvasGroup.alpha = 0;
        }
        
        static IEnumerator AnimateShake(GameObject obj, float duration, float magnitude)
        {
            if (obj == null) yield break;
            
            Vector3 originalPos = obj.transform.localPosition;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;
                
                obj.transform.localPosition = originalPos + new Vector3(x, y, 0);
                yield return null;
            }
            
            obj.transform.localPosition = originalPos;
        }
        
        static IEnumerator AnimateImpact(GameObject obj)
        {
            if (obj == null) yield break;
            
            // Quick scale bounce
            yield return AnimateScale(obj, 1f, 0.9f, 0.05f);
            yield return AnimateScale(obj, 0.9f, 1.1f, 0.05f);
            yield return AnimateScale(obj, 1.1f, 1f, 0.05f);
        }
        
        static void CreateParticle(GameObject parent, Color color)
        {
            GameObject particle = new GameObject("Particle");
            particle.transform.SetParent(parent.transform, false);
            
            var rect = particle.AddComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(
                Random.Range(-200, 200),
                Random.Range(-200, 200)
            );
            rect.sizeDelta = new Vector2(20, 20);
            
            var image = particle.AddComponent<Image>();
            image.color = color;
            
            // Animate and destroy
            MonoBehaviour mb = parent.GetComponent<MonoBehaviour>();
            if (mb != null)
            {
                mb.StartCoroutine(AnimateParticle(particle));
            }
        }
        
        static IEnumerator AnimateParticle(GameObject particle)
        {
            if (particle == null) yield break;
            
            float duration = 1f;
            float elapsed = 0;
            Vector3 startPos = particle.transform.localPosition;
            Vector3 endPos = startPos + Vector3.up * 100;
            
            var image = particle.GetComponent<Image>();
            Color startColor = image.color;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                particle.transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                
                if (image != null)
                {
                    Color c = startColor;
                    c.a = 1 - t;
                    image.color = c;
                }
                
                yield return null;
            }
            
            Object.Destroy(particle);
        }
        
        // New animation methods for v89
        static IEnumerator AnimateEvadeFail(GameObject attacker, GameObject evader)
        {
            Vector3 evaderPos = evader.transform.position;
            Vector3 attackerPos = attacker.transform.position;
            
            // Evader tries to dodge but fails
            Vector3 dodgeAttempt = evaderPos + Vector3.right * 30;
            
            float duration = 0.2f;
            float elapsed = 0;
            
            // Start dodge
            while (elapsed < duration / 2)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration / 2);
                evader.transform.position = Vector3.Lerp(evaderPos, dodgeAttempt, t);
                yield return null;
            }
            
            // Attacker hits the evading card
            Vector3 hitPos = evader.transform.position;
            elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                attacker.transform.position = Vector3.Lerp(attackerPos, hitPos, t);
                yield return null;
            }
            
            // Impact on evader
            CreateImpactEffect(hitPos);
            yield return AnimateShake(evader, 0.3f, 20f);
            
            // Flash red on evader
            var evaderImg = evader.GetComponent<Image>();
            if (evaderImg)
            {
                Color orig = evaderImg.color;
                evaderImg.color = Color.red;
                yield return new WaitForSeconds(0.2f);
                evaderImg.color = orig;
            }
            
            // Return to positions
            elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                evader.transform.position = Vector3.Lerp(hitPos, evaderPos, t);
                attacker.transform.position = Vector3.Lerp(hitPos, attackerPos, t);
                yield return null;
            }
        }
        
        static IEnumerator AnimateDefensiveStance(GameObject card1, GameObject card2)
        {
            // Both cards take defensive positions
            Vector3 pos1 = card1.transform.position;
            Vector3 pos2 = card2.transform.position;
            
            // Pull back slightly
            Vector3 defensive1 = pos1 - (pos2 - pos1).normalized * 30;
            Vector3 defensive2 = pos2 - (pos1 - pos2).normalized * 30;
            
            float duration = 0.4f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                card1.transform.position = Vector3.Lerp(pos1, defensive1, t);
                card2.transform.position = Vector3.Lerp(pos2, defensive2, t);
                
                // Defensive glow
                float alpha = Mathf.PingPong(t * 2, 1);
                var img1 = card1.GetComponent<Image>();
                var img2 = card2.GetComponent<Image>();
                
                if (img1) img1.color = Color.Lerp(Color.white, Color.blue, alpha * 0.5f);
                if (img2) img2.color = Color.Lerp(Color.white, Color.blue, alpha * 0.5f);
                
                yield return null;
            }
            
            yield return new WaitForSeconds(0.3f);
            
            // Return to position
            elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                card1.transform.position = Vector3.Lerp(defensive1, pos1, t);
                card2.transform.position = Vector3.Lerp(defensive2, pos2, t);
                
                var img1 = card1.GetComponent<Image>();
                var img2 = card2.GetComponent<Image>();
                if (img1) img1.color = Color.white;
                if (img2) img2.color = Color.white;
                
                yield return null;
            }
        }
        
        static IEnumerator AnimateDoubleDodge(GameObject card1, GameObject card2)
        {
            // Both cards dance around each other
            Vector3 pos1 = card1.transform.position;
            Vector3 pos2 = card2.transform.position;
            Vector3 center = (pos1 + pos2) / 2;
            
            float duration = 1f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float angle = t * Mathf.PI * 2;
                
                // Circular motion around center
                float radius = 50;
                card1.transform.position = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
                card2.transform.position = center + new Vector3(Mathf.Cos(angle + Mathf.PI) * radius, Mathf.Sin(angle + Mathf.PI) * radius, 0);
                
                // Spin cards
                card1.transform.Rotate(0, 0, 720 * Time.deltaTime);
                card2.transform.Rotate(0, 0, -720 * Time.deltaTime);
                
                // Trail effect
                if ((int)(t * 10) % 2 == 0)
                {
                    CreateTrailEffect(card1.transform.position, Color.green);
                    CreateTrailEffect(card2.transform.position, Color.green);
                }
                
                yield return null;
            }
            
            // Return to positions
            elapsed = 0;
            while (elapsed < duration / 2)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration / 2);
                
                card1.transform.position = Vector3.Lerp(card1.transform.position, pos1, t);
                card2.transform.position = Vector3.Lerp(card2.transform.position, pos2, t);
                
                yield return null;
            }
            
            // Reset rotation
            card1.transform.rotation = Quaternion.identity;
            card2.transform.rotation = Quaternion.identity;
        }
        
        static void CreateImpactEffect(Vector3 position)
        {
            // This would create a visual impact effect at the position
            // For now, just log it
            Debug.Log($"Impact at {position}");
        }
        
        static void ShowDamageReductionText(Vector3 position, string text)
        {
            // This would show floating text
            // For now, just log it
            Debug.Log(text);
        }
        
        static void CreateTrailEffect(Vector3 position, Color color)
        {
            // This would create a trail particle
            // For now, just log it
            Debug.Log($"Trail at {position}");
        }
    }
}