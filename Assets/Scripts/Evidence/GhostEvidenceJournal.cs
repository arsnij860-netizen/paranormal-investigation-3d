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

    readonly HashSet<Evidence> marked = new HashSet<Evidence>();
    public event Action Changed;
    public static readonly string[] EvidenceNames =
    {
        "ЭМП — уровень 5", "Минусовая температура", "Ультрафиолет",
        "Призрачные сферы", "Радиоприёмник", "Призрачное письмо", "Проекция DOTS"
    };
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