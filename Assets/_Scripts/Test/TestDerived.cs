using UnityEngine;

public class TestDerived : Test
{
    public override void Testino()
    {
        base.Testino();
        Debug.Log("Testino derivato 1");
    }
}
