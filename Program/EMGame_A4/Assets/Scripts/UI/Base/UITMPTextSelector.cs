using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using TMPro;

#pragma warning disable 0618 // Disabled warning due to SetVertices being deprecated until new release with SetMesh() is available.

public class UITMPTextSelector : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,IPointerDownHandler,IPointerUpHandler
{
    private TextMeshProUGUI m_TextMeshPro;
    private Canvas m_Canvas;
    private Camera m_Camera;

    // Flags
    private bool isHoveringObject;
    private TMP_MeshInfo[] m_cachedMeshInfoVertexData;

    void Awake()
    {
        m_TextMeshPro = gameObject.GetComponent<TextMeshProUGUI>();
        m_Canvas = gameObject.GetComponentInParent<Canvas>();
    }

    void OnEnable()
    {
        // Subscribe to event fired when text object has been regenerated.
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(ON_TEXT_CHANGED);

        if(m_Canvas==null)
            m_Canvas = gameObject.GetComponentInParent<Canvas>();

        // Get a reference to the camera if Canvas Render Mode is not ScreenSpace Overlay.
        if(m_Canvas!=null)
        {
            if (m_Canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                m_Camera = null;
            else
                m_Camera = m_Canvas.worldCamera;
        }
    }

    void OnDisable()
    {
        // UnSubscribe to event fired when text object has been regenerated.
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(ON_TEXT_CHANGED);
    }

    void ON_TEXT_CHANGED(Object obj)
    {
        if (obj == m_TextMeshPro)
        {
            // Update cached vertex data.
            m_cachedMeshInfoVertexData = m_TextMeshPro.textInfo.CopyMeshInfoVertexData();
        }
    }

    void LateUpdate()
    {
        if(isHoveringObject)
        {
            #region Example of Link Handling
            // Check if mouse intersects with any links.
            int linkIndex = TMP_TextUtilities.FindIntersectingLink(m_TextMeshPro, Input.mousePosition, m_Camera);
            // Handle new Link selection.
            if (linkIndex != -1 && UIManager.Exists)
            {
                UIManager.Instance.CursorManager.State = CursorManager.CursorState.Clickable;
            }

            #endregion
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHoveringObject = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHoveringObject = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {

    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (m_Canvas == null)
        {
            m_Canvas = gameObject.GetComponentInParent<Canvas>();
            if (m_Canvas != null)
            {
                if (m_Canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                    m_Camera = null;
                else
                    m_Camera = m_Canvas.worldCamera;
            }
        }

        #region Link Selection Handling
        // Check if mouse intersects with any links.
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(m_TextMeshPro, Input.mousePosition, m_Camera);

        // Handle new Link selection.
        if (linkIndex != -1)
        {
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
            TMP_LinkInfo linkInfo = m_TextMeshPro.textInfo.linkInfo[linkIndex];

            // The following provides an example of how to access the link properties.
#if UNITY_EDITOR
            Debug.Log("Link ID: \"" + linkInfo.GetLinkID() + "\"   Link Text: \"" + linkInfo.GetLinkText() + "\""); // Example of how to retrieve the Link ID and Link Text.
#endif

            Vector3 worldPointInRectangle = Vector3.zero;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(m_TextMeshPro.rectTransform, Input.mousePosition, m_Camera, out worldPointInRectangle);


            string[] str = linkInfo.GetLinkID().Split(':');
            switch (str[0])
            {
                case "ai_club":

                    int id = int.Parse(str[1]);
                    EMClub club = GameManager.Instance._game.GetClub(id);
                    UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Team, UIManager.CanvasType.normal, club._data.teams[0]);
                    break;

                case "ai_team":

                    int teamid = int.Parse(str[1]);
                    if (GameManager.Instance._game.GetTeam(teamid).IsPlayerTeam())
                    {
                        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Team, UIManager.CanvasType.normal);
                    }
                    else
                    {
                        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamAI, UIManager.CanvasType.normal, teamid);
                    }

                    break;

                case "ai_teammember":

                    int memberId = int.Parse(str[1]);
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, memberId);
                    break;

                case "league":

                    int leagueId = int.Parse(str[1]);
                    UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CompetitionDetail, UIManager.CanvasType.normal, leagueId);
                    break;
            }
        }
        #endregion
    }

}
 
