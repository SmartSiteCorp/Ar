using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

public class ExamplePlayModeTests
{
    [UnityTest]
    public IEnumerator PlayMode_Should_Run()
    {
        yield return null;

        Assert.IsTrue(true);
    }
}