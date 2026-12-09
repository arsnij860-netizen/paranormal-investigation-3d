using System;
using System.Collections.Generic;
using UnityEngine;

public class GhostEvidenceJournal : MonoBehaviour
{
    public enum Evidence
    {
        EMFLevel5, FreezingTemperatures, Ultraviolet, GhostOrbs,
        SpiritBox, GhostWriting, DOTS
    }

    [Serializable]
    public class GhostProfile
    {
        public string Name;
        public Evidence[] Evidence;
        public GhostProfile(string name, params Evidence[] evidence) { Name=name; Evidence=evidence; }
    }

    // Each profile has its own three clues. A fresh case is selected on every game launch.
    static readonly GhostProfile[] Profiles =
    {
        new GhostProfile("Дух", Evidence.SpiritBox, Evidence.GhostWriting, Evidence.EMFLevel5),
        new GhostProfile("Фантом", Evidence.SpiritBox, Evidence.Ultraviolet, Evidence.DOTS),
        new GhostProfile("Полтергейст", Evidence.SpiritBox, Evidence.Ultraviolet, Evidence.GhostWriting),
        new GhostProfile("Банши", Evidence.Ultraviolet, Evidence.GhostOrbs, Evidence.DOTS),
        new GhostProfile("Джинн", Evidence.EMFLevel5, Evidence.FreezingTemperatures, Evidence.Ultraviolet),
        new GhostProfile("Мара", Evidence.SpiritBox, Evidence.GhostOrbs, Evidence.GhostWriting),
        new GhostProfile("Ревенант", Evidence.GhostOrbs, Evidence.GhostWriting, Evidence.FreezingTemperatures),
        new GhostProfile("Тень", Evidence.EMFLevel5, Evidence.GhostWriting, Evidence.FreezingTemperatures),
        new GhostProfile("Демон", Evidence.Ultraviolet, Evidence.GhostWriting, Evidence.FreezingTemperatures),
        new GhostProfile("Юрэй", Evidence.GhostOrbs, Evidence.FreezingTemperatures, Evidence.DOTS),
        new GhostProfile("Они", Evidence.EMFLevel5, Evidence.FreezingTemperatures, Evidence.DOTS),
        new GhostProfile("Ёкай", Evidence.SpiritBox, Evidence.GhostOrbs, Evidence.DOTS)
    };

    const string LastCaseKey = "Paranormal.LastGhostProfile";
    readonly HashSet<Evidence> marked = new HashSet<Evidence>();
    GhostProfile currentProfile;
    public event Action Changed;

    public static readonly string[] EvidenceNames =
    {
        "ЭМП — уровень 5", "Минусовая температура", "Ультрафиолет",
        "Призрачные сферы", "Радиоприёмник", "Призрачное письмо", "Проекция DOTS"
    };

    public string CurrentGhostName => currentProfile == null ? "Не определён" : currentProfile.Name;
    public int CurrentCaseEvidenceCount => currentProfile == null ? 0 : currentProfile.Evidence.Length;

    void Awake()
    {
        // Avoid giving the same ghost on two consecutive launches when possible.
        int previous = PlayerPrefs.GetInt(LastCaseKey, -1);
        int next = UnityEngine.Random.Range(0, Profiles.Length - 1);
        if (previous >= 0 && previous < Profiles.Length && next >= previous)
            next++;
        currentProfile = Profiles[next];
        PlayerPrefs.SetInt(LastCaseKey, next);
        PlayerPrefs.Save();
    }

    public bool IsEvidenceInCurrentCase(Evidence evidence)
    {
        return currentProfile != null && Array.IndexOf(currentProfile.Evidence, evidence) >= 0;
    }

    public bool IsMarked(Evidence e) => marked.Contains(e);

    public void SetMarked(Evidence e, bool value)
    {
        if (value) marked.Add(e); else marked.Remove(e);
        Changed?.Invoke();
    }

    public string GetMarkedSummary()
    {
        if (marked.Count==0) return "Пока нет отмеченных улик";
        List<string> names=new List<string>();
        foreach(Evidence e in marked) names.Add(EvidenceNames[(int)e]);
        return "Отмечено улик: "+marked.Count+"\n"+string.Join("\n",names);
    }

    public string GetPossibleGhosts()
    {
        List<string> matches=new List<string>();
        foreach(GhostProfile profile in Profiles)
        {
            bool fits=true;
            foreach(Evidence evidence in marked)
                if(Array.IndexOf(profile.Evidence,evidence)<0){fits=false;break;}
            if(fits) matches.Add("• "+profile.Name);
        }
        return marked.Count==0 ? "Отметьте найденные улики." :
            matches.Count==0 ? "Совпадений нет. Проверьте отмеченные улики." :
            "Возможные призраки:\n"+string.Join("\n",matches);
    }
}