// Fox Engine (Metal Gear Solid V) props, drawn with the engine's standard lighting but the game's own reflected colours.
// The game's textures are used as they are stored, so no texture has to be rebuilt on load:
//   Color     "_bsm": base colour (sRGB); alpha is the opacity of cut-out and see-through surfaces
//   Normal    "_nrm": tangent-space normal with x in alpha and y in green ("DXT5nm"); the blue channel is unused and z is
//             rebuilt. Green grows towards the top of the image (OpenGL convention), against increasing V, while the
//             mesh's second tangent runs along it (the mount builds tangents that way), hence NormalGreen = -1.
//   Specular  "_srm": red specular amount, green roughness (bright is rough), blue how clearly metal mirrors what is
//             around it (it isn't metalness: plenty of non-metals are bright there)
// What a surface reflects comes from the game's material table (MaterialTable.cs): Shine0 to Shine3 are the material's
// entries, rgb the colour reflected head on and a how metallic it is. With ManyShines, ShineMap's red says which goes where,
// a quarter of its range each ("MatParamMap_Tex_LIN").
// Layered materials (F_LAYERED, the game's "LayerMul" / "LayerBl" techniques) paint a second colour over the base:
//   Layer     "Layer_Tex_SRGB", read at uv * LayerUv.xy + LayerUv.zw (the material's repeat and shift)
//   LayerMask "LayerMask_Tex_LIN": red is where the layer goes, or blue (MaskInBlue) in the techniques with two detail
//   normals (the other channels steer those normals, unused here); the layer's own alpha counts too
//   colour = lerp( base, lerp( base * layer, layer, LayerBlend ), mask ): LayerBlend 0 multiplies (camouflage, horse
//   tack, D-Dog's coat over a near-white base), 1 replaces (dirt and wear on environment pieces)
// Eyes (Eye, the game's "fox_3ddf_eye"): Color is the eyeball with a flat dark disc where the iris goes; Iris
// ("Base_Tex2_SRGB", the face's eye colour) is drawn over the disc where LensHeight ("LensHeight_Tex_LIN", the cornea's
// bulge) is up, and slides behind the lens as the view moves. Reflection ("ViewReflection_Tex_LIN") is a glint painted for
// the way the eye faces the camera. The game shows it in the dark too; here only light that reaches the eye brings it out.
import sbox.surface.v1;
import fox_wet;

// Layers the game puts on the mesh's second uv set (its "_NrmUV_", "_NrmLyMskUV_" and "_MaskUV_" techniques: rocks,
// cliffs, D-Dog's coat) read i.Uv2, which the engine streams when F_SECONDARY_UV is on.
[StreamWhen( Stream.SecondaryUv, SecondaryUv )]
public struct Fox : ISurface
{
	[Feature, AlphaTest] bool AlphaTest;
	[Feature, Blend( BlendMode.Alpha )] bool Translucent;
	[Feature, Blend( BlendMode.Additive )] bool Additive;
	[Feature, TwoSided] bool RenderBackfaces;
	[Feature] bool Layered;
	[Feature] bool SecondaryUv;
	[Feature] bool Sway;
	bool Unlit;
	bool Emissive;
	float4 SelfColor = float4( 1, 1, 1, 1 );

	[Srgb, TextureAttribute( "RepresentativeTexture" )] Texture2D Color;
	Texture2D Normal;
	Texture2D Specular;
	[Srgb] Texture2D Layer;
	Texture2D LayerMask;

	float NormalGreen = -1;
	float AlphaTestReference = 0.5;
	float4 LayerUv = float4( 1, 1, 0, 0 );
	float LayerBlend = 0;
	bool LayerOnUv2;
	bool MaskOnUv2;
	bool MaskInBlue;

	bool Eye;
	bool HasIris;
	[Srgb] Texture2D Iris;
	Texture2D LensHeight;
	float LensScale = 0.6;
	Texture2D Reflection;

	// Never blended between texels, which would make entries the material doesn't have
	[Sampler( Filter.Point, Address.Wrap )] SamplerState FoxPointWrap;
	bool ManyShines;
	Texture2D ShineMap;
	float4 Shine0 = float4( 0.04, 0.04, 0.04, 0 );
	float4 Shine1 = float4( 0.04, 0.04, 0.04, 0 );
	float4 Shine2 = float4( 0.04, 0.04, 0.04, 0 );
	float4 Shine3 = float4( 0.04, 0.04, 0.04, 0 );

	// Plants in the wind (Sway): inches their top moves, how often a second, its height, and how far off they are still
	// drawn (0 always)
	float4 SwayShape;

	// A level in the rain (see fox_wet.slang)
	bool Wet;
	Texture2D Roofs;
	float4 RoofArea;

	// The material table's entry at the pixel. Eyes and unlit surfaces are plain.
	float4 Shine( SurfaceInput i )
	{
		if ( Eye || Unlit ) return float4( 0.04, 0.04, 0.04, 0 );
		if ( !ManyShines ) return Shine0;
		float quarter = i.Sample( ShineMap, i.Uv, FoxPointWrap ).r;
		return quarter >= 0.75 ? Shine3 : quarter >= 0.5 ? Shine2 : quarter >= 0.25 ? Shine1 : Shine0;
	}

