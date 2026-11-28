using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Cubotris.Tests
{
    public sealed class SceneIntegrityTests
    {
        [TestCase("MainMenu")]
        [TestCase("Game")]
        [TestCase("SampleScene")]
        public void ProjectScenesHaveNoMissingComponentsOrSerializedReferences(string name)
        {
            var setup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity");
                foreach (var component in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true)))
                {
                    Assert.That(component, Is.Not.Null, name + " has a missing script");
                    using var serialized = new SerializedObject(component);
                    var property = serialized.GetIterator();
                    while (property.Next(true))
                        if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null)
                            Assert.That(property.objectReferenceEntityIdValue, Is.EqualTo(EntityId.None), name + "/" + component.name + ": " + property.propertyPath);
                }
            }
            finally
            {
                if (setup.Any(s => s.isLoaded && s.isActive)) EditorSceneManager.RestoreSceneManagerSetup(setup);
                else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }
    }
}
