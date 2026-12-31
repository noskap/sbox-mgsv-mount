// Fox Engine (Metal Gear Solid V) ground: up to eight ground materials mixed by the weights painted on the terrain.
// Each material has the game's three textures as they are stored (see fox.shader): colour "_bsm", normal "_nrm" (x in
// alpha, y in green, growing against +V) and specular "_srm" (red specular, green roughness).
// Uv is in texture repeats, U along s&box +Y (the game's east) and V along +X (its south).
import sbox.surface.v1;
import fox_wet;

public struct GroundVertex
{
	float3 Position : POSITION;
	float3 Normal : NORMAL;
	float2 Uv : TEXCOORD0;
	float4 Weights0 : TEXCOORD1;
	float4 Weights1 : TEXCOORD2;
}

public struct GroundVaryings
{
	float4 Weights0;
	float4 Weights1;
}

[Features( FeatureSet.None )]
public struct FoxGround : ISurface
{
	typealias VertexInput = GroundVertex;
	typealias Varyings = GroundVaryings;

	[Sampler( Filter.Anisotropic, Address.Wrap )] SamplerState LayerSampler;

	[Srgb, TextureAttribute( "RepresentativeTexture" )] Texture2D Color0;
	[Srgb] Texture2D Color1;
	[Srgb] Texture2D Color2;
	[Srgb] Texture2D Color3;
	[Srgb] Texture2D Color4;
	[Srgb] Texture2D Color5;
	[Srgb] Texture2D Color6;
	[Srgb] Texture2D Color7;
	Texture2D Normal0;
	Texture2D Normal1;
	Texture2D Normal2;
	Texture2D Normal3;
	Texture2D Normal4;
	Texture2D Normal5;
	Texture2D Normal6;
	Texture2D Normal7;
	Texture2D Specular0;
	Texture2D Specular1;
	Texture2D Specular2;
	Texture2D Specular3;
	Texture2D Specular4;
	Texture2D Specular5;
	Texture2D Specular6;
	Texture2D Specular7;

	// A picture of all the land from above, which takes over with distance (an open world's): what it covers (its corner's
	// x and y in inches, then 1 / its size, y along the picture's U) and from how far to how far it comes in
	bool HasFar;
	[Srgb] Texture2D Far;
	float4 FarArea;
	float4 FarFade;

	// A level in the rain (see fox_wet.slang)
	bool Wet;
	Texture2D Roofs;
	float4 RoofArea;

	public SurfaceVertex BuildVertex( VertexInput v, VertexStageInput s, out Varyings values )
	{
		SurfaceVertex o = {};
		o.Position = mul( s.ObjectToWorld, float4( v.Position, 1 ) );
		o.Normal = normalize( mul( (float3x3)s.ObjectToWorld, v.Normal ) );
		o.Uv = v.Uv;
		o.VertexTint = 1;
		values.Weights0 = v.Weights0;
		values.Weights1 = v.Weights1;
		return o;
	}

	public void Evaluate( SurfaceInput<Varyings> i, inout SurfaceOutput o )
	{
		float3 color = 0, normal = 0, specular = 0;
		float total = 0;
		float4 w0 = i.Varyings.Weights0;
		float4 w1 = i.Varyings.Weights1;
#define LAYER( N, W ) \
	if ( W > 0.004 ) \
	{ \
		color += W * Color##N.SampleGrad( LayerSampler, i.Uv, i.UvDdx, i.UvDdy ).rgb; \
		normal += W * ComputeNormalFromRGTexture( Normal##N.SampleGrad( LayerSampler, i.Uv, i.UvDdx, i.UvDdy ).ag ); \
		specular += W * Specular##N.SampleGrad( LayerSampler, i.Uv, i.UvDdx, i.UvDdy ).rgb; \
		total += W; \
	}
		LAYER( 0, w0.x )
		LAYER( 1, w0.y )
		LAYER( 2, w0.z )
		LAYER( 3, w0.w )
		LAYER( 4, w1.x )
		LAYER( 5, w1.y )
		LAYER( 6, w1.z )
		LAYER( 7, w1.w )
		total = max( total, 0.001 );

		// U runs along +Y; the second tangent along growing V, +X
		float3 n = normalize( i.Normal );
		float3 t = normalize( float3( 0, 1, 0 ) - n * n.y );
		float3 b = cross( t, n );
		float3 bump = normalize( normal / total );
		o.Albedo = color / total;
		o.Normal = normalize( t * bump.x - b * bump.y + n * bump.z );
		o.Roughness = specular.g / total;
		o.Metalness = 0;
		o.SpecularScale = specular.r / total;
		if ( HasFar )
		{
			float far = smoothstep( FarFade.x, FarFade.y, i.ViewDistance );
			if ( far > 0 )
			{
				float2 at = ( i.Position.xy - FarArea.xy ) * FarArea.zw;
				o.Albedo = lerp( o.Albedo, Far.Sample( LayerSampler, at.yx ).rgb, far );
				o.Normal = normalize( lerp( o.Normal, n, far ) );
				o.Roughness = lerp( o.Roughness, 0.9, far );
				o.SpecularScale = lerp( o.SpecularScale, 0.25, far );
			}
		}
		if ( Wet ) WetSurface( i, o, Roofs, RoofArea );
	}
}