	public void Vertex( inout WorldVertexInput v, inout NoVaryings values )
	{
		if ( !Sway ) return;
		float3 root = v.ObjectOrigin;
		float part = saturate( ( v.Position.z - root.z ) / max( SwayShape.z, 1 ) );
		// Gusts pass over the land from one side; each plant trembles in them by itself
		float2 way = float2( 0.8, 0.6 );
		float along = dot( root.xy, way ), own = frac( dot( root.xy, float2( 0.137, 0.071 ) ) ) * 6.283;
		float gust = 0.6 + 0.4 * sin( v.Time * 0.7 - along * 0.004 );
		float swing = sin( v.Time * SwayShape.y * 6.283 + own ), across = sin( v.Time * SwayShape.y * 8.1 + own * 1.7 );
		v.Position.xy += SwayShape.x * part * part * gust * ( way * ( 0.4 + swing ) + float2( -way.y, way.x ) * across * 0.4 );
		// Small ones sink into their root towards the end of their reach
		if ( SwayShape.w > 0 )
			v.Position = lerp( v.Position, root, smoothstep( SwayShape.w * 0.8, SwayShape.w, distance( root, v.Camera ) ) );
	}

	public void Evaluate( SurfaceInput i, inout SurfaceOutput o )
	{
		float4 color = i.Sample( Color, i.Uv );
		float4 normal = i.Sample( Normal, i.Uv );
		float4 specular = i.Sample( Specular, i.Uv );

		float3 tangentNormal = ComputeNormalFromRGTexture( normal.ag );
		tangentNormal.y *= NormalGreen;
		o.Normal = i.ToWorld( tangentNormal );

		float3 albedo = color.rgb;
		if ( Layered )
		{
			// A repeated uv: its gradients scale with it, so the layer's mip is right in every pass
			// (on the second uv set the first set's gradients stand in: a mip off at worst)
			float2 layerBase = SecondaryUv && LayerOnUv2 ? i.Uv2 : i.Uv;
			float2 layerUv = layerBase * LayerUv.xy + LayerUv.zw;
			float4 layer = i.SampleGrad( Layer, layerUv, i.UvDdx * LayerUv.xy, i.UvDdy * LayerUv.xy );
			float4 where = i.Sample( LayerMask, SecondaryUv && MaskOnUv2 ? i.Uv2 : i.Uv );
			albedo = lerp( albedo, lerp( albedo * layer.rgb, layer.rgb, LayerBlend ), ( MaskInBlue ? where.b : where.r ) * layer.a );
		}

		if ( Eye && HasIris )
		{
			float height = i.Sample( LensHeight, i.Uv ).r;
			float3 view = float3( dot( i.View, i.TangentU ), dot( i.View, i.TangentV ), dot( i.View, i.Normal ) );
			float2 shift = view.xy / max( view.z, 0.05 ) * height * LensScale * 0.25;
			float3 iris = i.SampleGrad( Iris, i.Uv - shift, i.UvDdx, i.UvDdy ).rgb;
			albedo = lerp( albedo, iris, 1 - pow( saturate( 1 - height ), 4 ) );
		}

		o.Albedo = albedo * i.VertexTint.rgb;
		o.Opacity = i.VertexTint.a * ( AlphaTest || Translucent || Additive ? color.a : 1 );
		o.AlphaTestReference = AlphaTestReference;
		o.Roughness = Unlit ? 1 : specular.g;
		// How much of its own colour the surface loses to what it reflects: the game's formula
		float metal = Shine( i ).a;
		o.Metalness = metal * lerp( metal, 1, specular.r ) * lerp( metal, 1, specular.b );
		o.SpecularScale = specular.r;
		o.Unlit = Unlit;
		if ( Emissive )
		{
			// Glow techniques: the greyscale texture times the material's colour and intensity
			o.Emission = o.Albedo * SelfColor.rgb * SelfColor.w;
			o.Albedo = 0;
		}
		o.Additive = Additive;
		if ( Wet && !Unlit && !Emissive ) WetSurface( i, o, Roofs, RoofArea );
	}

	// The standard lighting, with the table's reflected colour instead of the one it works out from albedo and metalness
	public float4 Shade<L : ISurfaceLighting>( SurfaceInput i, L lighting, inout SurfaceOutput o )
	{
		Evaluate( i, o );
		o = lighting.ApplyDecals( o );

		float3 color = o.Albedo + o.Emission;
		if ( !Unlit )
		{
			SurfaceLight light = lighting.LightMaterialWithSpecular( o, Shine( i ).rgb * o.SpecularScale );
			color = light.Color( o );
			if ( Eye )
			{
				// The first two rows of the projection point along the camera's right and up
				float2 facing = float2( dot( o.Normal, normalize( i.WorldToProjection[0].xyz ) ), dot( o.Normal, normalize( i.WorldToProjection[1].xyz ) ) );
				color += i.Sample( Reflection, facing * float2( 0.5, -0.5 ) + 0.5 ).rgb * i.Sample( Specular, i.Uv ).r * light.Diffuse;
			}
		}

		// Fog covers a surface, but only thins light that is added to what's behind it
		if ( Additive ) return float4( color, o.Opacity * ( Fogged( lighting, 1 ) - Fogged( lighting, 0 ) ).g );
		return float4( Fogged( lighting, color ), o.Opacity );
	}

	float3 Fogged<L : ISurfaceLighting>( L lighting, float3 color )
	{
		return lighting.VolumetricFog( lighting.FogEnabled() ? lighting.Fog( color ) : color );
	}
}
