using UnityEngine;

public class B_PIIE_ButtonExpression : B_PlayerInteractiveItemExpression
{
    [SerializeField] private B_UI_IN_Button b_UI_IN_Button;
    public B_UI_IN_Button B_UI_IN_Button => b_UI_IN_Button;

    protected virtual void start()
    {
        base.Start();

        if (itemDisplayInstance != null)
        {
            b_UI_IN_Button = itemDisplayInstance.GetComponent<B_UI_IN_Button>();
        }
    }
}
