using UnityEngine;
using UnityEngine.UI;

public class NotebookUI : MonoBehaviour
{
    static Font font;
    public static void Create(Transform canvas, GhostEvidenceJournal journal)
    {
        font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        var open=MakeButton(canvas,"БЛОКНОТ",new Vector2(-165,390),new Vector2(220,90),true);
        GameObject panel=MakePanel(canvas);
        open.onClick.AddListener(()=>panel.SetActive(!panel.activeSelf));
        var title=MakeText(panel.transform,"БЛОКНОТ ИССЛЕДОВАТЕЛЯ",30,new Vector2(0,-38),new Vector2(650,55),TextAnchor.MiddleCenter);
        title.fontStyle=FontStyle.Bold;
        MakeText(panel.transform,"Отмечайте только подтверждённые улики",19,new Vector2(0,-83),new Vector2(650,40),TextAnchor.MiddleCenter);
        var evidenceRoot=new GameObject("Evidence list",typeof(RectTransform)); evidenceRoot.transform.SetParent(panel.transform,false);
        var rootRect=evidenceRoot.GetComponent<RectTransform>();rootRect.anchorMin=new Vector2(0,1);rootRect.anchorMax=new Vector2(0,1);rootRect.pivot=new Vector2(0,1);rootRect.anchoredPosition=new Vector2(45,-135);rootRect.sizeDelta=new Vector2(610,330);
        for(int n=0;n<GhostEvidenceJournal.EvidenceNames.Length;n++)
        {
            int index=n;
            var toggle=MakeToggle(evidenceRoot.transform,GhostEvidenceJournal.EvidenceNames[n],new Vector2(0,-n*44),journal.IsMarked((GhostEvidenceJournal.Evidence)n));
            toggle.onValueChanged.AddListener(value=>journal.SetMarked((GhostEvidenceJournal.Evidence)index,value));
        }
        var result=MakeText(panel.transform,"Отметьте найденные улики.",19,new Vector2(0,-535),new Vector2(650,210),TextAnchor.UpperLeft);
        result.alignment=TextAnchor.UpperLeft;
        journal.Changed+=()=>result.text=journal.GetPossibleGhosts();
        result.text=journal.GetPossibleGhosts();
        MakeButton(panel.transform,"ЗАКРЫТЬ",new Vector2(0,-690),new Vector2(220,70),false).onClick.AddListener(()=>panel.SetActive(false));
        panel.SetActive(false);
    }
    static GameObject MakePanel(Transform parent)
    {
        var go=new GameObject("Investigation Notebook",typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=new Vector2(.5f,.5f);r.anchorMax=new Vector2(.5f,.5f);r.sizeDelta=new Vector2(760,820);r.anchoredPosition=Vector2.zero;
        go.GetComponent<Image>().color=new Color(.08f,.095f,.10f,.97f);return go;
    }
    static Toggle MakeToggle(Transform parent,string label,Vector2 pos,bool value)
    {
        var go=new GameObject("Evidence "+label,typeof(RectTransform),typeof(Toggle));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=new Vector2(0,1);r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=pos;r.sizeDelta=new Vector2(600,40);
        var bg=new GameObject("Box",typeof(RectTransform),typeof(Image));bg.transform.SetParent(go.transform,false);
        var br=bg.GetComponent<RectTransform>();br.anchorMin=new Vector2(0,0.5f);br.anchorMax=new Vector2(0,0.5f);br.sizeDelta=new Vector2(30,30);br.anchoredPosition=new Vector2(16,0);
        bg.GetComponent<Image>().color=Color.white;
        var check=new GameObject("Check",typeof(RectTransform),typeof(Image));check.transform.SetParent(bg.transform,false);
        var cr=check.GetComponent<RectTransform>();cr.anchorMin=Vector2.zero;cr.anchorMax=Vector2.one;cr.offsetMin=new Vector2(5,5);cr.offsetMax=new Vector2(-5,-5);check.GetComponent<Image>().color=new Color(.2f,.85f,.7f);
        var text=MakeText(go.transform,label,22,new Vector2(60,-20),new Vector2(520,40),TextAnchor.MiddleLeft);
        var t=go.GetComponent<Toggle>();t.targetGraphic=bg.GetComponent<Image>();t.graphic=check.GetComponent<Image>();t.isOn=value;return t;
    }
    static Button MakeButton(Transform parent,string label,Vector2 pos,Vector2 size,bool right)
    {
        var go=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=right?new Vector2(1,1):new Vector2(.5f,0);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;
        go.GetComponent<Image>().color=new Color(.12f,.25f,.28f,.94f);
        var txt=MakeText(go.transform,label,22,Vector2.zero,size,TextAnchor.MiddleCenter);txt.fontStyle=FontStyle.Bold;
        return go.GetComponent<Button>();
    }
    static Text MakeText(Transform parent,string value,int size,Vector2 pos,Vector2 dimensions,TextAnchor anchor)
    {
        var go=new GameObject("Text",typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=new Vector2(.5f,1);r.anchorMax=new Vector2(.5f,1);r.pivot=new Vector2(.5f,1);r.anchoredPosition=pos;r.sizeDelta=dimensions;
        var t=go.GetComponent<Text>();t.font=font;t.text=value;t.fontSize=size;t.color=Color.white;t.alignment=anchor;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;return t;
    }
}