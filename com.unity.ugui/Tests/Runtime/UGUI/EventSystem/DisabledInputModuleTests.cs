using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

internal class DisabledInputModuleTests
{
    private GameObject m_EventSystemObject;
    private EventSystem m_EventSystem;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        m_EventSystemObject = new GameObject("EventSystem");
        m_EventSystem = m_EventSystemObject.AddComponent<EventSystem>();
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Object.Destroy(m_EventSystemObject);
        yield return null;
    }

    [UnityTest]
    public IEnumerator DisablingCurrentInputModuleStopsProcessing()
    {
        var module = m_EventSystemObject.AddComponent<CountingInputModule>();

        yield return null;
        yield return null;

        Assert.AreSame(module, m_EventSystem.currentInputModule);
        Assert.Greater(module.processCount, 0, "The active module should process before it is disabled.");
        Assert.AreEqual(1, module.activateCount, "The module should be activated once when selected.");

        module.enabled = false;
        var countAfterDisable = module.processCount;

        yield return null;
        yield return null;
        yield return null;

        Assert.IsNull(m_EventSystem.currentInputModule,
            "The disabled module should be cleared from the EventSystem's current module.");
        Assert.AreEqual(countAfterDisable, module.processCount,
            "EventSystem must stop processing a module after it has been disabled.");
        Assert.AreEqual(1, module.deactivateCount, "The disabled module should be deactivated once.");
    }

    [UnityTest]
    public IEnumerator DisablingCurrentInputModuleSelectsEnabledReplacement()
    {
        var currentModule = m_EventSystemObject.AddComponent<CountingInputModule>();
        var replacementModule = m_EventSystemObject.AddComponent<CountingInputModule>();

        yield return null;
        yield return null;

        Assert.AreSame(currentModule, m_EventSystem.currentInputModule);
        Assert.Greater(currentModule.processCount, 0, "The first module should process before it is disabled.");
        Assert.AreEqual(1, currentModule.activateCount, "The first module should be activated once when selected.");

        currentModule.enabled = false;

        yield return null;
        yield return null;

        Assert.AreSame(replacementModule, m_EventSystem.currentInputModule,
            "The enabled replacement should be selected through the EventSystem's normal module selection path.");
        Assert.Greater(replacementModule.processCount, 0, "The replacement module should process after taking over.");
        Assert.AreEqual(1, currentModule.deactivateCount, "The first module should be deactivated once.");
        Assert.AreEqual(1, replacementModule.activateCount, "The replacement should be activated once when selected.");
    }

    private class CountingInputModule : BaseInputModule
    {
        public int processCount { get; private set; }
        public int activateCount { get; private set; }
        public int deactivateCount { get; private set; }

        public override void ActivateModule()
        {
            activateCount++;
        }

        public override void DeactivateModule()
        {
            deactivateCount++;
        }

        public override void Process()
        {
            processCount++;
        }
    }
}
