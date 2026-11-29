using UnityEngine;

public class CHeroSkillLoadout : MonoBehaviour
{
    private void Update()
    {
        OpenKey();
    }

    private void OpenKey()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            bool tryOpen = CHeroFieldLoadout.Instance.TryOpen();
            
            if (tryOpen)
            {

            }
            else
            {
                CPrint.Warn($"창이 안열림 : {CHeroFieldLoadout.Instance.Notice}");
                CPrint.Warn("IsEditing" + CHeroFieldLoadout.Instance.IsEditing);
               
            }
        }
    }

}
