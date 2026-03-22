using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class MobaUIHeroAbility : MonoBehaviour
{
    public HeroIcon _icon;
    public Transform[] _type;
    public Text _level;
    public Transform[] _attack;
    public Text _attackValue;
    public Transform[] _defence;
    public Text _defenceValue;

    public Toggle _playerToggle,_heroToggle;
    public GameObject _playerAbility, _heroAbility;
    public MobaCorePlayer _player;

    void Awake()
    {
        _playerToggle.onValueChanged.AddListener(ShowPlayer);
        _heroToggle.onValueChanged.AddListener(ShowHero);
    }

    float GetMaxAttack()
    {
        float maxATK = float.MinValue;
        foreach(var t in MobaGame.Instance.GetTeams())
        {
            foreach(var member in t._players)
            {
               float atk = member.GetATK();
                if (atk > maxATK)
                    maxATK = atk;
            }
        }
        return maxATK;
    }

    float GetMaxHp()
    {
        float maxHP = float.MinValue;
        foreach (var t in MobaGame.Instance.GetTeams())
        {
            foreach (var member in t._players)
            {
                float HP = member.GetBaseHP() + member.GetMoneyHp() + member.GetMonsterHp();
                if (HP > maxHP)
                    maxHP = HP;
            }
        }
        return maxHP;
    }

    void Update()
    {
        if (_player != null)
        {
            _level.text = "LV" + _player.GetLevel().ToString();
            ShowSliderATK(_player.GetBaseATK(), _player.GetMoneyATK(), _player.GetMonsterBuffer());
            ShowSliderHP(_player.GetBaseHP(), _player.GetMoneyHp(), _player.GetMonsterHp());
        }
    }

    public void ShowHeroAbility(MobaCorePlayer player)
    {
        _player = player;

        ShowSliderATK(player.GetBaseATK(), player.GetMoneyATK(), player.GetMonsterBuffer());
        ShowSliderHP(player.GetBaseHP(), player.GetMoneyHp(), player.GetMonsterHp());

        if (_player.ChessMode)
        {

        }
        else
        {
            int heroID = player._mobaPlayerChampion._champion.id;
            if (heroID == 0)
                return;
            LuaManager.CfgChampions Data = LuaManager.Instance._cfgGetHeroData(heroID);
            _icon.Show(heroID);

            foreach (var item in _type)
            {
                item.gameObject.SetActive(false);
            }
            for (int i = 0; i < Data.role.Length; i++)
            {
                if (i >= _type.Length)
                    break;

                _type[i].gameObject.SetActive(true);
                _type[i].GetChild(0).GetComponent<Text>().ShowText(LuaManager.Instance._contentTextData[Data.role[i]].name);
                string s = string.Format(Language.Instance.GetText(LuaManager.Instance._contentTextData[Data.role[i]].detail), Data.roleAbility[i]);
                _type[i].GetComponent<UIHintCustom>()._content = s;
            }
        }

        _level.text = "LV"+player.GetLevel().ToString();
        
    }

    void ShowSliderATK(float Base,float Economic,float Dragon)
    {
        float maxATK = GetMaxAttack();

        _attackValue.text = ((int)(Base + Economic + Dragon)).ToString();

        _attack[0].GetComponent<RectTransform>().anchoredPosition = new Vector2(15,0);
        _attack[0].GetComponent<RectTransform>().sizeDelta = new Vector2(Base/ maxATK * 350, 28);
        _attack[1].GetComponent<RectTransform>().sizeDelta = new Vector2(Economic/ maxATK * 350, 28);
        _attack[2].GetComponent<RectTransform>().sizeDelta = new Vector2(Dragon/ maxATK * 350, 28);
        _attack[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(_attack[0].GetComponent<RectTransform>().anchoredPosition.x+ Base / maxATK * 350, 0f);
        _attack[2].GetComponent<RectTransform>().anchoredPosition = new Vector2(_attack[1].GetComponent<RectTransform>().anchoredPosition.x + Economic / maxATK * 350, 0f);

    }

    void ShowSliderHP(float Base, float Economic, float Dragon)
    {
        float maxATK = GetMaxHp();

        _defenceValue.text = ((int)(Base + Economic + Dragon)).ToString();

        _defence[0].GetComponent<RectTransform>().sizeDelta = new Vector2(Base / maxATK * 350, 28);
        _defence[1].GetComponent<RectTransform>().sizeDelta = new Vector2(Economic / maxATK * 350, 28);
        _defence[2].GetComponent<RectTransform>().sizeDelta = new Vector2(Dragon / maxATK * 350, 28);
        _defence[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(_defence[0].GetComponent<RectTransform>().anchoredPosition.x + Base / maxATK * 350, 0f);
        _defence[2].GetComponent<RectTransform>().anchoredPosition = new Vector2(_defence[1].GetComponent<RectTransform>().anchoredPosition.x + Economic / maxATK * 350, 0f);
    }

    void ShowPlayer(bool value)
    {
        _playerAbility.SetActive(true);
        _heroAbility.SetActive(false);
    }

    void ShowHero(bool value)
    {
        _playerAbility.SetActive(false);
        _heroAbility.SetActive(true);
    }
}
