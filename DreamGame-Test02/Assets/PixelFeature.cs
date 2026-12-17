using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.RendererUtils;
using UnityEngine.Experimental.Rendering;

public class PixelFeature:ScriptableRendererFeature {
    Pass pass;
    Material paint;
    public static int executions;
    public override void Create(){
        pass=new Pass {renderPassEvent=RenderPassEvent.BeforeRenderingPostProcessing};
    }
    public override void AddRenderPasses(ScriptableRenderer renderer,ref RenderingData frame){
        if(frame.cameraData.camera!=Lens.MainView)return;
        if(!paint)paint=CoreUtils.CreateEngineMaterial(Resources.Load<Shader>("Pigment"));
        pass.mat=paint;
        pass.ConfigureInput(ScriptableRenderPassInput.Depth|ScriptableRenderPassInput.Color);
        renderer.EnqueuePass(pass);
    }
    protected override void Dispose(bool disposing){CoreUtils.Destroy(paint);}
    class Pass:ScriptableRenderPass{
        public Material mat;
        class Data{public RendererListHandle list;public TextureHandle source,fields,mask,behind;public Material mat;}
        public override void RecordRenderGraph(RenderGraph g, ContextContainer ctx){
            var u=ctx.Get<UniversalResourceData>();
            var cam=ctx.Get<UniversalCameraData>();
            var render=ctx.Get<UniversalRenderingData>();
            var color=u.activeColorTexture;
            var desc=g.GetTextureDesc(color);desc.clearBuffer=true;desc.clearColor=Color.clear;
            desc.filterMode=FilterMode.Point;desc.name="Painted";var result=g.CreateTexture(desc);
            desc.colorFormat=GraphicsFormat.R32G32B32A32_SFloat;
            desc.name="World normal and device Z";var fields=g.CreateTexture(desc);
            desc.colorFormat=GraphicsFormat.R8G8B8A8_UNorm;
            desc.name="Outline eligibility"; var mask=g.CreateTexture(desc);
            using(var b=g.AddRasterRenderPass<Data>("Shoals / aligned surfaces",out var data)){
                var list=new RendererListDesc(new ShaderTagId("CrossingFields"),render.cullResults,cam.camera){
                    sortingCriteria=SortingCriteria.CommonOpaque, renderQueueRange=RenderQueueRange.all,layerMask=cam.camera.cullingMask & ~(1<<20)
                };
                data.list=g.CreateRendererList(list);
                b.UseRendererList(data.list);
                b.SetRenderAttachment(fields,0); b.SetRenderAttachment(mask,1);
                b.SetRenderAttachmentDepth(u.activeDepthTexture,AccessFlags.Read);
                b.SetRenderFunc((Data d,RasterGraphContext c)=>c.cmd.DrawRendererList(d.list));
            }
            desc.colorFormat=GraphicsFormat.R8_UNorm;desc.name="Hidden courier fragments";
            var behind=g.CreateTexture(desc);
            using(var b=g.AddRasterRenderPass<Data>("Shoals / Io behind solid depth",out var data)){
                var list=new RendererListDesc(new ShaderTagId("BehindIo"),render.cullResults,cam.camera){
                    sortingCriteria=SortingCriteria.CommonOpaque,renderQueueRange=RenderQueueRange.opaque,layerMask=1<<9
                };
                data.list=g.CreateRendererList(list);b.UseRendererList(data.list);
                b.SetRenderAttachment(behind,0);b.SetRenderAttachmentDepth(u.activeDepthTexture,AccessFlags.Read);
                b.SetRenderFunc((Data d,RasterGraphContext c)=>c.cmd.DrawRendererList(d.list));
            }
            using(var b=g.AddRasterRenderPass<Data>("Grid / contact AO and material ramps or legacy Lab, ink, shafts",out var data)){
                data.mat=mat; data.source=color;data.fields=fields;data.mask=mask;data.behind=behind;b.UseTexture(behind);
                b.UseTexture(color);b.UseTexture(fields);b.UseTexture(mask);
                if(u.mainShadowsTexture.IsValid())b.UseTexture(u.mainShadowsTexture);
                b.AllowGlobalStateModification(true); b.SetRenderAttachment(result,0);
                b.SetRenderFunc((Data d,RasterGraphContext c)=>{
                    c.cmd.SetGlobalTexture(Shader.PropertyToID("_Fields"),d.fields);
                    c.cmd.SetGlobalTexture(Shader.PropertyToID("_Eligible"),d.mask);
                    c.cmd.SetGlobalTexture(Shader.PropertyToID("_Behind"),d.behind);
                    Blitter.BlitTexture(c.cmd,d.source,new Vector4(1,1,0,0),d.mat,0);
                    executions++;
                });
            }
            u.cameraColor=result;
        }
    }
}