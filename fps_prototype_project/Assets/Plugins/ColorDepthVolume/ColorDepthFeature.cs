using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

public class ColorDepthFeature : ScriptableRendererFeature
{
    [SerializeField] Shader shader;
    Material material;
    Pass pass;

    public override void Create()
    {
        if (shader != null) material = CoreUtils.CreateEngineMaterial(shader);
        pass = new Pass
        {
            renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing,
            requiresIntermediateTexture = true
        };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
    {
        var volume = VolumeManager.instance.stack.GetComponent<ColorDepthVolume>();
        if (material == null || !data.cameraData.postProcessEnabled || !volume.IsActive())
            return;

        material.SetVector("_Levels", new Vector4(
            (1 << volume.redBits.value) - 1,
            (1 << volume.greenBits.value) - 1,
            (1 << volume.blueBits.value) - 1));
        material.SetFloat("_Dither", volume.dither.value);

        pass.material = material;
        renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing) => CoreUtils.Destroy(material);

    class Pass : ScriptableRenderPass
    {
        public Material material;

        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
        {
            var resources = frameData.Get<UniversalResourceData>();
            var source = resources.activeColorTexture;

            var desc = graph.GetTextureDesc(source);
            desc.name = "_ColorDepthTarget";
            desc.clearBuffer = false;
            var destination = graph.CreateTexture(desc);

            graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(
                source, destination, material, 0), "Color Depth");
            resources.cameraColor = destination;
        }
    }
}
