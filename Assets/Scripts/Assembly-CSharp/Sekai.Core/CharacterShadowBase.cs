using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core
{
	public abstract class CharacterShadowBase : global::UnityEngine.MonoBehaviour
	{
		protected global::UnityEngine.MeshFilter Filter { get; private set; }

		protected global::UnityEngine.MeshRenderer Renderer { get; private set; }

		protected global::UnityEngine.Transform TargetTransform { get; private set; }

		protected CharacterModel CharacterModel { get; private set; }

		protected virtual global::UnityEngine.Mesh Mesh { get; }

		protected virtual global::UnityEngine.Material Material { get; }

		protected virtual void OnSetup()
		{
		}

		protected virtual void OnUpdateShadow()
		{
		}

		public void Setup(global::UnityEngine.Transform targetTransform, CharacterModel characterModel)
		{
			TargetTransform = targetTransform;
			CharacterModel = characterModel;
			Filter = gameObject.AddComponent<global::UnityEngine.MeshFilter>();
			Renderer = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
			Filter.sharedMesh = Mesh;
			Renderer.sharedMaterial = Material;
			OnSetup();
		}

		public void ReSetup(global::UnityEngine.Transform targetTransform, CharacterModel characterModel)
		{
			TargetTransform = targetTransform;
			CharacterModel = characterModel;
			Filter = gameObject.GetComponent<global::UnityEngine.MeshFilter>();
			Renderer = gameObject.GetComponent<global::UnityEngine.MeshRenderer>();
			Filter.sharedMesh = Mesh;
			Renderer.sharedMaterial = Material;
			OnSetup();
		}

		public void SetDrawEnable(bool enable)
		{
			Renderer.enabled = enable;
		}

		private void OnEnable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginFrameRendering += OnBeforeRendering;
		}

		private void OnDisable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginFrameRendering -= OnBeforeRendering;
		}

		private void OnBeforeRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera[] cameras)
		{
			OnUpdateShadow();
		}
	}
}
