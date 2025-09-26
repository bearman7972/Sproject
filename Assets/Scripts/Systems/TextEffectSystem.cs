// Version: v55-fixed
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Text;
using System;

namespace Sproject
{
    public class TextEffectSystem : MonoBehaviour
    {
        public static TextEffectSystem Instance { get; private set; }
        
        private Text targetText;
        private string originalText;
        private string processedText;
        private bool isAnimating = false;
        
        public float defaultTypeSpeed = 0.03f;
        private float currentTypeSpeed;
        private Coroutine typewriterCoroutine;
        
        // 효과 설정
        private bool enableBoldEffect = true;
        private bool enableColorEffect = true;
        private bool enableShakeEffect = false;
        
        // typeSpeed 프로퍼티 추가 (SettingsUI에서 사용)
        public float typeSpeed 
        { 
            get { return defaultTypeSpeed; }
            set { defaultTypeSpeed = value; }
        }
        
        // 커스텀 태그 정의
        private readonly Dictionary<string, string> customTags = new Dictionary<string, string>
        {
            // 크기
            {"[big]", "<size=30>"}, {"[/big]", "</size>"},
            {"[small]", "<size=14>"}, {"[/small]", "</size>"},
            {"[huge]", "<size=40>"}, {"[/huge]", "</size>"},
            
            // 색상
            {"[red]", "<color=#ff4444>"}, {"[/red]", "</color>"},
            {"[green]", "<color=#44ff44>"}, {"[/green]", "</color>"},
            {"[blue]", "<color=#4488ff>"}, {"[/blue]", "</color>"},
            {"[yellow]", "<color=#ffff44>"}, {"[/yellow]", "</color>"},
            {"[gold]", "<color=#FFD700>"}, {"[/gold]", "</color>"},
            {"[purple]", "<color=#ff44ff>"}, {"[/purple]", "</color>"},
            {"[gray]", "<color=#888888>"}, {"[/gray]", "</color>"},
            
            // 스타일
            {"[b]", "<b>"}, {"[/b]", "</b>"},
            {"[i]", "<i>"}, {"[/i]", "</i>"},
            {"[u]", "<u>"}, {"[/u]", "</u>"}
        };
        
        // 특수 효과 태그 (애니메이션용)
        private readonly HashSet<string> animationTags = new HashSet<string>
        {
            "shake", "wave", "rainbow", "fade", "glow"
        };
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        
        public void Initialize(Text text)
        {
            targetText = text;
            targetText.supportRichText = true;
        }
        
        public void DisplayText(string text, bool instant = false)
        {
            if (targetText == null) return;
            
            // v55 - Check if GameObject is active before starting coroutine
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[TextEffectSystem] GameObject not active, displaying text instantly");
                targetText.text = text;
                originalText = text;  // v55 fixed: use existing variable
                processedText = text;
                isAnimating = false;
                return;
            }
            
            // 기존 코루틴 안전하게 중지
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
                typewriterCoroutine = null;
            }
            
            originalText = text;
            processedText = "";
            isAnimating = false;
            
