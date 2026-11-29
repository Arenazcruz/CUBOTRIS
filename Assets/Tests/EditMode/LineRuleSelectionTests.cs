using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
namespace Cubotris.Tests
{
    public class LineRuleSelectionTests
    {
        private bool had;private int previous;
        [SetUp] public void Before(){had=PlayerPrefs.HasKey(GameSelection.LineRuleKey);previous=PlayerPrefs.GetInt(GameSelection.LineRuleKey);}
        [TearDown] public void After(){if(had)PlayerPrefs.SetInt(GameSelection.LineRuleKey,previous);else PlayerPrefs.DeleteKey(GameSelection.LineRuleKey);PlayerPrefs.Save();}

        [Test] public void RingIsTheDefaultAndTheChoiceIsRemembered()
        {
            PlayerPrefs.DeleteKey(GameSelection.LineRuleKey);
            Assert.That(GameSelection.LineRule,Is.EqualTo(LineRuleKind.Vuelta));
            GameSelection.LineRule=LineRuleKind.Clasico;
            Assert.That(PlayerPrefs.GetInt("Cubotris.LineRule.v1"),Is.EqualTo((int)LineRuleKind.Clasico));
            Assert.That(GameSelection.LineRule,Is.EqualTo(LineRuleKind.Clasico));
        }

        [Test] public void InvalidStoredValueFallsBackToRing()
        {PlayerPrefs.SetInt(GameSelection.LineRuleKey,42);Assert.That(GameSelection.LineRule,Is.EqualTo(LineRuleKind.Vuelta));}

        [Test] public void Labels()
        {Assert.That(GameSelection.LineRuleLabel(LineRuleKind.Vuelta),Is.EqualTo("VUELTA"));Assert.That(GameSelection.LineRuleLabel(LineRuleKind.Clasico),Is.EqualTo("CLÁSICO"));}
    }
}
