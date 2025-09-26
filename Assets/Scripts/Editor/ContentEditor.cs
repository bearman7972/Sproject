// Version: v83 - Content Editor System
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Sproject
{
    public class ContentEditorWindow : EditorWindow
    {
        private enum ContentType { Monster, Story, Item, Skill }
        private ContentType currentType = ContentType.Monster;
        private Vector2 scrollPos;
        private string jsonPreview = "";
        
        // Monster fields
        private string monsterId = "monster_";
        private string monsterName = "";
        private int monsterCP = 10;
        private int monsterTalkReqDiv = 10;
        
        // Story fields  
        private string storyId = "story_";
        private string storyType = "Short";
        private string storyText = "";
        
        // Item fields
        private string itemId = "item_";
        private string itemName = "";
        private int itemPrice = 100;
        
        // Skill fields
        private string skillId = "skill_";
        private string skillName = "";

        [MenuItem("Sproject/Content Editor")]
        public static void ShowWindow()
        {
            GetWindow<ContentEditorWindow>("Content Editor");
        }

        void OnGUI()
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Toggle(currentType == ContentType.Monster, "Monster", "Button"))
                currentType = ContentType.Monster;
            if (GUILayout.Toggle(currentType == ContentType.Story, "Story", "Button"))
                currentType = ContentType.Story;
            if (GUILayout.Toggle(currentType == ContentType.Item, "Item", "Button"))
                currentType = ContentType.Item;
            if (GUILayout.Toggle(currentType == ContentType.Skill, "Skill", "Button"))
                currentType = ContentType.Skill;
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
            
            switch (currentType)
            {
                case ContentType.Monster:
                    DrawMonsterEditor();
                    break;
                case ContentType.Story:
                    DrawStoryEditor();
                    break;
                case ContentType.Item:
                    DrawItemEditor();
                    break;
                case ContentType.Skill:
                    DrawSkillEditor();
                    break;
            }
            
            EditorGUILayout.EndScrollView();
            
            if (GUILayout.Button("Generate & Save", GUILayout.Height(30)))
            {
                GenerateAndSave();
            }
            
            if (!string.IsNullOrEmpty(jsonPreview))
            {
                EditorGUILayout.TextArea(jsonPreview, GUILayout.Height(150));
            }
        }
        
        void DrawMonsterEditor()
        {
            EditorGUILayout.LabelField("Monster Editor", EditorStyles.boldLabel);
            monsterId = EditorGUILayout.TextField("ID:", monsterId);
            monsterName = EditorGUILayout.TextField("Name:", monsterName);
            monsterCP = EditorGUILayout.IntField("Combat Power:", monsterCP);
            monsterTalkReqDiv = EditorGUILayout.IntField("Talk Req DIV:", monsterTalkReqDiv);
        }
        
        void DrawStoryEditor()
        {
            EditorGUILayout.LabelField("Story Editor", EditorStyles.boldLabel);
            storyId = EditorGUILayout.TextField("ID:", storyId);
            storyType = EditorGUILayout.TextField("Type:", storyType);
            storyText = EditorGUILayout.TextArea(storyText, GUILayout.Height(100));
        }
        
        void DrawItemEditor()
        {
            EditorGUILayout.LabelField("Item Editor", EditorStyles.boldLabel);
            itemId = EditorGUILayout.TextField("ID:", itemId);
            itemName = EditorGUILayout.TextField("Name:", itemName);
            itemPrice = EditorGUILayout.IntField("Price:", itemPrice);
        }
        
        void DrawSkillEditor()
        {
            EditorGUILayout.LabelField("Skill Editor", EditorStyles.boldLabel);
            skillId = EditorGUILayout.TextField("ID:", skillId);
            skillName = EditorGUILayout.TextField("Name:", skillName);
        }
        
        void GenerateAndSave()
        {
            string basePath = Application.dataPath + "/Resources/Json/";
            string json = "";
            string path = "";
            
            switch (currentType)
            {
                case ContentType.Monster:
                    var monster = new { id = monsterId, name = monsterName, cp = monsterCP, talkReqDiv = monsterTalkReqDiv, skills = new List<string>(), drops = new List<string>() };
                    json = JsonConvert.SerializeObject(monster, Formatting.Indented);
                    path = basePath + "Monsters/" + monsterId + ".json";
                    break;
                    
                case ContentType.Story:
                    var story = new { id = storyId, type = storyType, appearance = 1, progressGain = 2, conditions = new List<object>(), paragraphs = new List<object> { new { textKey = storyText } }, choices = new List<object>(), rewards = new List<object>() };
                    json = JsonConvert.SerializeObject(story, Formatting.Indented);
                    path = basePath + "Story/" + storyId + ".json";
                    break;
                    
                case ContentType.Item:
                    var item = new { id = itemId, name = itemName, tag = "weapon", power = 10, price = itemPrice, stats = new List<object>(), desc = "" };
                    json = JsonConvert.SerializeObject(item, Formatting.Indented);
                    path = basePath + "Items/" + itemId + ".json";
                    break;
                    
                case ContentType.Skill:
                    var skill = new { id = skillId, name = skillName, tag = "positive", level = 1, triggers = new List<object>(), effects = new List<object>() };
                    json = JsonConvert.SerializeObject(skill, Formatting.Indented);
                    path = basePath + "Skills/" + skillId + ".json";
                    break;
            }
            
            jsonPreview = json;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Success", "Saved to " + path, "OK");
        }
    }
}