            if (instant)
            {
                processedText = ProcessAllTags(text);
                targetText.text = processedText;
                isAnimating = false;
            }
            else
            {
                // 새 코루틴 시작
                typewriterCoroutine = StartCoroutine(TypeTextSimplified(text));
            }
        }
        
        string ProcessAllTags(string input)
        {
            string result = input;
            
            // 커스텀 태그를 Unity 리치 텍스트로 변환
            foreach (var tag in customTags)
            {
                result = result.Replace(tag.Key, tag.Value);
            }
            
            // 애니메이션 태그 제거 (표시용)
            foreach (var animTag in animationTags)
            {
                result = Regex.Replace(result, $@"\[{animTag}\](.*?)\[/{animTag}\]", "$1");
            }
            
            // 속도 태그 제거
            result = Regex.Replace(result, @"\[speed=[\d.]+\]", "");
            result = Regex.Replace(result, @"\[pause=[\d.]+\]", "");
            
            return result;
        }
        
        // 단순화된 타이핑 방식 - 태그를 무시하고 실제 보이는 텍스트만 타이핑
        IEnumerator TypeTextSimplified(string text)
        {
            isAnimating = true;
            
            // 초기화
            if (targetText != null)
                targetText.text = "";
            
            currentTypeSpeed = defaultTypeSpeed;
            
            // 먼저 전체 텍스트를 처리해서 최종 형태를 만들어둠
            string finalText = ProcessAllTags(text);
            
            // Rich Text 태그를 제거한 순수 텍스트 추출
            string plainText = Regex.Replace(finalText, @"<[^>]+>", "");
            
            // 빈 텍스트 체크
            if (string.IsNullOrEmpty(plainText))
            {
                if (targetText != null)
                    targetText.text = finalText;
                isAnimating = false;
                yield break;
            }
            
            // 타이핑 효과 - 실제 문자만 카운트
            int visibleCharCount = 0;
            
            for (int i = 0; i < plainText.Length; i++)
            {
                // 중간에 중단되었는지 확인
                if (!isAnimating || targetText == null)
                {
                    yield break;
                }
                
                visibleCharCount++;
                
                // Rich Text를 유지하면서 부분 텍스트 표시
                string substring = GetRichTextSubstring(finalText, visibleCharCount);
                if (targetText != null)
                    targetText.text = substring;
                
                // 타이핑 효과
                if (plainText[i] != ' ' && plainText[i] != '\n')
                {
                    yield return new WaitForSeconds(currentTypeSpeed);
                }
                else if (plainText[i] == '\n')
                {
                    yield return new WaitForSeconds(currentTypeSpeed * 3);
                }
            }
            
            // 최종 텍스트 설정
            processedText = finalText;
            if (targetText != null)
                targetText.text = processedText;
            
            isAnimating = false;
            typewriterCoroutine = null;
        }
        
        // Rich Text를 유지하면서 n개의 문자만 표시
        string GetRichTextSubstring(string richText, int visibleChars)
        {
            StringBuilder result = new StringBuilder();
            int charCount = 0;
            bool inTag = false;
            
            for (int i = 0; i < richText.Length; i++)
            {
                char c = richText[i];
                
                if (c == '<')
                {
                    inTag = true;
                    result.Append(c);
                }
                else if (c == '>')
                {
                    inTag = false;
                    result.Append(c);
                }
                else if (inTag)
                {
                    result.Append(c);
                }
                else
                {
                    if (charCount < visibleChars)
                    {
                        result.Append(c);
                        charCount++;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            
            // 열린 태그 닫기
            return CloseOpenTags(result.ToString());
        }
        
        // 열린 태그를 자동으로 닫기
        string CloseOpenTags(string text)
        {
            Stack<string> openTags = new Stack<string>();
            int i = 0;
            
            while (i < text.Length)
            {
                if (text[i] == '<')
                {
                    int tagEnd = text.IndexOf('>', i);
                    if (tagEnd != -1)
                    {
                        string tag = text.Substring(i, tagEnd - i + 1);
                        
                        if (tag.StartsWith("</"))
                        {
                            // 닫는 태그
                            if (openTags.Count > 0)
                                openTags.Pop();
                        }
                        else if (!tag.Contains("/"))
                        {
                            // 여는 태그
                            string tagName = GetTagName(tag);
                            if (!string.IsNullOrEmpty(tagName))
                                openTags.Push(tagName);
                        }
                        
                        i = tagEnd + 1;
                    }
                    else
                    {
                        i++;
                    }
                }
                else
                {
                    i++;
                }
            }
            
            // 열린 태그들을 역순으로 닫기
            StringBuilder result = new StringBuilder(text);
            while (openTags.Count > 0)
            {
                string tagName = openTags.Pop();
                result.Append($"</{tagName}>");
            }
            
            return result.ToString();
        }
        
        // 태그 이름 추출
        string GetTagName(string tag)
        {
            if (tag.StartsWith("<color"))
                return "color";
            else if (tag == "<b>")
                return "b";
            else if (tag == "<i>")
                return "i";
            else if (tag == "<u>")
                return "u";
            else if (tag.StartsWith("<size"))
                return "size";
            
            return "";
        }
        
        public void CompleteAnimation()
        {
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
                typewriterCoroutine = null;
            }
            
            if (string.IsNullOrEmpty(processedText))
            {
                processedText = ProcessAllTags(originalText);
            }
            
            if (targetText != null)
                targetText.text = processedText;
            
            isAnimating = false;
        }
        
        void PlayTypeSound()
        {
            // TODO: 타이핑 사운드 효과 추가
            // AudioManager.Instance?.PlayTypeSound();
        }
        
        public void SkipAnimation()
        {
            CompleteAnimation();
        }
        
        public bool IsAnimating => isAnimating;
        
        // 특수 효과 적용 (선택적)
        public void ApplyShakeEffect(float intensity = 2f)
        {
            if (targetText != null)
            {
                StartCoroutine(ShakeText(intensity));
            }
        }
        
        IEnumerator ShakeText(float intensity)
        {
            Vector3 originalPos = targetText.transform.localPosition;
            float duration = 0.5f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                float x = UnityEngine.Random.Range(-intensity, intensity);
                float y = UnityEngine.Random.Range(-intensity, intensity);
                targetText.transform.localPosition = originalPos + new Vector3(x, y, 0);
                
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            targetText.transform.localPosition = originalPos;
        }
        
        // 페이드 인 효과
        public void FadeIn(float duration = 1f)
        {
            StartCoroutine(FadeInCoroutine(duration));
        }
        
        IEnumerator FadeInCoroutine(float duration)
        {
            Color originalColor = targetText.color;
            Color fadeColor = originalColor;
            fadeColor.a = 0;
            targetText.color = fadeColor;
            
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                fadeColor.a = Mathf.Lerp(0, originalColor.a, elapsed / duration);
                targetText.color = fadeColor;
                yield return null;
            }
            
            targetText.color = originalColor;
        }
    }
    
    // 텍스트 효과 사용 예시
    public static class TextEffectExamples
    {
        public const string EXAMPLE_1 = "[b]용감한 모험가[/b]여, [gold]황금 보물[/gold]을 찾았습니다!";
        public const string EXAMPLE_2 = "[big][red]위험![/red][/big] [shake]거대한 용[/shake]이 나타났습니다!";
        public const string EXAMPLE_3 = "[i]조용히...[/i] [pause=1.0] [speed=0.1]무언가 다가오고 있습니다...[/speed]";
        public const string EXAMPLE_4 = "[green]체력 회복![/green] HP가 [b]+20[/b] 회복되었습니다.";
    }
}