using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using LuaInterface;
using XL.Game.Language;

public class UIHeroMember : MonoBehaviour
{
    //public HeroSelect _heroSelect;
    public HeroIcon Icon;
    public Transform Type;
    public Transform Survive;
    public Transform Output;
    public Transform Difficulty;
    public Transform StrongPeriod;
    public Text EquipmentReq;
    public Transform Collocation;
    public Transform Restraint;
    public Transform BeRestraint;


    private void Awake()
    {
        //for (int i = 1; i < Collocation.childCount-1; i++)
        //{
        //    GameObject myItem = Collocation.GetChild(i).gameObject;
        //    myItem.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnclickHero(myItem.gameObject); });
        //}

        //for (int i = 1; i < Restraint.childCount-1; i++)
        //{
        //    GameObject myItem = Restraint.GetChild(i).gameObject;
        //    myItem.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnclickHero(myItem.gameObject); });
        //}
    }

    public void ShowHero(int HeroID)
    {
        LuaManager.CfgChampions Data = LuaManager.Instance._cfgGetHeroData(HeroID);
        if (Data == null)
            return;
        if(null != Icon)
            Icon.Show(HeroID);
        Survive.localScale = new Vector3((float)Data.defenseAbility / 10, 1, 1);
        Output.localScale = new Vector3((float)Data.offenseAbility / 10, 1, 1);
        if(null != Difficulty)
            Difficulty.localScale = new Vector3((float)Data.playDiffculty / 10, 1, 1);
        if (null != Type)
        {
            for (int i = 0; i < Type.childCount; i++)
            {
                Type.GetChild(i).gameObject.SetActive(false);
            }

            for (int i = 0; i < Data.role.Length; i++)
            {
                if (i >= 4)
                    break;

                Type.GetChild(i).gameObject.SetActive(true);
                Type.GetChild(i).GetChild(0).GetComponent<Text>().ShowText(LuaManager.Instance._contentTextData[Data.role[i]].name);
                string s = string.Format(Language.Instance.GetText(LuaManager.Instance._contentTextData[Data.role[i]].detail), Data.roleAbility[i]);
                Type.GetChild(i).GetComponent<UIHintCustom>()._content = s;
            }
        }
        if (null != StrongPeriod)
        {
            for (int i = 0; i < StrongPeriod.childCount; i++)
            {
                StrongPeriod.transform.GetChild(i).gameObject.SetActive(false);
            }
            for (int i = 0; i < Data.strongTerm.Length; i++)
            {
                StrongPeriod.GetChild(i).gameObject.SetActive(true);
                StrongPeriod.GetChild(i).GetComponent<Text>().ShowText(LuaManager.Instance._contentTextData[Data.strongTerm[i]].name);
                StrongPeriod.GetChild(i).GetComponent<UIHintCustom>()._content = LuaManager.Instance._contentTextData[Data.strongTerm[i]].detail;
            }
        }
        if (null != EquipmentReq)
        {
            EquipmentReq.ShowText(LuaManager.Instance._contentTextData[Data.goldNeed].name);
            EquipmentReq.GetComponent<UIHintCustom>()._content = LuaManager.Instance._contentTextData[Data.goldNeed].detail;
        }
        if (null != Collocation)
        {
            for (int i = 1; i < Collocation.childCount; i++)
            {
                Collocation.GetChild(i).gameObject.SetActive(false);
            }
            if (Data.partnerChampions != null)
            {
                for (int i = 0; i < Data.partnerChampions.Length; i++)
                {
                    Collocation.GetChild(i + 1).gameObject.SetActive(true);
                    Collocation.GetChild(i + 1).GetComponent<HeroIcon>().Show(Data.partnerChampions[i]);
                    Collocation.GetChild(i + 1).name = Data.partnerChampions[i].ToString();
                }
            }
        }
        if (null != Restraint)
        {
            for (int i = 1; i < Restraint.childCount; i++)
            {
                Restraint.GetChild(i).gameObject.SetActive(false);
            }
            if (Data.restraintChampions != null)
            {
                for (int i = 0; i < Data.restraintChampions.Length; i++)
                {
                    Restraint.GetChild(i + 1).gameObject.SetActive(true);
                    Restraint.GetChild(i + 1).GetComponent<HeroIcon>().Show(Data.restraintChampions[i]);
                    Restraint.GetChild(i + 1).name = Data.restraintChampions[i].ToString();
                }
            }
        }
        if (null != BeRestraint)
        {
            for (int i = 1; i < BeRestraint.childCount; i++)
            {
                BeRestraint.GetChild(i).gameObject.SetActive(false);
            }
            if (Data.beDebuffChampions != null)
            {
                for (int i = 0; i < Data.beDebuffChampions.Count; i++)
                {
                    if (i < 3)
                    {
                        BeRestraint.GetChild(i + 1).gameObject.SetActive(true);
                        BeRestraint.GetChild(i + 1).GetComponent<HeroIcon>().Show(Data.beDebuffChampions[i]);
                        BeRestraint.GetChild(i + 1).name = Data.beDebuffChampions[i].ToString();
                    }
                }
            }
        }
    }

    void OnclickHero(GameObject go)
    {
        //_heroSelect.OnclickHero(go);
    }
}